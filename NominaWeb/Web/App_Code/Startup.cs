using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(Startup))]


public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        // Configura SignalR
        app.MapSignalR(new HubConfiguration
        {
            EnableDetailedErrors = true,
            EnableJSONP = true
        });

    }
}