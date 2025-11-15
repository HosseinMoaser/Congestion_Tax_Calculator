using CongestionTaxCalculator.Core.Domain.BusinessRules.Contracts;
using CongestionTaxCalculator.Core.Domain.BusinessRules.Models;
using CongestionTaxCalculator.Core.Domain.Vehicles;
using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;

namespace CongestionTaxCalculator.Core.Domain.BusinessRules;

public class Gothenburg2013Rules : ICongestionTaxRules
{
    public string City { get; }

    public int DailyCap { get; }

    public TimeSpan SingleChargeWindow { get; }

    private readonly IReadOnlyList<TollInterval> _intervals;
    private readonly ISet<DateOnly> _tollFreeDates;
    private readonly ISet<VehicleType> _tollFreeVehicleTypes;

    public Gothenburg2013Rules(
        string city,
        int dailyCap,
        TimeSpan singleChargeWindow,
        IReadOnlyList<TollInterval> intervals,
        ISet<DateOnly> tollFreeDates,
        ISet<VehicleType> tollFreeVehicleTypes)
    {
        City = city ?? throw new ArgumentNullException(nameof(city));
        DailyCap = dailyCap;
        SingleChargeWindow = singleChargeWindow;
        _intervals = intervals ?? throw new ArgumentNullException(nameof(intervals));
        _tollFreeDates = tollFreeDates ?? throw new ArgumentNullException(nameof(tollFreeDates));
        _tollFreeVehicleTypes = tollFreeVehicleTypes ?? throw new ArgumentNullException(nameof(tollFreeVehicleTypes));
    }

    public static Gothenburg2013Rules CreateDefault2013()
    {
        var intervals = new List<TollInterval>
        {
            // 06:00–06:29
            new(ParseTime("06:00"), ParseTime("06:29"), 8),

            // 06:30–06:59
            new(ParseTime("06:30"), ParseTime("06:59"), 13),

            // 07:00–07:59
            new(ParseTime("07:00"), ParseTime("07:59"), 18),

            // 08:00–08:29
            new(ParseTime("08:00"), ParseTime("08:29"), 13),

            // 08:30–14:59
            new(ParseTime("08:30"), ParseTime("14:59"), 8),

            // 15:00–15:29
            new(ParseTime("15:00"), ParseTime("15:29"), 13),

            // 15:30–16:59
            new(ParseTime("15:30"), ParseTime("16:59"), 18),

            // 17:00–17:59
            new(ParseTime("17:00"), ParseTime("17:59"), 13),

            // 18:00–18:29 
            new(ParseTime("18:00"), ParseTime("18:29"), 8),

        };

        var tollFreeDates2013 = new HashSet<DateOnly>
        {
            new(2013, 1, 1),
            new(2013, 3, 28),
            new(2013, 3, 29),
            new(2013, 4, 1),
            new(2013, 4, 30),
            new(2013, 5, 1),
            new(2013, 5, 8),
            new(2013, 5, 9),
            new(2013, 6, 5),
            new(2013, 6, 6),
            new(2013, 6, 21),
            new(2013, 11, 1),
            new(2013, 12, 24),
            new(2013, 12, 25),
            new(2013, 12, 26),
            new(2013, 12, 31)
        };

        var tollFreeVehicleTypes = new HashSet<VehicleType>
        {
            VehicleType.Motorbike,
            VehicleType.Bus,
            VehicleType.Emergency,
            VehicleType.Diplomat,
            VehicleType.Foreign,
            VehicleType.Military        };

        return new Gothenburg2013Rules(
            city: "Gothenburg",
            dailyCap: 60,
            singleChargeWindow: TimeSpan.FromMinutes(60),
            intervals: intervals,
            tollFreeDates: tollFreeDates2013,
            tollFreeVehicleTypes: tollFreeVehicleTypes);
    }

    public bool IsTollFreeVehicle(Vehicle vehicle)
    {
        if (vehicle is null)
            return false;

        return _tollFreeVehicleTypes.Contains(vehicle.Type);
    }

    public bool IsTollFreeDate(DateTime dateTime)
    {
        if (dateTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return true;

        if (dateTime.Month == 7)
            return true;

        if (dateTime.Year != 2013)
            return false;

        var date = DateOnly.FromDateTime(dateTime);
        return _tollFreeDates.Contains(date);
    }

    public int GetTollFee(DateTime dateTime, Vehicle vehicle)
    {
        if (IsTollFreeDate(dateTime) || IsTollFreeVehicle(vehicle))
            return 0;

        var time = dateTime.TimeOfDay;

        var interval = _intervals.FirstOrDefault(i => i.IsMatch(time));

        return interval?.Fee ?? 0;
    }

    private static TimeSpan ParseTime(string time)
    {
        var parts = time.Split(':');
        int hour = int.Parse(parts[0]);
        int minute = int.Parse(parts[1]);
        return new TimeSpan(hour, minute, 0);
    }
}
