using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddOptions<CustomEnvConfigOptions>().Bind(builder.Configuration.GetSection(CustomEnvConfigOptions.SectionName));

builder.Services.AddSingleton<OptionsMonitorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

//Using IOptionsMonitor to react to changes in configuration
// This allows the application to respond to changes in the configuration without needing to restart
// the application, which is useful in scenarios where configuration might change at runtime.
var optionsMonitor = app.Services.GetRequiredService<IOptionsMonitor<CustomEnvConfigOptions>>();

optionsMonitor.OnChange(options =>
{
    Console.WriteLine($"Options changed! {options.PageSize}");
});

//Using IOptions to fetch pageSize from appsettings file
app.MapGet("/weatherforecast", (IOptions<CustomEnvConfigOptions> customEnvConfigOptions) =>
{
    //var optionsMonitorService = app.Services.GetRequiredService<OptionsMonitorService>();
    var forecast =  Enumerable.Range(1, customEnvConfigOptions.Value.PageSize).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
