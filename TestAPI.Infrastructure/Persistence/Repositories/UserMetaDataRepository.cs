using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class UserMetaDataRepository : AsyncRepository<ApplicationDbContext, UserMetaData, Guid>, IUserMetaDataRepository
{
    public UserMetaDataRepository(ApplicationDbContext context) : base(context)
    {
    }
}