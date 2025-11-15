using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;
using CongestionTaxCalculator.Infrastructure.Persistence.Entities.Common;

namespace CongestionTaxCalculator.Infrastructure.Persistence.Entities;

public class TollFreeVehicleType : BaseEntity
{
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
}
