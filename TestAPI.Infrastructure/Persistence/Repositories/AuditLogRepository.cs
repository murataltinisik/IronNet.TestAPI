using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class AuditLogRepository : AsyncRepository<ApplicationDbContext, AuditLog, Guid>, IAuditLogRepository
{
    public AuditLogRepository(ApplicationDbContext context) : base(context)
    {
    }
}