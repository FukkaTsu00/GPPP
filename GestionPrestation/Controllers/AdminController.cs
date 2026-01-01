using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GestionPrestation.Models;
using GestionPrestation.Models.ViewModels;
using GestionPrestation.Services;

namespace GestionPrestation.Controllers
{
    [Authorize(Policy = "RequireAdmin")]
    public class AdminController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IPrestationService _prestationService;
        private readonly ILogger<AdminController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            IUserManagementService userManagementService,
            IPrestationService prestationService,
            ILogger<AdminController> logger,
            UserManager<ApplicationUser> userManager)
        {
            _userManagementService = userManagementService;
            _prestationService = prestationService;
            _logger = logger;
            _userManager = userManager;
        }

        // Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var users = await _userManagementService.GetAllUsersAsync();
            var allPrestations = await _prestationService.GetAllPrestationsAsync();
            
            var model = new AdminDashboardViewModel
            {
                TotalClients = users.Count(u => u.Roles.Contains("Client")),
                TotalPrestataires = users.Count(u => u.Roles.Contains("Prestataire")),
                TotalSocietes = users.Count(u => u.Roles.Contains("Societe")),
                TotalPrestations = allPrestations.Count,
                ActivePrestations = await _prestationService.GetActivePrestationsCountAsync(),
                TotalRevenue = await _prestationService.GetTotalRevenueAsync(),
                RecentPrestations = allPrestations.Take(10).ToList()
            };

            return View(model);
        }

        // User Management
        public async Task<IActionResult> Users()
        {
            var users = await _userManagementService.GetAllUsersAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(ApplicationUser user, string password, string role)
        {
            if (ModelState.IsValid)
            {
                var result = await _userManagementService.CreateUserAsync(user, password, role);
                if (result)
                {
                    TempData["Success"] = "User created successfully.";
                    return RedirectToAction(nameof(Users));
                }
                ModelState.AddModelError("", "Failed to create user.");
            }
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return View(user.User);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, ApplicationUser updatedUser)
        {
            if (ModelState.IsValid)
            {
                var result = await _userManagementService.UpdateUserAsync(id, updatedUser);
                if (result)
                {
                    TempData["Success"] = "User updated successfully.";
                    return RedirectToAction(nameof(Users));
                }
                ModelState.AddModelError("", "Failed to update user.");
            }
            return View(updatedUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateUser(string id)
        {
            var result = await _userManagementService.DeactivateUserAsync(id);
            if (result)
                TempData["Success"] = "User deactivated successfully.";
            else
                TempData["Error"] = "Failed to deactivate user.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateUser(string id)
        {
            var result = await _userManagementService.ActivateUserAsync(id);
            if (result)
                TempData["Success"] = "User activated successfully.";
            else
                TempData["Error"] = "Failed to activate user.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string role)
        {
            var result = await _userManagementService.AssignRoleAsync(userId, role);
            if (result)
                TempData["Success"] = $"Role '{role}' assigned successfully.";
            else
                TempData["Error"] = "Failed to assign role.";
            return RedirectToAction(nameof(UserDetails), new { id = userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(string userId, string role)
        {
            var result = await _userManagementService.RemoveRoleAsync(userId, role);
            if (result)
                TempData["Success"] = $"Role '{role}' removed successfully.";
            else
                TempData["Error"] = "Failed to remove role.";
            return RedirectToAction(nameof(UserDetails), new { id = userId });
        }

        // Approval Management
        public async Task<IActionResult> PendingApprovals()
        {
            var companies = await _userManagementService.GetPendingCompaniesAsync();
            var prestataires = await _userManagementService.GetPendingPrestatairesAsync();
            
            ViewBag.Companies = companies;
            ViewBag.Prestataires = prestataires;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveCompany(int id)
        {
            var result = await _userManagementService.ApproveCompanyAsync(id);
            if (result)
                TempData["Success"] = "Company approved successfully.";
            else
                TempData["Error"] = "Failed to approve company.";
            return RedirectToAction(nameof(PendingApprovals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectCompany(int id)
        {
            var result = await _userManagementService.RejectCompanyAsync(id);
            if (result)
                TempData["Success"] = "Company rejected successfully.";
            else
                TempData["Error"] = "Failed to reject company.";
            return RedirectToAction(nameof(PendingApprovals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApprovePrestataire(int id)
        {
            var result = await _userManagementService.ApprovePrestataireAsync(id);
            if (result)
                TempData["Success"] = "Prestataire approved successfully.";
            else
                TempData["Error"] = "Failed to approve prestataire.";
            return RedirectToAction(nameof(PendingApprovals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectPrestataire(int id)
        {
            var result = await _userManagementService.RejectPrestataireAsync(id);
            if (result)
                TempData["Success"] = "Prestataire rejected successfully.";
            else
                TempData["Error"] = "Failed to reject prestataire.";
            return RedirectToAction(nameof(PendingApprovals));
        }

        // Statistics & Reports
        public async Task<IActionResult> Statistics()
        {
            var statuses = await _prestationService.GetPrestationsByStatusAsync();
            var totalRevenue = await _prestationService.GetTotalRevenueAsync();
            var activePrestations = await _prestationService.GetActivePrestationsCountAsync();
            
            ViewBag.Statuses = statuses;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.ActivePrestations = activePrestations;
            return View();
        }

        // All Prestations View
        public async Task<IActionResult> AllPrestations()
        {
            var prestations = await _prestationService.GetAllPrestationsAsync();
            return View(prestations);
        }
    }
}
