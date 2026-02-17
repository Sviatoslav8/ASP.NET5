namespace Task3.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateTime Date { get; set; }
    public string Email { get; set; }
    public List<Subscription>? SubscriptionUser { get; set; } = new();
}