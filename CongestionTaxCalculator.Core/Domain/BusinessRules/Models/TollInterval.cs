namespace CongestionTaxCalculator.Core.Domain.BusinessRules.Models;

public sealed record TollInterval(TimeSpan From, TimeSpan To, int Fee)
{
    public bool IsMatch(TimeSpan time) => time >= From && time <= To;
}
