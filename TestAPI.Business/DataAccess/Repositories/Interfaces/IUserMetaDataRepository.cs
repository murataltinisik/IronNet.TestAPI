using IronNet.Core.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Repositories.Interfaces;

public interface IUserMetaDataRepository : IAsyncRepository<UserMetaData, Guid>;