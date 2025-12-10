// File: Data/ApplicationDbContext.cs

using GestionPrestation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionPrestation.Data
{
    // IdentityDbContext<TUser, TRole, TKey> is used for full Identity scaffolding.
    public class GestionPrestation : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public GestionPrestation(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- Application Tables (DbSets) ---
        // Ensure ALL your application tables are defined here
        public DbSet<Client> Clients { get; set; }
        public DbSet<Contrat> Contrats { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Prestation> Prestations { get; set; }
        public DbSet<Prestataire> Prestataires { get; set; }
        public DbSet<Societe> Societes { get; set; }
        public DbSet<TypeDocument> TypeDocuments { get; set; }
        // ------------------------------------

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // IMPORTANT: This must be called first to configure Identity tables
            base.OnModelCreating(builder);

            // Your custom model configurations can go here
        }
    }
}