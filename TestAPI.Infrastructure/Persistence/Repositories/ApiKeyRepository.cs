using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class ApiKeyRepository : AsyncRepository<ApplicationDbContext, ApiKey, Guid>, IApiKeyRepository
{
    public ApiKeyRepository(ApplicationDbContext context) : base(context)
    {
    }
}