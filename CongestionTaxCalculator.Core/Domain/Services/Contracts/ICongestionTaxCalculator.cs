using CongestionTaxCalculator.Core.Domain.Vehicles;

namespace CongestionTaxCalculator.Core.Domain.Services.Contracts;

public interface ICongestionTaxCalculator
{
    /// <summary>
    /// Calculating tolls for one car in one day based on the times of crossings on the same day
    /// </summary>
    int GetTax(Vehicle vehicle, IReadOnlyCollection<DateTime> passageTimes);
}
