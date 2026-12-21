using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class LoginHistoryRepository : AsyncRepository<ApplicationDbContext, LoginHistory, Guid>, ILoginHistoryRepository
{
    public LoginHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }
}