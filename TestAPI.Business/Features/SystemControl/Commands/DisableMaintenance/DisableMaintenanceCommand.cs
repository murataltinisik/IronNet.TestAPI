using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.SystemControl.Commands.DisableMaintenance;

[AuditLog(action: ActionLogType.MaintenanceDisable)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("System.Maintenance")]
public record DisableMaintenanceCommand : ICommand<bool> {}