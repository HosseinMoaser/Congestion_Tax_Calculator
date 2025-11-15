namespace CongestionTaxCalculator.Infrastructure.Persistence.Entities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DailyCap { get; set; }
    public int SingleChargeWindowMinutes { get; set; }

    public ICollection<TollInterval> TollIntervals { get; set; } = new List<TollInterval>();
    public ICollection<TollFreeDate> TollFreeDates { get; set; } = new List<TollFreeDate>();
    public ICollection<TollFreeVehicleType> TollFreeVehicleTypes { get; set; } = new List<TollFreeVehicleType>();
}
