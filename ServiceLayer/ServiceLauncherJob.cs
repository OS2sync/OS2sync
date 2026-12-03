using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Quartz;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Organisation.ServiceLayer
{
    [DisallowConcurrentExecution]
    public class ServiceLauncherJob : IJob
    {
        private bool initialized = false;

        public Task Execute(IJobExecutionContext context)
        {
            if (!initialized)
            {
                initialized = true;

                // Initialize BusinessLayer
                BusinessLayer.Initializer.Init();

                // Initialize SchedulingLayer (if enabled)
                if (IntegrationLayer.OrganisationRegistryProperties.AppSettings.SchedulerSettings.Enabled)
                {
                    SchedulingLayer.SyncJobRunner.InitAsync();
                }

                BuildHost().Run();
            }

            return Task.CompletedTask;
        }

        private static IHost BuildHost()
        {
            var sslSettings = IntegrationLayer.OrganisationRegistryProperties.AppSettings.SslSettings;

            return new HostBuilder()
                .UseContentRoot(Directory.GetCurrentDirectory())
                .ConfigureWebHost(webBuilder =>
                {
                    if (sslSettings.Enabled)
                    {
                        webBuilder.UseKestrel(options =>
                        {
                            options.Listen(IPAddress.Any, 5000, listenOptions =>
                            {
                                listenOptions.UseHttps(sslSettings.KeystorePath, sslSettings.KeystorePassword);
                            });
                        });
                    }
                    else
                    {
                        webBuilder
                            .UseKestrel()
                            .UseUrls("http://*:5000");
                    }

                    webBuilder
                        .UseIISIntegration()
                        .UseStartup<Startup>();
                })
                .Build();
        }
    }
}
