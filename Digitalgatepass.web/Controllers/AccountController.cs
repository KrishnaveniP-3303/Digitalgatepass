using System.Diagnostics;
using System.Security.Claims;
using Digitalgatepass.Persistence;
using Digitalgatepass.web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Digitalgatepass.web.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _dbContext;

    public AccountController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password) // User Entered data as parameter
    {
        var user = await _dbContext.OfficeStaffs.FirstOrDefaultAsync(u => u.UserName == username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        var claims = new List<Claim> //for storing the user data
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("UserId", user.Id.ToString()),
        };

        if (user.Role == "Manager")
        {
            claims.Add(new Claim("ManagerId", user.Id.ToString()));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (user.Role == "Admin")
            return RedirectToAction("AdminDashboard", "Dashboard");

        return RedirectToAction("Index", "SharedDashboard");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
