using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;

namespace CongestionTaxCalculator.Core.Domain.Vehicles;

public class Motorbike : Vehicle
{
    public override VehicleType Type => VehicleType.Motorbike;
}
