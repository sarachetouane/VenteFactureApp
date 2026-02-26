using gestionVenteFact.Models;
using Microsoft.EntityFrameworkCore;

namespace gestionVenteFact.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LigneCommandes { get; set; }
        public DbSet<Facture> Factures { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<BonCommande> BonCommandes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Spécifier les noms de table pour éviter les conflits
            modelBuilder.Entity<Client>().ToTable("Clients");
            modelBuilder.Entity<Produit>().ToTable("Produits");
            modelBuilder.Entity<Commande>().ToTable("Commandes");
            modelBuilder.Entity<LigneCommande>().ToTable("LigneCommandes");
            modelBuilder.Entity<Facture>().ToTable("Factures");
            modelBuilder.Entity<Paiement>().ToTable("Paiements");
            modelBuilder.Entity<BonCommande>().ToTable("BonCommandes");

            // Configurer la relation entre Commande et Client
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Commandes)
                .HasForeignKey(c => c.ClientIdCL);

            // Configure one-to-one between BonCommande and Commande
            // BonCommande.IdCMD is the foreign key that points to Commande.IdCMD
            modelBuilder.Entity<BonCommande>()
                .HasOne(b => b.Commande)
                .WithOne(c => c.BonCommande)
                .HasForeignKey<BonCommande>(b => b.IdCMD);

            // Configure one-to-one between Facture and Commande
            // Facture.IdCMD is the foreign key that points to Commande.IdCMD
            modelBuilder.Entity<Facture>()
                .HasOne(f => f.Commande)
                .WithOne(c => c.Facture)
                .HasForeignKey<Facture>(f => f.IdCMD);

            base.OnModelCreating(modelBuilder);
        }
    }
}
