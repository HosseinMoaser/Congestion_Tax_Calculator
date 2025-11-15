using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;

namespace CongestionTaxCalculator.Core.Domain.Vehicles;

public class Car : Vehicle
{
    public override VehicleType Type => VehicleType.Car;
}
