using System.Reflection;
using System.Text.Json;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Behaviors;

/// <summary>
/// Records the execution of any request marked with [AuditLog], capturing
/// who made the change, what entity was affected, and the request's
/// before/after state. Sensitive properties (marked with [SensitiveData])
/// are masked before being persisted, so secrets never end up in plain
/// text audit records. Only requests made by an authenticated user are
/// recorded, since queries and anonymous requests either don't modify
/// state or have no meaningful UserId to attribute the change to.
/// <remarks>
/// Only <c>where TRequest : notnull</c>: MediatR silently skips a behavior whose constraints a request
/// does not fit, so <c>where TResponse : class</c> would leave out every command returning bool, int,
/// Guid or nothing (analyzer IRN006).
/// </remarks>
public class AuditBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{

    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IIpService _ipService;
    private readonly ICacheService _cacheService;

    // Placeholder written in place of any [SensitiveData]-marked property's
    // real value, so secrets are never persisted in plain text.
    private const string MaskedValue = "***";

    // Common Entity<T>/audit metadata fields present on virtually every
    // entity. Excluded from the serialized snapshot since they add noise
    // to the OldData/NewData diff and are already tracked elsewhere
    // (AuditLog's own EntityId, CreatedAt columns).
    private static readonly HashSet<string> ExcludedPropertyNames = [ "Id", "CreatedAt", "UpdatedAt", "DeletedAt" ];


    public AuditBehavior(
        IAuditLogRepository auditLogRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IIpService ipService,
        ICacheService cacheService)
    {
        _auditLogRepository = auditLogRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
        _ipService = ipService;
        _cacheService = cacheService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Look up the [AuditLog] attribute, if any, on the request type.
        // Its presence (and its Action label) is what determines whether
        // this request gets recorded at all.
        var auditAttribute = typeof(TRequest)
            .GetCustomAttributes(typeof(AuditLogAttribute), inherit: true)
            .Cast<AuditLogAttribute>()
            .FirstOrDefault();

        // Not marked for auditing, or no authenticated user to attribute
        // the change to -> skip entirely, no extra work performed.
        if (auditAttribute is null || !_currentUserService.IsAuthenticated)
        {
            return await next(cancellationToken);
        }

        // Run the actual handler first. Any PreviousState/CurrentState the
        // handler wants captured (see IAuditableRequest) will have been
        // set on `request` by the time this call returns.
        var response = await next(cancellationToken);

        // If the command implements IAuditableRequest, the handler is
        // expected to have populated PreviousState/CurrentState during its
        // own execution, which just completed above. PreviousState stays
        // null for creation commands, since there's no "before" state to
        // capture. If the command doesn't implement IAuditableRequest at
        // all, we fall back to the response as the only data available.
        string? oldDataJson = null;
        string newDataJson;

        if (request is IAuditableRequest auditableRequest)
        {
            oldDataJson = auditableRequest.PreviousState is { } previousState
                ? SerializeMasked(previousState)
                : null;

            newDataJson = auditableRequest.CurrentState is { } currentState
                ? SerializeMasked(currentState)
                : SerializeMasked(response);
        }
        else
        {
            newDataJson = SerializeMasked(response);
        }

        string requestName = typeof(TRequest).Name;

        var auditLog = new AuditLog
        {
            UserId = Guid.TryParse(_currentUserService.UserId, out var userId) ? userId : Guid.Empty,
            EntityName = ExtractEntityName(requestName),
            EntityId = ExtractEntityId(response),
            Action = auditAttribute.Action,
            CommandName = requestName,
            OldData = oldDataJson,
            NewData = newDataJson,
            IpAddress = _ipService.GetIpAddress()
        };

        // Staged here; actually persisted below, in the same call as
        // whatever changes the handler itself already staged on the
        // change tracker — keeping the command's own effect and its
        // audit record atomic.
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // The audit log lists are cached for 30 minutes (GetPaginateAuditLogQuery): without this a
        // new record would not show until they expire.
        await _cacheService.RemoveByPrefixAsync("AuditLogs", cancellationToken);

        return response;
    }

    /// <summary>
    /// Serializes the given object to JSON, replacing any property marked
    /// with [SensitiveData] with a masked placeholder instead of its real
    /// value, so audit records never persist secrets in plain text.
    /// </summary>
    private static string SerializeMasked(object? target)
    {
        // Without a response constraint a request may return null (a nullable reference type): stored as JSON null.
        if (target is null)
            return "null";

        var maskedDictionary = BuildMaskedDictionary(target);
        return JsonSerializer.Serialize(maskedDictionary);
    }

    /// <summary>
    /// Recursively walks the given object's properties, masking any
    /// marked with [SensitiveData], skipping common entity metadata
    /// fields (see ExcludedPropertyNames), and recursing into nested
    /// objects or collections of objects, so sensitive fields are caught
    /// no matter how deeply nested they are.
    /// </summary>
    private static Dictionary<string, object?> BuildMaskedDictionary(object target)
    {
        var result = new Dictionary<string, object?>();
        var properties = target.GetType().GetProperties();

        foreach (var property in properties)
        {
            if (!property.CanRead) continue;

            // Skip the common audit/entity metadata fields — they're already
            // tracked elsewhere (AuditLog's own CreatedAt, EntityId) and just
            // add noise to the OldData/NewData diff.
            if (ExcludedPropertyNames.Contains(property.Name)) continue;

            if (property.GetCustomAttribute<SensitiveDataAttribute>() is not null)
            {
                result[property.Name] = MaskedValue;
                continue;
            }

            var value = property.GetValue(target);

            // Primitive-like values are stored as-is; anything else is
            // treated as a complex object (or collection of one) and
            // recursed into, so nested sensitive fields are masked too.
            if (value is null || property.PropertyType.IsPrimitive || property.PropertyType == typeof(string)
                || property.PropertyType == typeof(Guid) || property.PropertyType == typeof(DateTime)
                || property.PropertyType.IsEnum)
            {
                result[property.Name] = value;
            }
            else if (value is byte[] bytes)
            {
                // File contents (backup download, exports): the size, not every byte as a JSON number.
                result[property.Name] = $"<{bytes.Length} bytes>";
            }
            else if (value is System.Collections.IEnumerable enumerable and not string)
            {
                var items = new List<object?>();
                foreach (var item in enumerable)
                {
                    items.Add(item is null ? null : BuildMaskedDictionary(item));
                }
                result[property.Name] = items;
            }
            else
            {
                result[property.Name] = BuildMaskedDictionary(value);
            }
        }

        return result;
    }
    
    /// <summary>
    /// Derives the affected entity's name from the command's type name
    /// (e.g. "CreateCategoryCommand" -> "Category").
    /// </summary>
    private static string ExtractEntityName(string requestName)
    {
        string name = requestName;

        foreach (var prefix in new[] { "Create", "Update", "Delete", "Get" })
        {
            if (name.StartsWith(prefix))
            {
                name = name[prefix.Length..];
                break;
            }
        }

        foreach (var suffix in new[] { "Command", "Query" })
        {
            if (name.EndsWith(suffix))
            {
                name = name[..^suffix.Length];
                break;
            }
        }

        return name;
    }

    /// <summary>
    /// Attempts to read an "Id" property from the response, if present.
    /// </summary>
    private static string ExtractEntityId(TResponse response)
    {
        var idProperty = typeof(TResponse).GetProperty("Id");
        var value = idProperty?.GetValue(response);
        return value?.ToString() ?? string.Empty;
    }
}