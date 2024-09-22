namespace CineMagic.Models.Messaging;

public abstract class CachableEntityUpdatedMessage
{
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string EntityName { get; }
    public string EntityState { get; }

    protected CachableEntityUpdatedMessage(string entityName, string entityState)
    {
        EntityName = entityName;
        EntityState = entityState;
    }
}
