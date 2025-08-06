using System.Diagnostics;
using System.Security.Claims;
using Digitalgatepass.Domain.Entities;
using Digitalgatepass.Persistence;
using Digitalgatepass.web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Digitalgatepass.web.Controllers;

public class PermissionController : Controller
{
    private readonly AppDbContext _dbContext;

    public PermissionController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<IActionResult> Request(PermissionReq permissionReq)
    {
        var staff = await _dbContext.OfficeUsers.FirstOrDefaultAsync(u =>
            u.Id == permissionReq.StaffId
        );

        if (staff == null)
        {
            ModelState.AddModelError("", "Invalid StaffId. User not found.");
            return View("Request", permissionReq);
        }

        var permission = new PermissionReq
        {
            StaffId = staff.Id,
            ManagerId = permissionReq.ManagerId,
            Reason = permissionReq.Reason,
            Date = permissionReq.Date,
            OutTime = permissionReq.OutTime,
            OfficeUserId = staff.Id,
            Status = "Pending",
        };

        _dbContext.PermissionReqs.Add(permission);
        await _dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Permission request submitted successfully.";
        return RedirectToAction("Index", "Home");
    }
}
