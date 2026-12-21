using IronNet.Core.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Repositories.Interfaces;

public interface IUserSettingRepository : IAsyncRepository<UserSetting, Guid>
{
    
}