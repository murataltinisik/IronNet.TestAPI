using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.LoginHistories.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.LoginHistories.Rules;

[BusinessRule]
public class LoginHistoryBusinessRules
{
    private readonly ILocalizationService _localizationService;
    private readonly ILoginHistoryRepository _loginHistoryRepository;

    public LoginHistoryBusinessRules(ILocalizationService localizationService, ILoginHistoryRepository loginHistoryRepository)
    {
        _localizationService = localizationService;
        _loginHistoryRepository = loginHistoryRepository;
    }

    public async Task<LoginHistory> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        // Fetch the login history record by its unique identifier.
        LoginHistory? loginHistory = await _loginHistoryRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);

        if (loginHistory is null)
            throw new LoginHistoryNotFoundException(_localizationService.Translate("Exceptions.LoginHistory.NotFound"));

        return loginHistory;
    }
}