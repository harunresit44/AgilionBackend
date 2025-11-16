using Microsoft.EntityFrameworkCore;
using AgilionBackend.Models;

namespace AgilionBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Participant> Participants { get; set; } = null!;
        public DbSet<Round> Rounds { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Room PK olarak Code
            modelBuilder.Entity<Room>()
                .HasKey(r => r.Code);

            // Participant -> Room FK ve enum conversion
            modelBuilder.Entity<Participant>()
                .HasOne(p => p.Room)
                .WithMany(r => r.Participants)
                .HasForeignKey(p => p.RoomCode)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Participant>()
                .Property(p => p.Role)
                .HasConversion<string>();

            // Round -> Room FK
            modelBuilder.Entity<Round>()
                .HasOne(r => r.Room)
                .WithMany(rm => rm.Rounds)
                .HasForeignKey(r => r.RoomCode)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Round>()
                .HasIndex(r => new { r.RoomCode, r.Index });

        }
    }
}
