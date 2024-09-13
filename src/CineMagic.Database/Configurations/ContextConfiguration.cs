namespace CineMagic.Database.Configurations
{
    public sealed class ContextConfiguration
    {
        public string RootUserConnectionString { get; }
        public string ReadWriteUserConnectionString { get; }

        public ContextConfiguration(string rootUserconnectionString, string readWriteUserConnectionString)
        {
            RootUserConnectionString = rootUserconnectionString;
            ReadWriteUserConnectionString = readWriteUserConnectionString;
        }
    }
}
