namespace CineMagic.Models.Messaging
{
    public class GenresEntityUpdatedMessage : CachableEntityUpdatedMessage
    {
        public GenresEntityUpdatedMessage(string entityName, string entityState) : base(entityName, entityState)
        {
        }
    }
}
