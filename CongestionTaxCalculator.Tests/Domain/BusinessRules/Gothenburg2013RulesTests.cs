using CongestionTaxCalculator.Core.Domain.BusinessRules;
using CongestionTaxCalculator.Core.Domain.Vehicles;

namespace CongestionTaxCalculator.Tests.Domain.BusinessRules;

public class Gothenburg2013RulesTests
{
    private readonly Gothenburg2013Rules _rules;

    public Gothenburg2013RulesTests()
    {
        _rules = Gothenburg2013Rules.CreateDefault2013();
    }

    [Fact]
    public void GetTollFee_Should_Return_0_For_TollFreeVehicle()
    {
        var motorbike = new Motorbike();

        var dateTime = new DateTime(2013, 2, 7, 8, 0, 0);

        var fee = _rules.GetTollFee(dateTime, motorbike);

        Assert.Equal(0, fee);
    }


    [Fact]
    public void GetTollFee_Should_Return_8_For_2013_03_26_14_25()
    {
        var car = new Car();
        var dateTime = new DateTime(2013, 3, 26, 14, 25, 0);

        var fee = _rules.GetTollFee(dateTime, car);

        Assert.Equal(8, fee);
    }

    [Fact]
    public void GetTollFee_Should_Return_0_On_Weekend()
    {
        var car = new Car();

        var saturday = new DateTime(2013, 2, 9, 8, 0, 0);

        var fee = _rules.GetTollFee(saturday, car);

        Assert.Equal(0, fee);
    }

    [Fact]
    public void GetTollFee_Should_Return_0_In_July()
    {
        var car = new Car();
        var julyDate = new DateTime(2013, 7, 10, 8, 0, 0);

        var fee = _rules.GetTollFee(julyDate, car);

        Assert.Equal(0, fee);
    }

    [Fact]
    public void GetTollFee_Should_Return_0_On_Configured_Holiday()
    {
        var car = new Car();

        var holiday = new DateTime(2013, 3, 28, 14, 7, 27);

        var fee = _rules.GetTollFee(holiday, car);

        Assert.Equal(0, fee);
    }

    [Theory]
    [InlineData(6, 0, 8)] 
    [InlineData(6, 15, 8)]
    [InlineData(6, 30, 13)]
    [InlineData(6, 45, 13)]
    [InlineData(7, 0, 18)] 
    [InlineData(7, 30, 18)]
    [InlineData(8, 0, 13)] 
    [InlineData(8, 20, 13)]
    [InlineData(8, 30, 8)] 
    [InlineData(10, 0, 8)]
    [InlineData(15, 0, 13)] 
    [InlineData(15, 20, 13)]
    [InlineData(15, 30, 18)]
    [InlineData(16, 30, 18)]
    [InlineData(17, 0, 13)] 
    [InlineData(17, 45, 13)]
    [InlineData(18, 0, 8)] 
    [InlineData(18, 20, 8)]
    [InlineData(18, 30, 0)]
    [InlineData(5, 59, 0)]
    public void GetTollFee_Should_Match_Configured_TimeIntervals(int hour, int minute, int expectedFee)
    {
        var car = new Car();
        var date = new DateTime(2013, 2, 7, hour, minute, 0);

        var fee = _rules.GetTollFee(date, car);

        Assert.Equal(expectedFee, fee);
    }

}
