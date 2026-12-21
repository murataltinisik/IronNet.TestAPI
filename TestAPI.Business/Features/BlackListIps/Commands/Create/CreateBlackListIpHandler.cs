using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.BlackListIps.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Commands.Create;

public class CreateBlackListIpHandler : IRequestHandler<CreateBlackListIpCommand, CreateBlackListIpResponse>
{
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;
    private readonly BlackListIpBusinessRules _blackListIpBusinessRules;
    private readonly IMapper _mapper;

    public CreateBlackListIpHandler(
        IBlacklistedIpRepository blacklistedIpRepository,
        BlackListIpBusinessRules blackListIpBusinessRules,
        IMapper mapper)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _blackListIpBusinessRules = blackListIpBusinessRules;
        _mapper = mapper;
    }

    public async Task<CreateBlackListIpResponse> Handle(CreateBlackListIpCommand request, CancellationToken cancellationToken)
    {
        // Ensure no duplicate entry exists for this IP address.
        await _blackListIpBusinessRules.CannotBeDuplicateByIpAsync(request.IpAddress, cancellationToken);

        // Map the command to the entity and persist it.
        BlacklistedIp blacklistedIp = _mapper.Map<BlacklistedIp>(request);
        await _blacklistedIpRepository.AddAsync(blacklistedIp, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateBlackListIpResponse>(blacklistedIp);
    }
}