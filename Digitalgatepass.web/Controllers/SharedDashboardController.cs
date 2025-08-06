using System.Diagnostics;
using System.Security.Claims;
using System.Security.Principal;
using Digitalgatepass.Domain.Entities;
using Digitalgatepass.Persistence;
using Digitalgatepass.web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Digitalgatepass.web.Controllers;

[Authorize(Roles = "Manager,Security,Admin")]
public class SharedDashboardController : Controller
{
    private readonly AppDbContext _dbContext;

    public SharedDashboardController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [Authorize(Roles = "Manager,Security")]
    public async Task<IActionResult> Index()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        ViewBag.Role = role;

        if (role == "Manager")
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(managerId))
            {
                return Forbid();
            }
            int parsedManagerId = int.Parse(managerId);

            var newRequests = await _dbContext
                .PermissionReqs.Where(r => r.ManagerId == parsedManagerId && r.Status == "Pending")
                .ToListAsync();

            ViewBag.NewRequestCount = newRequests.Count;
            ViewBag.StaffRequests = newRequests;
        }

        return View();
    }

    [Authorize(Roles = "Manager, Admin")]
    public async Task<IActionResult> RequestedStaffs()
    {
        var managerIdClaim = User.FindFirst("ManagerId")?.Value;
        if (managerIdClaim == null)
        {
            return Forbid();
        }

        int managerId = int.Parse(managerIdClaim);

        var requests = await _dbContext
            .PermissionReqs.Include(r => r.OfficeUser)
            .Where(r => r.OfficeUser.ManagerId == managerId)
            .ToListAsync();

        return View(requests);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _dbContext.PermissionReqs.FindAsync(id);
        if (request != null)
        {
            request.Status = "Approved";
            request.ApprovedAt = DateTime.Now; // Set the approval time
            await _dbContext.SaveChangesAsync();
        }
        return RedirectToAction("Index"); // reload list
    }

    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        var request = await _dbContext.PermissionReqs.FindAsync(id);
        if (request != null)
        {
            request.Status = "Rejected";
            await _dbContext.SaveChangesAsync();
        }
        return RedirectToAction("Index"); // reload list
    }

    [Authorize(Roles = "Security, Admin")]
    public async Task<IActionResult> SecurityDashboard()
    {
        var recentGatePasses = await _dbContext
            .PermissionReqs.Where(p => p.Status == "Approved")
            .Select(p => new
            {
                Id = p.OfficeUser.Id,
                UserName = p.OfficeUser.FullName,
                p.Status,
                p.Date,
            })
            .ToListAsync();

        ViewBag.RecentGatePasses = recentGatePasses;

        return View();
    }

    [Authorize(Roles = "Manager")]
    public IActionResult ManagerFeature() => View();

    [Authorize(Roles = "Security")]
    public IActionResult SecurityFeature() => View();

    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> ViewStaffs()
    {
        int managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value); // or use Role-based Claim
        var StaffsList = await _dbContext
            .OfficeUsers.Where(u => u.ManagerId == managerId)
            .ToListAsync();

        ViewBag.StaffUnderManager = StaffsList;
        return View();
    }

    [Authorize(Roles = "Manager,Security")]
    public async Task<IActionResult> ViewProfile(int id)
    {
        var staff = await _dbContext.OfficeUsers.FirstOrDefaultAsync(x => x.Id == id);

        if (staff == null)
        {
            return NotFound();
        }

        return View(staff);
    }

    [HttpGet]
    [Authorize(Roles = "Security")]
    public async Task<IActionResult> TodayapprovedList()
    {
        var today = DateTime.Today;
        var recentGatePasses = await _dbContext
            .PermissionReqs.Where(p => p.Date.Date == DateTime.Today)
            .Where(p => p.Status == "Approved")
            .Take(8)
            .Select(p => new
            {
                id = p.OfficeUser.Id,
                UserName = p.OfficeUser.FullName,
                Status = p.Status,
                Date = p.Date,
                ExitedAt = p.ExitedAt.HasValue
                    ? p.ExitedAt.Value.ToString("yyyy-MM-dd HH:mm")
                    : "Not Exited",
            })
            .ToListAsync();

        ViewBag.RecentGatePasses = recentGatePasses;

        return Json(recentGatePasses);
    }

    [HttpPost]
    [Authorize(Roles = "Security")]
    public async Task<IActionResult> Exit(int id) // id = StaffId
    {
        var today = DateTime.Today;

        var gatepass = await _dbContext
            .PermissionReqs.Where(p =>
                p.StaffId == id && p.Status == "Approved" && p.Date.Date == today
            )
            .FirstOrDefaultAsync();

        if (gatepass == null)
        {
            TempData["Error"] = "No approved gate pass found for this staff today.";
            return RedirectToAction("Index");
        }

        gatepass.Status = "Exited"; // Update status
        gatepass.ExitedAt = DateTime.Now;
        await _dbContext.SaveChangesAsync();

        TempData["Success"] = "Gate pass marked as exited.";
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Security")]
    public async Task<IActionResult> TodayExitedList()
    {
        var today = DateTime.Today;

        var recentEGatePasses = await _dbContext
            .PermissionReqs.Where(p =>
                p.Status == "Exited" && p.ExitedAt.HasValue && p.ExitedAt.Value.Date == today
            )
            .Select(p => new
            {
                id = p.OfficeUser.Id,
                UserName = p.OfficeUser.FullName,
                p.Status,
                Date = p.Date.ToString("yyyy-MM-dd"),
                ExitedAt = p.ExitedAt.HasValue
                    ? p.ExitedAt.Value.ToString("yyyy-MM-dd HH:mm")
                    : "Not Available",
            })
            .Take(8)
            .ToListAsync();

        return Json(recentEGatePasses);
    }
}
