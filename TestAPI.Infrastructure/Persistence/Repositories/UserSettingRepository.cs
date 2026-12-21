using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class UserSettingRepository : AsyncRepository<ApplicationDbContext, UserSetting, Guid>, IUserSettingRepository
{
    public UserSettingRepository(ApplicationDbContext context) : base(context)
    {
    }
}