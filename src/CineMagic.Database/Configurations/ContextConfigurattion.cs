namespace CineMagic.Database.Configurations
{
    public class ContextConfigurattion
    {
        public string ConnectionString { get; }

        public ContextConfigurattion(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
