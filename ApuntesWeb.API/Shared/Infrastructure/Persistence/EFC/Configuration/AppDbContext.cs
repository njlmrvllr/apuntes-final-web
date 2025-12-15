using ApuntesWeb.API.Operations.Domain.Model.Aggregates;
using ApuntesWeb.API.Operations.Domain.Model.Entities;
using ApuntesWeb.API.Products.Domain.Model.Aggregates;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;

namespace ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Application database context
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Add the created and updated interceptor
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // =======
        
        // Products Context Configuration
        builder.Entity<Medication>().HasKey(m => m.Id);
        builder.Entity<Medication>().Property(m => m.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Medication>().Property(m => m.Code).IsRequired().HasMaxLength(10);
        builder.Entity<Medication>().Property(m => m.Name).IsRequired().HasMaxLength(50);
        builder.Entity<Medication>().Property(m => m.Category).IsRequired().HasMaxLength(10);
        builder.Entity<Medication>().Property(m => m.Stock).IsRequired();
        
        // Operations Context Configuration
        builder.Entity<Prescription>().HasKey(p => p.Id);
        builder.Entity<Prescription>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Prescription>().Property(p => p.PatientId).IsRequired();
        builder.Entity<Prescription>().Property(p => p.MedicationId).IsRequired();
        builder.Entity<Prescription>().Property(p => p.Quantity).IsRequired();
        builder.Entity<Prescription>().Property(p => p.PrescribedAt).IsRequired();
        builder.Entity<Prescription>()
            .HasOne<Patient>()
            .WithMany()
            .HasForeignKey(p => p.PatientId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
                
        builder.Entity<Patient>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(p => p.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(p => p.LastName).IsRequired().HasMaxLength(50);
            entity.Property(p => p.TypeDocument).IsRequired().HasMaxLength(10);
            entity.Property(p => p.DocumentNumber).IsRequired().HasMaxLength(12);
            entity.Property(p => p.TreatmentId).IsRequired();

            entity.HasData(
                new Patient("Elena", "Torres", "DNI", "74329981", 1001) { Id = 1 },
                new Patient("Pablo", "Guerra", "DNI", "40112121", 1001) { Id = 2 },
                new Patient("Renzo", "Gutiérrez", "PASAPORTE", "AB0011234", 1002) { Id = 3 },
                new Patient("Carla", "Flores", "PASAPORTE", "AB0011235", 1002) { Id = 4 },
                new Patient("Daniel", "Romero", "RUC", "20123456789", 1003) { Id = 5 },
                new Patient("Laura", "Diaz", "RUC", "20123456788", 1003) { Id = 6 },
                new Patient("Diego", "Ramos", "DNI", "87432154", 1004) { Id = 7 },
                new Patient("Lucía", "Burga", "DNI", "40122334", 1002) { Id = 8 },
                new Patient("Mía", "Valdez", "PASAPORTE", "XZ330011", 1005) { Id = 9 },
                new Patient("Emma", "Paico", "PASAPORTE", "XZ330012", 1005) { Id = 10 }
            );
        });
        
        // ======

        // Convención de nombres snake_case
        builder.UseSnakeCaseNamingConvention();
    }
}