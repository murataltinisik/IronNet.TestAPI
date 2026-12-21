using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class BlacklistedIpRepository : AsyncRepository<ApplicationDbContext, BlacklistedIp, Guid>, IBlacklistedIpRepository
{
    public BlacklistedIpRepository(ApplicationDbContext context) : base(context)
    {
    }
}