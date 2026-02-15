using Calculator;
using Microsoft.Extensions.DependencyInjection;
using Calculator.Library.Services;
using Calculator.Library.Contracts;
using Calculator.Library.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;

var host = Host.CreateDefaultBuilder()
    .UseContentRoot(AppContext.BaseDirectory)
    .UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration))
    .ConfigureServices((ctx, services) =>
    {
        services.Configure<CalculatorOptions>(
            ctx.Configuration.GetSection("CalculatorOptions"));
        services.AddScoped<ICalculatorService, CalculatorService>();
        services.AddSingleton<DemoApplication>();
    })
    .Build();

host.Services.GetRequiredService<DemoApplication>().Run();