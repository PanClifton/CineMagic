namespace CineMagic.Models.Messaging
{
    public class GenresEntityUpdatedMessage : CachableEntityUpdatedMessage
    {
        public GenresEntityUpdatedMessage(string entityName) : base(entityName)
        {
        }
    }
}
