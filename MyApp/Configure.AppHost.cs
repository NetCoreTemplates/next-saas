using MyApp.ServiceInterface;
using ServiceStack.NativeTypes.TypeScript;

[assembly: HostingStartup(typeof(MyApp.AppHost))]

namespace MyApp;

public class AppHost() : AppHostBase("Acme"), IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder
        .ConfigureServices((Action<WebHostBuilderContext, IServiceCollection>)((context, services) => {
            // Configure ASP.NET Core IOC Dependencies
            services.AddSingleton(context.Configuration.GetSection(nameof(AppConfig))?.Get<AppConfig>()
                ?? new AppConfig {
                        BaseUrl = context.HostingEnvironment.IsDevelopment()
                            ? "https://localhost:5001"  
                            : Environment.GetEnvironmentVariable("KAMAL_DEPLOY_HOST"),
                    });
            }));

    // Configure your AppHost with the necessary configuration and dependencies your App needs
    public override void Configure()
    {
        TypeScriptGenerator.InsertTsNoCheck = true;
        
        SetConfig(new HostConfig {
        });

        // Connections opened for a request record its user in the audit columns of the rows they write, and are
        // confined to the organization the request is for (IRequireWorkspace). Requests that aren't for an
        // organization can't use tables owned by one. This covers Db in Services and the connections AutoQuery opens.
        // The connection is disposed if this throws, e.g. the user isn't a member of the organization.
        DbConnectionRequestFilters.Add((db, req) => db.ForRequest(req));
    }

    // Prefer the deployment secret. The checked-in OSS key keeps forks and pull
    // request builds reproducible when GitHub correctly withholds repository secrets.
    public static void RegisterKey()
    {
        const string ossLicense = "OSS BSD-3-Clause 2027 https://github.com/ServiceStack/ServiceStack grD8v0jjGY6WK73ab1VQnF6LEQRhfsqUUc+KcR2AXxMhOzLtIHkPqNWN0zss3FUKbuQ+9cPrY8QzA0lHNAzwL9izxfwP8xKhxGb/UENQI7cptBdqSs3IIa1wezUiOVlQUJChYqsl2BVxlzQxGv4bh1PSq72dQA6EopjWSNPa6xQ=";
        var configuredLicense = Environment.GetEnvironmentVariable("SERVICESTACK_LICENSE");
        ServiceStack.Licensing.RegisterLicense(
            string.IsNullOrWhiteSpace(configuredLicense) ? ossLicense : configuredLicense);
    }
}
