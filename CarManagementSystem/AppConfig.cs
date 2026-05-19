using Microsoft.Extensions.Configuration;

namespace CarManagementSystem
{
    public static class AppConfig
    {
        private static readonly IConfigurationRoot Config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        public static string ConnectionString =>
            Config.GetConnectionString("DefaultConnectionString")
            ?? throw new InvalidOperationException("Missing connection string: DefaultConnectionString");
    }
}
