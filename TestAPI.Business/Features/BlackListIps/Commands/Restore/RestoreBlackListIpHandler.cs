using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.BlackListIps.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Commands.Restore;

public class RestoreBlackListIpHandler : IRequestHandler<RestoreBlackListIpCommand, RestoreBlackListIpResponse>
{
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;
    private readonly BlackListIpBusinessRules _blackListIpBusinessRules;
    private readonly IMapper _mapper;

    public RestoreBlackListIpHandler(
        IBlacklistedIpRepository blacklistedIpRepository,
        BlackListIpBusinessRules blackListIpBusinessRules,
        IMapper mapper)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _blackListIpBusinessRules = blackListIpBusinessRules;
        _mapper = mapper;
    }

    public async Task<RestoreBlackListIpResponse> Handle(RestoreBlackListIpCommand request, CancellationToken cancellationToken)
    {
        // Fetch the record including soft-deleted entries.
        BlacklistedIp blacklistedIp = await _blackListIpBusinessRules.MustBeByIdAsync(request.Id, withDeleted: true, cancellationToken: cancellationToken);

        // Ensure the record is currently soft-deleted before restoring.
        _blackListIpBusinessRules.MustBeDeleted(blacklistedIp);

        // Restore the soft-deleted record.
        await _blacklistedIpRepository.RestoreAsync(blacklistedIp, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<RestoreBlackListIpResponse>(blacklistedIp);
    }
}