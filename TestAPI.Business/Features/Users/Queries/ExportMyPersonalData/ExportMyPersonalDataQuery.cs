using IronNet.Data.Privacy;
using MediatR;

namespace TestAPI.Business.Features.Users.Queries.ExportMyPersonalData;

// The signed-in user's own copy of their data (KVKK article 11); needs no permission.
public class ExportMyPersonalDataQuery : IRequest<PersonalDataExport>;
