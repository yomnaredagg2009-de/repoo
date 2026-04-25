using Cinema.Models;
using Microsoft.EntityFrameworkCore;
using Cinema.ViewModels;

namespace Cinema.Date
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movies> Movies { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Showtimes> Showtimes { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(e => e.bookings)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Movies>()
                .HasMany(e => e.showtiems)
                .WithOne(e => e.Movies)
                .HasForeignKey(e => e.MovieId);

            modelBuilder.Entity<Hall>()
                .HasMany(e => e.showtimes)
                .WithOne(e => e.Hall)
                .HasForeignKey(e => e.HallId);

            modelBuilder.Entity<Showtimes>()
                .HasMany(e => e.bookings)
                .WithOne(e => e.Showtimes)
                .HasForeignKey(e => e.ShowtiemId);

        }
        public DbSet<Cinema.ViewModels.ShowingMHVM> ShowingMHVM { get; set; } = default!;
    }
}
