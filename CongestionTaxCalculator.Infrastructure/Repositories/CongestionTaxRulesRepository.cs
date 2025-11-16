using CongestionTaxCalculator.Core.Domain.BusinessRules;
using CongestionTaxCalculator.Core.Domain.BusinessRules.Contracts;
using CongestionTaxCalculator.Core.Domain.BusinessRules.Models;
using CongestionTaxCalculator.Core.Domain.Repositories;
using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure.Repositories;

public class CongestionTaxRulesRepository : ICongestionTaxRulesRepository
{
    private readonly CongestionTaxDbContext _context;

    public CongestionTaxRulesRepository(CongestionTaxDbContext context)
    {
        _context = context;
    }

    public async Task<ICongestionTaxRules> GetByCityNameAsync(string cityName, CancellationToken cancellationToken = default)
    {
        var city = await _context.Cities
            .Include(c => c.TollIntervals)
            .Include(c => c.TollFreeDates)
            .Include(c => c.TollFreeVehicleTypes)
            .SingleAsync(c => c.Name == cityName, cancellationToken);

        var intervals = city.TollIntervals
            .Select(i => new TollInterval(i.FromTime, i.ToTime, i.Fee))
            .ToList();

        var tollFreeDates = new HashSet<DateOnly>(
            city.TollFreeDates.Select(d => DateOnly.FromDateTime(d.Date)));

        var tollFreeVehicleTypes = new HashSet<VehicleType>(
            city.TollFreeVehicleTypes.Select(v => v.VehicleType));

        return new Gothenburg2013Rules(
            city: city.Name,
            dailyCap: city.DailyCap,singleChargeWindow: TimeSpan.FromMinutes(city.SingleChargeWindowMinutes),
            intervals: intervals,
            tollFreeDates: tollFreeDates,
            tollFreeVehicleTypes: tollFreeVehicleTypes);
    }
}
