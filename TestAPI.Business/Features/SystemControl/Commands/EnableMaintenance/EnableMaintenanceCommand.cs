using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.SystemControl.Commands.EnableMaintenance;

[AuditLog(action: ActionLogType.MaintenanceEnable)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("System.Maintenance")]
public class EnableMaintenanceCommand : ICommand<bool>
{
    public string? Message { get; set; }
    public string? Reason { get; set; }
    public DateTime? ScheduledDownTime { get; set; }
    public bool IsPlanned { get; set; }
}