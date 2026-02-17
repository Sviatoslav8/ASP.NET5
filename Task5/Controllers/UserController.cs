using Microsoft.AspNetCore.Mvc;
using Task3.Models;
using Task3.Service;
using Task5.Filters;

namespace Task3.Controllers;
[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;
    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost("user")]
    public IActionResult AddUser(User user)
    {
        _userService.AddUser(user);
        return Ok();
    }

    [HttpPost("subscription")]
    public IActionResult AddSubscription(Subscription subscription)
    {
        _userService.AddSubscription(subscription);
        return Ok();
    }

    [HttpGet("user/letter")]
    [ResponseFilter]
    public IActionResult GetUserLetter()
    {
        var users = _userService.GetUserByNameLetter();
        return Ok(users);
    }

    [HttpGet("user/subscription")]
    [ResponseFilter]
    public IActionResult GetUserSubscription()
    {
        var users = _userService.GetUserSubscription();
        return Ok(users);
    }

    [HttpGet("user/name")]
    public IActionResult GetUserPremium()
    {
        var users = _userService.GetUserByPremium();
        return Ok(users);
    }

    [HttpGet("user/data/subscriptions")]
    public IActionResult GetUserDataSubscription()
    {
        var users = _userService.GetDataUser();
        return Ok(users);
    }

    [HttpGet("user/subscription/date")]
    public IActionResult GetUserSubscriptionDate()
    {
        var users = _userService.GetSubscriptionsFree();
        return Ok(users);
    }
    
}