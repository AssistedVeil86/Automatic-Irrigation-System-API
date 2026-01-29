using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Enums;

namespace PlantAPI.VSA.Infrastructure.Data;

public class PlantsDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Plant> Plants { get; set; }
    public DbSet<Lecture> Lectures { get; set; }
    
    public PlantsDbContext(DbContextOptions<PlantsDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        //Primary Keys
        modelBuilder.Entity<User>().HasKey(u => u.Id);
        modelBuilder.Entity<Plant>().HasKey(p => p.Id);
        modelBuilder.Entity<Lecture>().HasKey(l => l.Id);
        
        //Relationships
        modelBuilder.Entity<Plant>().HasOne(p => p.User).WithOne(u => u.Plant)
            .HasForeignKey<Plant>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lecture>().HasOne(l => l.Plant).WithMany(p => p.Lectures)
            .HasForeignKey(l => l.PlantId).OnDelete(DeleteBehavior.Cascade);
        
        //Plant Entity Configurations
        modelBuilder.Entity<Plant>(entity =>
        {
            entity.Property(p => p.Name)
                .HasMaxLength(100).IsRequired();

            entity.Property(p => p.Type)
                .HasMaxLength(120).IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(300).IsRequired();
        });
        
        //User Entity Configurations
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(p => p.Username)
                .HasMaxLength(500).IsRequired();

            entity.Property(p => p.PasswordHash)
                .HasMaxLength(70).IsRequired();

            entity.Property(p => p.RefreshToken)
                .HasMaxLength(50);

            entity.Property(p => p.Email)
                .HasMaxLength(150).IsRequired();

            entity.HasIndex(p => p.Username).IsUnique();
            entity.HasIndex(p => p.Email).IsUnique();
        });
        
        SeedInitialData(modelBuilder);
    }
    
    private void SeedInitialData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin", 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin1234!"),
                Email = "admin@ecommerce.com",
                Role = UserRole.Admin,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            }
        );
    }
}