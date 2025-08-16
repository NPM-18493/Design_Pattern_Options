# Options Pattern

Options pattern gives us ability to access configuration settings from appsettings.json files in a strongly typed way.

## What problem it solves?

Earlier, configuration values were read like

`var connectionString = configuration.GetSection("ConnectionStrings").GetValue<string>("DB");`

Problem with this approach is we have to hardcode section name and key name of the configuration we are trying to read. Options pattern provides way to read configuration section and its values in an class object.

## How it solves the problem?

Options pattern offers 3 variants.
1. Options: Simple one to provide values present in appsettings file. If appsetting file value is changed then it DOES NOT capture it.
  Console App: https://github.com/NPM-18493/Design_Pattern_Options/blob/main/OptionsPatternExample/Program.cs
  Web API: https://github.com/NPM-18493/Design_Pattern_Options/blob/76b1898446790aaaf2342f186c4c051eb90daabe/OptionsPatternInAPI/Program.cs#L40

2. OptionsSnapshot: It also provides values from appsettings file but its instance is scoped in nature. Therefore, if value is changed in between 2 API calls then 2nd time new value will be given.
3. OptionsMonitor: It scope is singleton but gives latest value when fetched. It also gives a way to subscribe a function to value change events. It allows us to react to the change in config value.
  https://github.com/NPM-18493/Design_Pattern_Options/blob/76b1898446790aaaf2342f186c4c051eb90daabe/OptionsPatternInAPI/Program.cs#L32




