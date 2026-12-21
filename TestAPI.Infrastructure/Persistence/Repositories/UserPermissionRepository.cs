using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class UserPermissionRepository : AsyncRepository<ApplicationDbContext, UserPermission, Guid>, IUserPermissionRepository
{
    public UserPermissionRepository(ApplicationDbContext context) : base(context)
    {
    }
}