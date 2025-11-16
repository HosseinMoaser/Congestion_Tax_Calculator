using CongestionTaxCalculator.Infrastructure.Persistence.Entities.Common;

namespace CongestionTaxCalculator.Infrastructure.Persistence.Entities;

public class TollInterval : BaseEntity
{
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public TimeSpan FromTime { get; set; }
    public TimeSpan ToTime { get; set; }
    public int Fee { get; set; }
}
