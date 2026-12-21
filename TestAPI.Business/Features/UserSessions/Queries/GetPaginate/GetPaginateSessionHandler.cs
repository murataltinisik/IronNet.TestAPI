using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;

namespace TestAPI.Business.Features.UserSessions.Queries.GetPaginate;

public class GetPaginateSessionHandler : IRequestHandler<GetPaginateSessionQuery, IEnumerable<GetPaginateSessionQueryItemDto>>
{
    private readonly ISessionService _sessionService;
    private readonly IUserRepository _userRepository;
    private readonly ILoginHistoryRepository _loginHistoryRepository;

    public GetPaginateSessionHandler(
        ISessionService sessionService,
        IUserRepository userRepository,
        ILoginHistoryRepository loginHistoryRepository)
    {
        _sessionService = sessionService;
        _userRepository = userRepository;
        _loginHistoryRepository = loginHistoryRepository;
    }

    public async Task<IEnumerable<GetPaginateSessionQueryItemDto>> Handle(GetPaginateSessionQuery request, CancellationToken cancellationToken)
    {
        // Get the user ids on the requested page, most recently active first.
        var (userIds, _) = await _sessionService.GetActiveUserIdsAsync(request.Page, request.Size, cancellationToken);
        if (userIds.Count == 0)
            return [];

        // Read each user's status entry to get the login history id of the active session.
        // Entries that disappeared between the index read and now (e.g. remote logout) are skipped.
        var statuses = new Dictionary<Guid, Guid>();
        foreach (var userId in userIds)
        {
            var status = await _sessionService.GetAsync(userId, cancellationToken);
            if (status is not null)
                statuses[userId] = status.LoginHistoryId;
        }

        if (statuses.Count == 0)
            return [];

        var activeUserIds = statuses.Keys.ToList();
        var loginHistoryIds = statuses.Values.ToList();

        // Fetch user and login history details with one query each.
        var users = (await _userRepository.GetAllAsync(predicate: x => activeUserIds.Contains(x.Id), cancellationToken: cancellationToken))
            .ToDictionary(x => x.Id);

        var loginHistories = (await _loginHistoryRepository.GetAllAsync(predicate: x => loginHistoryIds.Contains(x.Id), cancellationToken: cancellationToken))
            .ToDictionary(x => x.Id);

        // Build the result in index order.
        var result = new List<GetPaginateSessionQueryItemDto>(statuses.Count);

        foreach (var userId in userIds)
        {
            if (!statuses.TryGetValue(userId, out var loginHistoryId) || !users.TryGetValue(userId, out var user))
                continue;

            loginHistories.TryGetValue(loginHistoryId, out var loginHistory);

            result.Add(new GetPaginateSessionQueryItemDto
            {
                UserId = user.Id,
                Name = user.Name,
                Surname = user.Surname,
                Username = user.Username,
                Email = user.Email,

                // Taken from the database so the list reflects the user's current state.
                IsActive = user.IsActive,
                IsLocked = user.IsLocked,

                LoginHistoryId = loginHistoryId,
                IpAddress = loginHistory?.IpAddress,
                UserAgent = loginHistory?.UserAgent,
                DeviceType = loginHistory?.DeviceType,
                Browser = loginHistory?.Browser,
                OperatingSystem = loginHistory?.OperatingSystem,
                LoginAt = loginHistory?.CreatedAt ?? default
            });
        }

        return result;
    }
}