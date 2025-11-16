namespace BankingApp.Infrastructure.Configurations
{
    public class DatabaseConfiguration
    {
        public string Provider { get; set; } = "Sqlite";
        public string ConnectionString { get; set; } = string.Empty;
    }
}
