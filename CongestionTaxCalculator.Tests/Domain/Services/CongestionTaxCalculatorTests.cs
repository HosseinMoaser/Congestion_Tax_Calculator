using CongestionTaxCalculator.Core.Domain.BusinessRules;
using CongestionTaxCalculator.Core.Domain.Vehicles;

namespace CongestionTaxCalculator.Tests.Domain.Services;

public class CongestionTaxCalculatorTests
{
    private readonly CongestionTaxCalculator.Core.Domain.Services.CongestionTaxCalculator _calculator;
    private readonly Car _car = new();

    public CongestionTaxCalculatorTests()
    {
        var rules = Gothenburg2013Rules.CreateDefault2013();
        _calculator = new CongestionTaxCalculator.Core.Domain.Services.CongestionTaxCalculator(rules);
    }

    [Fact]
    public void GetTax_Should_Return_0_For_Null_Vehicle()
    {
        var tax = _calculator.GetTax(null!, new List<DateTime> { DateTime.Now });

        Assert.Equal(0, tax);
    }

    [Fact]
    public void GetTax_Should_Return_0_For_Empty_Passages()
    {
        var tax = _calculator.GetTax(_car, Array.Empty<DateTime>());

        Assert.Equal(0, tax);
    }

    [Fact]
    public void GetTax_Should_Apply_SingleChargeRule_Within_60_Minutes()
    {
        var passages = new[]
        {
            new DateTime(2013, 2, 7, 6, 5, 0),
            new DateTime(2013, 2, 7, 6, 45, 0)
        };

        var tax = _calculator.GetTax(_car, passages);

        Assert.Equal(13, tax);
    }

    [Fact]
    public void GetTax_Should_Not_Combine_Passes_Outside_60_Minutes()
    {
        var passages = new[]
        {
            new DateTime(2013, 2, 7, 6, 5, 0),
            new DateTime(2013, 2, 7, 7, 10, 0)
        };

        var tax = _calculator.GetTax(_car, passages);

        Assert.Equal(26, tax);
    }

    [Fact]
    public void GetTax_Should_Apply_Daily_Cap_Of_60()
    {
        var passages = new[]
        {
            new DateTime(2013, 2, 8, 6, 20, 27),
            new DateTime(2013, 2, 8, 6, 27, 0),
            new DateTime(2013, 2, 8, 14, 35, 0),
            new DateTime(2013, 2, 8, 15, 29, 0),
            new DateTime(2013, 2, 8, 15, 47, 0),
            new DateTime(2013, 2, 8, 16, 1, 0),
            new DateTime(2013, 2, 8, 16, 48, 0),
            new DateTime(2013, 2, 8, 17, 49, 0),
            new DateTime(2013, 2, 8, 18, 29, 0),
            new DateTime(2013, 2, 8, 18, 35, 0)
        };

        var tax = _calculator.GetTax(_car, passages);

        Assert.Equal(60, tax); 
    }

    [Theory]
    [InlineData(6, 5, 6, 20, 8)] 
    [InlineData(6, 35, 6, 50, 13)] 
    [InlineData(7, 5, 7, 50, 18)]  
    [InlineData(8, 5, 8, 20, 13)] 
    public void GetTax_WithTwoPassagesWithin60Minutes_Should_Charge_OnlyHighestFee(int h1, int m1, int h2, int m2, int expectedTax)
    {
        var date1 = new DateTime(2013, 2, 7, h1, m1, 0);
        var date2 = new DateTime(2013, 2, 7, h2, m2, 0);

        var passages = new[] { date1, date2 };

        var tax = _calculator.GetTax(_car, passages);

        Assert.Equal(expectedTax, tax);
    }

    [Theory]
    [InlineData(2013, 2, 7, 6, 5,7, 10, 26)]
    [InlineData(2013, 2, 7,6, 5,8, 35,16)]
    [InlineData(2013, 2, 7, 6, 5,15, 5,21)]
    public void GetTax_WithPassagesOutside60Minutes_Should_SumEachWindowHighest( int year, int month, int day, int h1, int m1, int h2, int m2,int expectedTax)
    {
        var passages = new List<DateTime>
        {
            new(year, month, day, h1, m1, 0),
            new(year, month, day, h2, m2, 0)
        };

        var tax = _calculator.GetTax(_car, passages);

        Assert.Equal(expectedTax, tax);
    }

}
