using Microsoft.EntityFrameworkCore;
using Task3.Models;
using Task3.Storage;

namespace Task3.Service;

public class UserService
{
    private readonly DataContext _context;
    public UserService(DataContext context)
    {
        _context = context;
    }

    public void AddUser(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public List<User> GetUserSubscription()
    {
        var findUsers = _context.Users.Include(u=>u.SubscriptionUser).Where(s => s.SubscriptionUser.Any());
        return findUsers.ToList();
    }

    public List<Subscription> GetSubscriptionsFree()
    {
        var findSubscription = _context.Subscriptions.Where(s=>s.Type == "Free" && s.DateEnd <= DateTime.Now);
        return findSubscription.ToList();
    }

    public void AddSubscription(Subscription subscription)
    {
        _context.Subscriptions.Add(subscription);
        _context.SaveChanges();
    }

    public User GetDataUser()
    {
        var findUser = _context.Users
            .Include(u => u.SubscriptionUser)
            .OrderByDescending(u => u.SubscriptionUser.Count)
            .FirstOrDefault();
        return findUser;
    }

    public List<User> GetUserByNameLetter()
    {
        var findUsers = _context.Users.Where(u=>u.Name.ToLower().StartsWith("A")).ToList();
        return findUsers;
    }

    public List<string> GetUserByPremium()
    {
        var findUsers = _context.Users.Include(u=>u.SubscriptionUser).Where(u=> u.SubscriptionUser.Any(s=>s.Type == "Premium")).Select(u=>u.Name).Take(5).ToList();
        return findUsers;
    }
}