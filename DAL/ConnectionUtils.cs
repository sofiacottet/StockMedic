
using Microsoft.Extensions.Configuration;
using System.IO;

namespace DAL
{
    public static class ConnectionUtils
    {
        public static string GetConnectionString()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            return configuration.GetConnectionString("StockMedic")
                ?? throw new Exception("No se encontró la cadena de conexión.");
        }
    }
}
