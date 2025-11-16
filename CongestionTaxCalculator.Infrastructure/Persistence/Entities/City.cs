using CongestionTaxCalculator.Infrastructure.Persistence.Entities.Common;

namespace CongestionTaxCalculator.Infrastructure.Persistence.Entities;

public class City : BaseEntity
{
    public string Name { get; set; } = null!;
    public int DailyCap { get; set; }
    public int SingleChargeWindowMinutes { get; set; }

    public ICollection<TollInterval> TollIntervals { get; set; } = new List<TollInterval>();
    public ICollection<TollFreeDate> TollFreeDates { get; set; } = new List<TollFreeDate>();
    public ICollection<TollFreeVehicleType> TollFreeVehicleTypes { get; set; } = new List<TollFreeVehicleType>();
}
