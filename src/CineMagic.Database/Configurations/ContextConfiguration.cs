namespace CineMagic.Database.Configurations
{
    public class ContextConfiguration
    {
        public string ConnectionString { get; }

        public ContextConfiguration(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
