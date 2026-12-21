using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class MetaDataKeyRepository : AsyncRepository<ApplicationDbContext, MetaDataKey, Guid>, IMetaDataKeyRepository
{
    public MetaDataKeyRepository(ApplicationDbContext context) : base(context)
    {
    }
}