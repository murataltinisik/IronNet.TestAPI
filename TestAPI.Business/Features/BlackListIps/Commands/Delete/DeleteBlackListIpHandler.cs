using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.BlackListIps.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Commands.Delete;

public class DeleteBlackListIpHandler : IRequestHandler<DeleteBlackListIpCommand, DeleteBlackListIpResponse>
{
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;
    private readonly BlackListIpBusinessRules _blackListIpBusinessRules;
    private readonly IMapper _mapper;

    public DeleteBlackListIpHandler(
        IBlacklistedIpRepository blacklistedIpRepository,
        BlackListIpBusinessRules blackListIpBusinessRules,
        IMapper mapper)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _blackListIpBusinessRules = blackListIpBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeleteBlackListIpResponse> Handle(DeleteBlackListIpCommand request, CancellationToken cancellationToken)
    {
        // Ensure the blacklisted IP record exists.
        BlacklistedIp blacklistedIp = await _blackListIpBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Soft delete the record.
        await _blacklistedIpRepository.DeleteAsync(blacklistedIp, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeleteBlackListIpResponse>(blacklistedIp);
    }
}