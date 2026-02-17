namespace Task3.Models;

public class Subscription
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime DateEnd { get; set; }
    public string Type { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
}