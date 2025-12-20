using System.Linq;
using System.Threading.Tasks;
using GestionPrestation.Data;
using GestionPrestation.Models;
using PrestataireModel = GestionPrestation.Models.Prestataire;
using PrestationModel = GestionPrestation.Models.Prestation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionPrestation.Areas.Prestataire.Pages
{
    [Authorize(Roles = "Prestataire")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PrestataireModel? Profile { get; set; }
        public IList<PrestationModel>? Prestations { get; set; }
        public decimal TotalEarnings { get; set; }

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            Profile = await _context.Prestataires.FirstOrDefaultAsync(p => p.ApplicationUserId == userId);

            if (Profile is not null)
            {
                Prestations = await _context.Prestations
                    .Where(p => p.IdPrestataire == Profile.Id)
                    .OrderByDescending(p => p.DateDebut)
                    .ToListAsync();

                TotalEarnings = Prestations?.Sum(p => p.MontantTotal) ?? 0m;
            }
        }
    }
}