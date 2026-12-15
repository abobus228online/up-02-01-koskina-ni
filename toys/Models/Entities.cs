using System;
using System.Data.Entity;
using System.Data.SqlClient;

namespace TradePractice
{
    public partial class TradeEntities
    {
        static TradeEntities()
        {
            Database.SetInitializer<TradeEntities>(null);
        }

        partial void ConfigureConnection()
        {
            string? server = Environment.GetEnvironmentVariable("UP0201_SQL_SERVER");
            string? suffix = Environment.GetEnvironmentVariable("UP0201_DB_SUFFIX");
            if (string.IsNullOrWhiteSpace(server) && string.IsNullOrEmpty(suffix)) return;

            var connection = new SqlConnectionStringBuilder(Database.Connection.ConnectionString);
            if (!string.IsNullOrWhiteSpace(server)) connection.DataSource = server;
            connection.InitialCatalog += suffix;
            Database.Connection.ConnectionString = connection.ConnectionString;
        }
    }
}
