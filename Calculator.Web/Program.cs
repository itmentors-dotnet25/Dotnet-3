using Calculator.Library.Configuration;
using Calculator.Library.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
});



builder.Services.AddControllersWithViews();

builder.Services.Configure<CalculatorOptions>(
    builder.Configuration.GetSection("CalculatorOptions")
    );

builder.Services.AddTransient<ICalculatorService, CalculatorService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculator}/{action=Index}/{id?}");

app.Run();

/*
    JIT (Just-In-Time) компиляция при первом запуске метода, оптимизация под текущую среду. ()
    R2R (Ready-To-Run) предварительная компиляция в нативный код при публикации, быстрый запуск, но больший размер. (для десктопа)
*/

/*
    Singleton  один экземпляр на всё приложение.
    Scoped один экземпляр на область (например, один запрос HTTP).
    Transient новый экземпляр при каждом разрешении зависимости.
*/
