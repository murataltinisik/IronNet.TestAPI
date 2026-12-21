using IronNet.Core.Interfaces;
using IronNet.Core.Maintenance;
using MediatR;

namespace TestAPI.Business.Features.SystemControl.Commands.EnableMaintenance;

public class EnableMaintenanceHandler : IRequestHandler<EnableMaintenanceCommand, bool>
{
    private readonly IMaintenanceModeService _maintenanceModeService;

    public EnableMaintenanceHandler(IMaintenanceModeService maintenanceModeService)
        => _maintenanceModeService = maintenanceModeService;

    public async Task<bool> Handle(EnableMaintenanceCommand request, CancellationToken cancellationToken)
    {
        await _maintenanceModeService.EnableAsync(new MaintenanceResponse
        {
            Message = request.Message,
            Reason = request.Reason,
            ScheduledDownTime = request.ScheduledDownTime,
            IsPlanned = request.IsPlanned
        }, cancellationToken);

        return true;
    }
}