using CongestionTaxCalculator.Core.Domain.BusinessRules.Contracts;

namespace CongestionTaxCalculator.Core.Domain.Repositories;

public interface ICongestionTaxRulesRepository
{
    Task<ICongestionTaxRules> GetByCityNameAsync(string cityName, CancellationToken cancellationToken = default);
}
