using System.Data;
using System.Text;
using System.Text.Json;
using IronNet.Caching.Redis;
using IronNet.Behaviors.Validation;
using IronNet.GeoLocation;
using IronNet.Http;
using IronNet.Jwt;
using IronNet.Localization;
using IronNet.Mail.Smtp;
using IronNet.OpenApi;
using IronNet.Middleware.Extensions;
using IronNet.Recaptcha;
using IronNet.Security;
using IronNet.Ssh;
using IronNet.Storage;
using IronNet.Utilities;
using IronNet.Versioning;
using IronNet.Web;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.IdentityModel.Tokens;
using TestAPI.Business;
using TestAPI.Infrastructure;
using TestAPI.Infrastructure.Seed;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using TestAPI.Middlewares;

// Custom: loads secrets from the local .env file into environment variables
// before configuration is built. The file is gitignored; in Docker the
// container gets the same values through docker-compose env_file, so this
// simply finds no file and does nothing there.
var projectEnv = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), ".env"));
if (File.Exists(projectEnv))
    DotNetEnv.Env.Load(projectEnv);

var builder = WebApplication.CreateBuilder(args);

// Custom: application-specific request body limit. Default is ~30 MB, far
// more than JSON requests need. Endpoints that accept file uploads
// override this individually with [RequestSizeLimit].
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 3 * 1024 * 1024; // 3 MB
});

var jwtSecret = builder.Configuration["IronNet:Services:Jwt:Secret"]!;
var jwtIssuer = builder.Configuration["IronNet:Services:Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["IronNet:Services:Jwt:Audience"]!;

// Framework-provided: scaffolded by IronNet.CLI. Configures JWT Bearer
// authentication using the secret/issuer/audience from appsettings.json,
// so incoming requests' Authorization header is validated and
// HttpContext.User is populated for ICurrentUserService to read.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// Framework-provided: API versioning from "IronNet:Services:ApiVersioning". Requests that name no
// version get DefaultVersion (1.0), so older clients keep working; the version is read from the
// route ("api/v1/..."), the X-Api-Version header or ?api-version=. A version listed under
// Versions gets Deprecation/Sunset headers and, after its sunset date, 410 Gone.
builder.Services.AddIronNetApiVersioning(builder.Configuration);

// Framework-provided: scaffolded by IronNet.CLI.
builder.Services.AddAuthorization();

// Custom: application-specific health checks. Each dependency this
// application actually relies on (SQL Server, Redis) is registered here
// directly — IronNet's own packages stay dependency-agnostic and never
// assume a specific backing technology, so this composition only makes
// sense at the application level.
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("SqlServer")!, name: "sqlserver")
    .AddRedis(builder.Configuration.GetConnectionString("RedisServer")!, name: "redis");

// Framework-provided: scaffolded by IronNet.CLI. Registers each IronNet
// package's services with sensible defaults, bound from appsettings.json.
builder.Services.AddIronNetLocalization(builder.Configuration);
builder.Services.AddIronNetStorage(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddIronNetGeoLocation();
builder.Services.AddIronNetJwt(builder.Configuration);
builder.Services.AddIronNetSsh();
builder.Services.AddIronNetMiddleware(builder.Configuration);
builder.Services.AddIronNetRedisCache(builder.Configuration);
builder.Services.AddIronNetSecurity(builder.Configuration);
builder.Services.AddIronNetSmtpMail(builder.Configuration);
builder.Services.AddIronNetRecaptcha(builder.Configuration);
builder.Services.AddIronNetUtilities();
// Framework-provided: every HttpClient (reCAPTCHA, geolocation, mail APIs…) retries transient
// failures, has timeouts and a circuit breaker ("IronNet:Services:Http"), and forwards the
// correlation id, so a slow third party can't hold requests and its calls show up in the same log trace.
builder.Services.AddIronNetHttpDefaults(builder.Configuration);
// With the configuration: X-Forwarded-For is trusted only from "IronNet:Services:Proxy" (Nginx on
// the same server is the default), so rate limits and the IP blacklist see the real client address.
builder.Services.AddIronNetWeb(builder.Configuration);

// Custom: application-specific CORS policy, adjusted as the project's
// allowed origins/methods requirements evolve.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Custom: application-specific request timeout. Cancels any request running
// longer than this, so a stuck query or slow external call can't hold a
// connection indefinitely. Override per endpoint with [RequestTimeout].
builder.Services.AddRequestTimeouts(options =>
{
    options.DefaultPolicy = new RequestTimeoutPolicy
    {
        Timeout = TimeSpan.FromSeconds(30),
        TimeoutStatusCode = StatusCodes.Status504GatewayTimeout
    };
});

// Framework-provided: scaffolded by IronNet.CLI.
builder.Services.AddControllers();

// Custom: application-specific layers (repositories, MediatR handlers,
// custom behaviors like AuditBehavior/UserVerificationBehavior).
builder.Services.AddInfrastructureLayer(builder.Configuration);
builder.Services.AddBusinessLayer();

// Framework-provided: the OpenAPI document shows what IronNet enforces on each endpoint (login,
// permission, role, API key, rate limit, idempotency) and the error responses it can return.
builder.Services.AddOpenApi(options => options.AddIronNet());

// Custom: application-specific Serilog sink configuration, mapping
// columns to this application's own Logs table schema.
builder.Host.UseSerilog((context, config) =>
{
    var columnOptions = new ColumnOptions();

    // Rename/remove Serilog's default columns to match this
    // application's existing table schema.
    columnOptions.TimeStamp.ColumnName = "CreatedAt";
    columnOptions.Store.Remove(StandardColumn.Properties); // we don't want the XML properties column, we use our own dedicated columns instead
    columnOptions.Store.Remove(StandardColumn.MessageTemplate);

    // Generate Id as a GUID (to match the existing uniqueidentifier PK)
    columnOptions.Id.ColumnName = "Id";

    // Store Level as an int (to match the existing schema)
    columnOptions.Level.StoreAsEnum = true;

    // Custom columns from this application's schema that have no
    // built-in Serilog equivalent
    columnOptions.AdditionalColumns =
    [
        new SqlColumn { ColumnName = "UserId", DataType = SqlDbType.UniqueIdentifier },
        new SqlColumn { ColumnName = "IpAddress", DataType = SqlDbType.VarChar, DataLength = 45 },
        new SqlColumn { ColumnName = "RequestPath", DataType = SqlDbType.VarChar, DataLength = 250 },
        new SqlColumn { ColumnName = "UserAgent", DataType = SqlDbType.VarChar, DataLength = 500 },
        new SqlColumn { ColumnName = "RequestMethod", DataType = SqlDbType.VarChar },
        new SqlColumn { ColumnName = "ResponseStatusCode", DataType = SqlDbType.Int },
        new SqlColumn { ColumnName = "ExecutionTimeMs", DataType = SqlDbType.Int },
        new SqlColumn { ColumnName = "Environment", DataType = SqlDbType.VarChar, DataLength = 100 },
        new SqlColumn { ColumnName = "CorrelationId", DataType = SqlDbType.UniqueIdentifier }
    ];

    config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName)
        .WriteTo.Console() // keeps console output visible during local development
        .WriteTo.MSSqlServer(
            connectionString: context.Configuration.GetConnectionString("SqlServer"),
            sinkOptions: new MSSqlServerSinkOptions
            {
                TableName = "Logs",
                AutoCreateSqlTable = false,
                BatchPostingLimit = 50,
                BatchPeriod = TimeSpan.FromSeconds(5)
            },
            columnOptions: columnOptions);
});

var app = builder.Build();

// Framework-provided: FluentValidation's built-in messages and property names come from the
// language files (Validation.*), in the request's language.
app.Services.UseIronNetValidationLocalization();

// Custom: the first administrator from Seed__Admin__* (.env). "dotnet run -- --seed" only seeds and
// exits: the IDE runs it after the first migration.
if (args.Contains("--seed"))
{
    Console.WriteLine(await AdminSeeder.SeedAsync(app.Services));
    return;
}
await AdminSeeder.TrySeedAsync(app.Services, app.Logger);

// Framework-provided: scaffolded by IronNet.CLI.
// Must be first — wraps every subsequent middleware and controller execution.
app.UseIronNetExceptionHandling();

// Framework-provided: scaffolded by IronNet.CLI.
// Assigns/propagates the correlation ID before anything else logs.
app.UseIronNetCorrelationId();

// Rejects requests from blacklisted IPs at the earliest possible point,
// before language resolution, authentication, or any other processing.
// Runs ahead of RequestLocalizationMiddleware, so a blocked request's
// error message falls back to the configured default language rather
// than the caller's Accept-Language — an acceptable tradeoff, since the
// priority here is rejecting the request as cheaply and early as possible.
app.UseMiddleware<IpBlacklistMiddleware>();

// Resolves the client's preferred language from the Accept-Language
// header for this request, so all subsequent Translate(key) calls
// (without an explicit language argument) reflect the caller's actual
// language instead of the configured default. Placed early in the
// pipeline, before any behavior/middleware that might need to produce
// a localized message (validation errors, exceptions, etc.).
app.UseIronNetRequestLocalization();

// Framework-provided: scaffolded by IronNet.CLI.
app.UseSerilogRequestLogging();

// Framework-provided: scaffolded by IronNet.CLI.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Framework-provided: scaffolded by IronNet.CLI.
app.UseIronNetSecurityHeaders();

// Framework-provided: scaffolded by IronNet.CLI.
if (!app.Environment.IsDevelopment())
{
    app.UseIronNetForceHttps();
}

// Framework-provided: scaffolded by IronNet.CLI.
app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Framework-provided: scaffolded by IronNet.CLI.
app.UseAuthentication();
app.UseAuthorization();

// Framework-provided: 410 Gone for API versions past their sunset date (none are configured yet).
app.UseIronNetApiVersioning();

// Rejects all requests with 503 when maintenance mode is enabled.
// Placed early, before language resolution or authentication, so a
// maintenance response is returned as cheaply as possible.
app.UseIronNetMaintenanceMode();

// Framework-provided: scaffolded by IronNet.CLI.
// Pushes UserId/IpAddress/RequestPath/etc. into LogContext for this
// request, and emits the summary log entry once the request completes.
app.UseIronNetRequestEnrichment();

// Custom: exposes SQL Server/Redis connectivity status at /health,
// used by uptime monitors, load balancers, or container orchestration
// (e.g. Docker healthcheck, Kubernetes liveness/readiness probes) to
// determine whether this instance is able to serve traffic.

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = report.Status.ToString(),
            totalDurationMs = report.TotalDuration.TotalMilliseconds,
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                durationMs = entry.Value.Duration.TotalMilliseconds,
                error = entry.Value.Exception?.Message
            })
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            WriteIndented = true
        }));
    }
}).RequireAuthorization();

// Framework-provided: GET responses get an ETag, and a client that sends it back in
// If-None-Match gets 304 with no body, so polling pages (sessions, logs) download
// nothing when nothing changed. Bodies over "IronNet:Services:ETag:MaxBodyBytes" and
// files pass through untouched; [NoETag] turns it off for an endpoint.
app.UseIronNetETags();

// Must run after routing resolves the endpoint (placed immediately
// before MapControllers), since it depends on endpoint metadata to
// detect whether the matched route is a honeypot trap.
app.UseIronNetHoneypot();

// Framework-provided: scaffolded by IronNet.CLI.
app.MapControllers();
app.Run();