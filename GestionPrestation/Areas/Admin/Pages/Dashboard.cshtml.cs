using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionPrestation.Data;
using GestionPrestation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionPrestation.Areas.Admin.Pages
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public int TotalUsers { get; set; }
        public int TotalClients { get; set; }
        public int TotalPrestataires { get; set; }
        public int TotalPrestations { get; set; }
        public int TotalContrats { get; set; }
        public int TotalFactures { get; set; }
        public decimal MonthlyRevenue { get; set; }

        public List<Prestation> RecentPrestations { get; set; } = new();
        public List<Contrat> RecentContrats { get; set; } = new();

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            TotalUsers = await _userManager.Users.CountAsync();
            TotalClients = await _context.Clients.CountAsync();
            TotalPrestataires = await _context.Prestataires.CountAsync();
            TotalPrestations = await _context.Prestations.CountAsync();
            TotalContrats = await _context.Contrats.CountAsync();
            TotalFactures = await _context.Factures.CountAsync();

            var now = DateTime.UtcNow;
            MonthlyRevenue = await _context.Factures
                .Where(f => f.DateEmission.Year == now.Year && f.DateEmission.Month == now.Month)
                .Select(f => (decimal?)f.MontantHT)
                .SumAsync() ?? 0m;

            RecentPrestations = await _context.Prestations
                .Include(p => p.Prestataire)
                .OrderByDescending(p => p.DateDebut)
                .Take(5)
                .ToListAsync();

            RecentContrats = await _context.Contrats
                .Include(c => c.Client)
                .Include(c => c.Prestation)
                .OrderByDescending(c => c.DateDebut)
                .Take(10)
                .ToListAsync();
        }
    }
}