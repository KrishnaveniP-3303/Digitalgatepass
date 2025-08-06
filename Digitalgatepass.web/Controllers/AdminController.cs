using System.Drawing.Printing;
using Digitalgatepass.Domain.Entities;
using Digitalgatepass.Persistence;
using Digitalgatepass.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Digitalgatepass.web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _dbContext;

        public AdminController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> CreateUsers()
        {
            var model = new UserViewModel();
            await PopulateManagerList(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUsers(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateManagerList(model);
                return View(model);
            }

            byte[]? photoBytes = null;
            if (model.PhotoFile != null)
            {
                using var memoryStream = new MemoryStream();
                await model.PhotoFile.CopyToAsync(memoryStream);
                photoBytes = memoryStream.ToArray();
            }

            var user = new OfficeUser
            {
                BioId = model.BioId,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Department = model.Department,
                ManagerId = model.ManagerId,
                PhotoBlob = photoBytes,
            };

            _dbContext.OfficeUsers.Add(user);
            await _dbContext.SaveChangesAsync();

            TempData["Success"] = "User created successfully!";
            return RedirectToAction("CreateUsers");
        }

        public async Task<IActionResult> UserList()
        {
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

        [HttpGet]
        public async Task<IActionResult> EditUsers(int id)
        {
            var user = await _dbContext.OfficeUsers.FindAsync(id);
            if (user == null)
                return NotFound();

            var model = new UserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Department = user.Department,
                ManagerId = user.ManagerId,
            };

            await PopulateManagerList(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditUsers(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateManagerList(model);
                return View(model);
            }

            var user = await _dbContext.OfficeUsers.FindAsync(model.Id);
            if (user == null)
                return NotFound();

            user.FullName = model.FullName;
            user.Department = model.Department;

            user.ManagerId = model.ManagerId;

            if (model.PhotoFile != null)
            {
                using var memoryStream = new MemoryStream();
                await model.PhotoFile.CopyToAsync(memoryStream);
                user.PhotoBlob = memoryStream.ToArray();
            }

            _dbContext.OfficeUsers.Update(user);
            await _dbContext.SaveChangesAsync();

            TempData["Success"] = "User updated successfully!";
            return RedirectToAction("UserList");
        }

        [HttpGet]
        public IActionResult DeleteUsers(int id)
        {
            var user = _dbContext.OfficeUsers.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            var model = new UserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Department = user.Department,
                ManagerId = user.ManagerId,
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteConfirmedUser(int id)
        {
            var user = _dbContext.OfficeUsers.Find(id);
            if (user == null)
                return NotFound();

            _dbContext.OfficeUsers.Remove(user);
            _dbContext.SaveChanges();

            return RedirectToAction("UserList"); // Or wherever your user list is
        }

        // Staff Create
        public IActionResult CreateStaffs()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateStaffs(StaffViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var staff = new OfficeStaff
            {
                UserName = model.UserName,
                Email = model.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                Department = model.Department,
            };

            _dbContext.OfficeStaffs.Add(staff);
            await _dbContext.SaveChangesAsync();

            TempData["Success"] = "Staff created successfully!";
            return RedirectToAction("CreateStaffs");
        }

        // Staff List
        public async Task<IActionResult> StaffsList()
        {
            var users = await _dbContext
                .OfficeStaffs.Where(u => u.Role == "Manager" || u.Role == "Security")
                .Select(u => new StaffViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Department = u.Department,
                    Role = u.Role,
                    Email = u.Email,
                })
                .ToListAsync();

            return View(users);
        }

        // Staff Edit
        [HttpGet]
        public async Task<IActionResult> EditStaffs(int id)
        {
            var user = await _dbContext.OfficeStaffs.FindAsync(id);
            if (user == null)
                return NotFound();

            var model = new StaffViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Department = user.Department,
                Role = user.Role,
                Email = user.Email,
            };

            await PopulateUserList(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditStaffs(StaffViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateUserList(model);
                return View(model);
            }

            var user = await _dbContext.OfficeStaffs.FindAsync(model.Id);
            if (user == null)
                return NotFound();

            user.UserName = model.UserName;
            user.Department = model.Department;

            _dbContext.OfficeStaffs.Update(user);
            await _dbContext.SaveChangesAsync();

            TempData["Success"] = "User updated successfully!";
            return RedirectToAction("StaffsList");
        }

        [HttpGet]
        public IActionResult DeleteStaffs(int id)
        {
            var staff = _dbContext.OfficeStaffs.FirstOrDefault(s => s.Id == id);
            if (staff == null)
                return NotFound();

            var model = new StaffViewModel
            {
                Id = staff.Id,
                UserName = staff.UserName,
                Email = staff.Email,
                Department = staff.Department,
                Role = staff.Role,
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmedStaff(int id)
        {
            var staff = _dbContext.OfficeStaffs.Find(id);
            if (staff == null)
                return NotFound();

            _dbContext.OfficeStaffs.Remove(staff);
            _dbContext.SaveChanges();

            TempData["Success"] = "Staff deleted successfully!";
            return RedirectToAction("StaffsList");
        }

        private async Task PopulateManagerList(UserViewModel model)
        {
            var managers = await _dbContext
                .OfficeStaffs.Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.UserName,
                })
                .ToListAsync();

            model.ManagerList = managers;
        }

        private async Task PopulateUserList(StaffViewModel model)
        {
            var users = await _dbContext
                .OfficeUsers.Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.FullName,
                })
                .ToListAsync();
        }
    }
}
