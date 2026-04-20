using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
public class AccountController : Controller
{
    private readonly AppDbContext _context;
    public AccountController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Login() => View();
    [HttpPost]
    public IActionResult Login(User u)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Username == u.Username && x.Password == u.Password);

        if (user != null)
        {
            HttpContext.Session.SetString("user", user.Username);
            return RedirectToAction("Index", "Dashboard");
        }

        ViewBag.Error = "Sai tài khoản!";
        return View();
    }
}

