namespace BankingApp.Infrastructure.Configurations
{
    public class NotificationSettings
    {
        public string FromAddress { get; set; } = string.Empty;
        public string Provider { get; set; } = "smtp";
    }
}
