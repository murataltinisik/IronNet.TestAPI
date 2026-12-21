using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using IronNet.Data.Privacy;
using MediatR;

namespace TestAPI.Business.Features.Users.Queries.ExportPersonalData;

// KVKK/GDPR right of access, answered by an administrator for a user's request.
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Users.ExportPersonalData")]
public class ExportPersonalDataQuery : IRequest<PersonalDataExport>
{
    // The unique identifier of the user whose data is exported.
    public Guid Id { get; set; }
}
