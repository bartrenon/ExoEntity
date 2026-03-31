using ExoEntity.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExoEntity.Context;

internal class DataContext : DbContext
{
    public DbSet<Bibliotheque> Bibliotheques { get; set; }
    public DbSet<Emprunt> Emprunts { get; set; }
    public DbSet<Livre> Livre { get; set; }

    public DataContext(DbContextOptions options) : base(options)
    {
    }

    public DataContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=GOSVDI901\\TFTIC;Database=BibliDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}

