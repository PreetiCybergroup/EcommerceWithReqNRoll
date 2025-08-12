using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpecflowDemo.Utilities;
using System;
using System.IO;
using Reqnroll;

//[assembly: Reqnroll.Infrastructure.ReqnrollStartup(typeof(ReqnrollStartup))]

public class ReqnrollStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        Console.WriteLine("✅ ConfigureServices is running...");

        // Register DriverContext
        services.AddScoped<DriverContext>();

        // Register IConfiguration from appsettings.json
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        services.AddSingleton<IConfiguration>(config);
    }
}
