namespace CineMagic.Models.Messaging
{
    public sealed class GenresEntityUpdatedMessage : CachableEntityUpdatedMessage
    {
        public GenresEntityUpdatedMessage(string entityName, string entityState) : base(entityName, entityState)
        {
        }
    }
}
