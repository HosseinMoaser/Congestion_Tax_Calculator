using CongestionTaxCalculator.Core.Domain.BusinessRules.Contracts;
using CongestionTaxCalculator.Core.Domain.Services.Contracts;
using CongestionTaxCalculator.Core.Domain.Vehicles;

namespace CongestionTaxCalculator.Core.Domain.Services;

public class CongestionTaxCalculator : ICongestionTaxCalculator
{
    private readonly ICongestionTaxRules _rules;

    public CongestionTaxCalculator(ICongestionTaxRules rules)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    public int GetTax(Vehicle vehicle, IReadOnlyCollection<DateTime> passageTimes)
    {
        if (vehicle == null || passageTimes == null || passageTimes.Count == 0)
            return 0;

        var ordered = passageTimes.OrderBy(d => d).ToArray();

        DateTime intervalStart = ordered[0];
        int intervalMaxFee = _rules.GetTollFee(intervalStart, vehicle);
        int totalFee = intervalMaxFee;

        for (int i = 1; i < ordered.Length; i++)
        {
            var current = ordered[i];
            int fee = _rules.GetTollFee(current, vehicle);

            double minutes = (current - intervalStart).TotalMinutes;

            if (minutes <= _rules.SingleChargeWindow.TotalMinutes)
            {
                if (fee > intervalMaxFee)
                {
                    totalFee -= intervalMaxFee;
                    totalFee += fee;
                    intervalMaxFee = fee;
                }
            }
            else
            {
                intervalStart = current;
                intervalMaxFee = fee;
                totalFee += fee;
            }
        }

        if (totalFee > _rules.DailyCap)
            totalFee = _rules.DailyCap;

        return totalFee;
    }
}

