using Microsoft.EntityFrameworkCore;
using WebApplication.DataAccess.Models;

namespace WebApplication.DataAccess;

public class ReservationsDbContext : DbContext
{
    public ReservationsDbContext(DbContextOptions<ReservationsDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Salle> Salles => Set<Salle>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Salle>()
            .Property(x => x.Nom)
            .IsRequired();
    }
}