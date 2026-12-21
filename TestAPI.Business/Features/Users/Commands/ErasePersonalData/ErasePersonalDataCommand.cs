using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.ErasePersonalData;

// KVKK/GDPR right to erasure. Irreversible, so only a SUPER_ADMIN with the permission may run it.
[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Users.ErasePersonalData")]
public class ErasePersonalDataCommand : ICommand<ErasePersonalDataResponse>
{
    // The unique identifier of the user whose personal data is erased.
    public Guid Id { get; set; }
}
