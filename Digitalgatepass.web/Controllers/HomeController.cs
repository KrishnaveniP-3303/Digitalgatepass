using System.Diagnostics;
using System.Security.Claims;
using Digitalgatepass.Persistence;
using Digitalgatepass.web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly AppDbContext _dbContext;

    public HomeController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Create(int BioId, string FullName)
    {
        var user = await _dbContext.OfficeUsers.FirstOrDefaultAsync(u =>
            u.BioId == BioId && u.FullName.Trim().ToLower() == FullName.Trim().ToLower()
        );

        if (user == null)
        {
            ViewBag.Error = "Invalid Bio ID or Name";
            return View("Index");
        }

        TempData["BioId"] = user.BioId;
        TempData["FullName"] = user.FullName;

        return RedirectToAction("Reqprofile");
    }

    public IActionResult Reqprofile()
    {
        if (TempData["BioId"] == null || TempData["FullName"] == null)
        {
            return RedirectToAction("Index");
        }

        int bioId = Convert.ToInt32(TempData["BioId"]);
        string fullName = TempData["FullName"].ToString();

        var user = _dbContext.OfficeUsers.FirstOrDefault(u =>
            u.BioId == bioId && u.FullName.Trim().ToLower() == fullName.Trim().ToLower()
        );

        if (user == null)
        {
            ViewBag.Error = "User not found. Please try again.";

            return RedirectToAction("Index");
        }

        var latestRequest = _dbContext
            .PermissionReqs.Where(r => r.StaffId == user.Id)
            .OrderByDescending(r => r.Date)
            .FirstOrDefault();

        ViewBag.LatestRequestId = latestRequest?.Id;

        return View(user);
    }

    public IActionResult InvalidUser()
    {
        return View();
    }

    public IActionResult GetPhoto(int id)
    {
        var user = _dbContext.OfficeUsers.Find(id);
        if (user == null || user.PhotoBlob == null)
            return NotFound();

        return File(user.PhotoBlob, "image/jpeg");
    }

    public async Task<IActionResult> Track(int id)
    {
        var request = await _dbContext
            .PermissionReqs.Include(r => r.OfficeUser)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null)
            return NotFound();

        return View(request);
    }
}
