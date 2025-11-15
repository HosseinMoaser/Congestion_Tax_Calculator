using CongestionTaxCalculator.Core.Domain.Vehicles;

namespace CongestionTaxCalculator.Core.Domain.BusinessRules.Contracts;

public interface ICongestionTaxRules
{
    string City { get; }

    /// <summary>
    /// Max Tax Value Per Day
    /// </summary>
    int DailyCap { get; }

    /// <summary>
    /// Single Charge Rule
    /// </summary>
    TimeSpan SingleChargeWindow { get; }

    bool IsTollFreeVehicle(Vehicle vehicle);

    bool IsTollFreeDate(DateTime date);

    /// <summary>
    /// Toll amount for one crossing at this time and this vehicle
    /// Should return zero if the vehicle is exempt
    /// </summary>
    int GetTollFee(DateTime date, Vehicle vehicle);
}
