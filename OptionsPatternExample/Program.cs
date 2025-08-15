// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

//Creating host application builder
var builder = Host.CreateApplicationBuilder(args);

IHostEnvironment env = builder.Environment;

//Adding configuration from appsettings.json
// important to add configuration in .csproj file to copy appsettings.json to output directory for development purposes
// <ItemGroup>
//   <None Update="appsettings.json">
//     <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
//   </None>
// </ItemGroup>

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true).
AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: false, reloadOnChange: true);

// CustomConfigOptions customConfigOptions = new();

// builder.Configuration.GetSection("CustomConfiguration").Bind(customConfigOptions);

builder.Services.AddOptions<CustomConfigOptions>().Bind(builder.Configuration.GetSection(CustomConfigOptions.SectionName));
var customConfigOptions = builder.Services.BuildServiceProvider().GetRequiredService<IOptions<CustomConfigOptions>>().Value;

System.Console.WriteLine("Options Pattern Example");
System.Console.WriteLine("---------------------------------");
System.Console.WriteLine("Configuration Values:");
System.Console.WriteLine("Location: " + customConfigOptions.Location);
System.Console.WriteLine("Region: " + customConfigOptions.Region);
