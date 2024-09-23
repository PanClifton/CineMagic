namespace CineMagic.Models.Configurations
{
    public class MassTransitConfiguration
    {
        public string Host { get; }
        public string User { get; }
        public string Password { get; }

        public MassTransitConfiguration(string host, string user, string password)
        {
            Host = host;
            User = user;
            Password = password;
        }
    }
}
