using CongestionTaxCalculator.Infrastructure.Persistence.Entities.Common;

namespace CongestionTaxCalculator.Infrastructure.Persistence.Entities;

public class TollFreeDate : BaseEntity
{
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public DateTime Date { get; set; }
}
