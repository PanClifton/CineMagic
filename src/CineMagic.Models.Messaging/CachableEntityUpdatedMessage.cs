namespace CineMagic.Models.Messaging;

public abstract class CachableEntityUpdatedMessage
{
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string EntityName { get; }

    protected CachableEntityUpdatedMessage(string entityName)
    {
        EntityName = entityName;
    }
}
