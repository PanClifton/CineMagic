namespace CineMagic.Models.Messaging;

public abstract class CachableEntityUpdatedMessage
{
    public string EntityName { get; }

    protected CachableEntityUpdatedMessage(string entityName)
    {
        EntityName = entityName;
    }
}
