using GestionPrestation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
// Use your project's correct namespace
namespace GestionPrestation.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- Application Tables ---
        public DbSet<Client> Clients { get; set; }
        public DbSet<Contrat> Contrats { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Prestation> Prestations { get; set; }
        public DbSet<Prestataire> Prestataires { get; set; }
        public DbSet<Societe> Societes { get; set; }
        public DbSet<TypeDocument> TypeDocuments { get; set; }
        // --------------------------
    }
}