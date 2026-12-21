using IronNet.Data.Repositories;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Infrastructure.Persistence.Repositories;

public class VerificationCodeRepository : AsyncRepository<ApplicationDbContext, VerificationCode, Guid>, IVerificationCodeRepository
{
    public VerificationCodeRepository(ApplicationDbContext context) : base(context)
    {
    }
}