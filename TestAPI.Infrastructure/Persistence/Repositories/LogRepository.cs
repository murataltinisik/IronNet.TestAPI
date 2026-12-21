using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class LogRepository : AsyncRepository<ApplicationDbContext, Log, int>, ILogRepository
{
    public LogRepository(ApplicationDbContext context) : base(context)
    {
    }
}