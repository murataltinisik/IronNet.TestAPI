using IronNet.Core.Attributes;
using MediatR;

namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN")]
public class GetSystemInfoQuery : IRequest<GetSystemInfoResponse>;