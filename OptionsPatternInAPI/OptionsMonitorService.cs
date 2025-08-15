using Microsoft.Extensions.Options;

public class OptionsMonitorService
{
    public OptionsMonitorService(IOptionsMonitor<CustomEnvConfigOptions> optionsMonitor)
    {
        var options = optionsMonitor.CurrentValue;
        optionsMonitor.OnChange(options=>
        {
            Console.WriteLine($"Options changed! {options.PageSize}");
         });
    }
}
