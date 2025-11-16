using CongestionTaxCalculator.Core.Domain.Repositories;
using CongestionTaxCalculator.Core.Domain.Services.Contracts;
using CongestionTaxCalculator.Core.Domain.Vehicles;
using CongestionTaxCalculator.Infrastructure;
using CongestionTaxCalculator.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CongestionTaxCalculator.Demo;

internal class Program
{
    static void Main(string[] args)
    {
        using var host = CreateHostBuilder(args).Build();

        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;

        var calculator = services.GetRequiredService<ICongestionTaxCalculator>();

        var vehicle = new Car();

        var passageTimes = new[]
        {
            new DateTime(2013, 2, 8, 6, 20, 27),
            new DateTime(2013, 2, 8, 6, 27, 00),
            new DateTime(2013, 2, 8, 14, 35, 00),
            new DateTime(2013, 2, 8, 15, 29, 00),
            new DateTime(2013, 2, 8, 15, 47, 00),
            new DateTime(2013, 2, 8, 16, 01, 00),
            new DateTime(2013, 2, 8, 16, 48, 00),
            new DateTime(2013, 2, 8, 17, 49, 00),
            new DateTime(2013, 2, 8, 18, 29, 00),
            new DateTime(2013, 2, 8, 18, 35, 00)
        };

        var totalTax = calculator.GetTax(vehicle, passageTimes);

        Console.WriteLine("Congestion Tax Calculator");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"City: Gothenburg");
        Console.WriteLine($"Vehicle: {vehicle.Type}");
        Console.WriteLine();

        Console.WriteLine("Passages:");
        foreach (var t in passageTimes.OrderBy(t => t))
        {
            Console.WriteLine($"  - {t:yyyy-MM-dd HH:mm:ss}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total tax for {passageTimes.First().Date:yyyy-MM-dd}: {totalTax} SEK");
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddDbContext<CongestionTaxDbContext>(options =>
                    options.UseSqlite("Data Source=congestion-tax.db"));

                services.AddScoped<ICongestionTaxRulesRepository, CongestionTaxRulesRepository>();

                services.AddScoped<ICongestionTaxCalculator>(static sp =>
                {
                    var repo = sp.GetRequiredService<ICongestionTaxRulesRepository>();

                    var rulesTask = repo.GetByCityNameAsync("Gothenburg");
                    rulesTask.Wait();
                    var rules = rulesTask.Result;

                    return new CongestionTaxCalculator.Core.Domain.Services.CongestionTaxCalculator(rules);
                });
            });
    }
}
