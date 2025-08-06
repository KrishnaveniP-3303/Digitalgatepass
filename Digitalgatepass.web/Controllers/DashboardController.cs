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

public class DashboardController : Controller
{
    private readonly AppDbContext _dbContext;

    public DashboardController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminDashboard()
    {
        var totalGatepass = await _dbContext.PermissionReqs.CountAsync();

        var todaysGatePasses = await _dbContext
            .PermissionReqs.Where(p => p.Date.Date == DateTime.Today)
            .CountAsync();

        var totalapproved = await _dbContext
            .PermissionReqs.Where(p => p.Status == "Approved")
            .CountAsync();

        var totalRejected = await _dbContext
            .PermissionReqs.Where(p => p.Status == "Rejected")
            .CountAsync();

        var recentGatePasses = await _dbContext
            .PermissionReqs.OrderByDescending(p => p.Date)
            .Take(8)
            .Select(p => new
            {
                UserName = p.OfficeUser.FullName,
                p.Status,
                p.Date,
            })
            .ToListAsync();

        ViewBag.TotalGatepass = totalGatepass;
        ViewBag.TodaysGatePasses = todaysGatePasses;
        ViewBag.TotalApproved = totalapproved;
        ViewBag.TotalRejected = totalRejected;
        ViewBag.RecentGatePasses = recentGatePasses;

        var users = await _dbContext
            .OfficeUsers.Select(u => new UserViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Department = u.Department,
                ManagerId = u.ManagerId,
            })
            .ToListAsync();

        return View(users);
    }
}
