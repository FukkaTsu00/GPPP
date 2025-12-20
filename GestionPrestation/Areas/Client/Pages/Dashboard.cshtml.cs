using System.Linq;
using System.Threading.Tasks;
using GestionPrestation.Data;
using GestionPrestation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionPrestation.Areas.Client.Pages
{
    [Authorize(Roles = "Client")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Remplacez 'Client' par 'Models.Client' pour lever l'ambiguïté
        public Models.Client? Profile { get; set; }
        public IList<Contrat>? Contrats { get; set; }
        public IList<Prestation>? Prestations { get; set; }

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            Profile = await _context.Clients.FirstOrDefaultAsync(c => c.ApplicationUserId == userId);

            if (Profile is not null)
            {
                Contrats = await _context.Contrats
                    .Where(c => c.IdClient == Profile!.Id) // Ajout de l'opérateur de null-forgiving
                    .OrderByDescending(c => c.DateDebut)
                    .ToListAsync();

                // Optionnel : charger prestations liées aux contrats (simple example)
                var prestationIds = Contrats.SelectMany(c => _context.Prestations.Where(p => p.Id == c.IdPrestation).Select(p => p.Id)).ToList();
                Prestations = await _context.Prestations.Where(p => prestationIds.Contains(p.Id)).ToListAsync();
            }
        }
    }
}