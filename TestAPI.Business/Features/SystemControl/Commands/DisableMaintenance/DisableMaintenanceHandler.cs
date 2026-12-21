using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.SystemControl.Commands.DisableMaintenance;

public class DisableMaintenanceHandler : IRequestHandler<DisableMaintenanceCommand, bool>
{
    private readonly IMaintenanceModeService _maintenanceModeService;

    public DisableMaintenanceHandler(IMaintenanceModeService maintenanceModeService)
        => _maintenanceModeService = maintenanceModeService;

    public async Task<bool> Handle(DisableMaintenanceCommand request, CancellationToken cancellationToken)
    {
        await _maintenanceModeService.DisableAsync(cancellationToken);
        return true;
    }
}