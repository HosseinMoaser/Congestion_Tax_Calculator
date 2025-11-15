using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;

namespace CongestionTaxCalculator.Core.Domain.Vehicles;

public abstract class Vehicle
{
    public abstract VehicleType Type { get; }
}
