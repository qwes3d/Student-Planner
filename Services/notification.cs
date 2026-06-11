public class NotificationService
{
    public List<string> Notifications { get; set; } = new();

    public void Add(string message)
    {
        Notifications.Insert(0, message);
    }

    public int Count => Notifications.Count;
}