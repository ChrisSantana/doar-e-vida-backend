using Microsoft.EntityFrameworkCore;
using DonatingIsLife.Domain.Entities;
using DonatingIsLife.Domain.Enums;

namespace DonatingIsLife.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Address> Addresses { get; set; }
    public DbSet<BloodCenter> BloodCenters { get; set; }
    public DbSet<BloodCenterConfigurationVacancy> BloodCenterConfigurationVacancies { get; set; }
    public DbSet<BloodCenterAlternativeVacancy> BloodCenterAlternativeVacancies { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserAuth> UserAuths { get; set; }
    public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
    public DbSet<EmailVerificationCode> EmailVerificationCodes { get; set; }
    public DbSet<BloodDonation> BloodDonations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Address
        modelBuilder.Entity<Address>(entity =>
        {
            entity.ToTable("addresses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Street).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Number).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Neighborhood).IsRequired().HasMaxLength(100);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.State).IsRequired().HasMaxLength(2);
            entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Complement).HasMaxLength(255);
            entity.Property(e => e.Latitude).HasPrecision(10, 7);
            entity.Property(e => e.Longitude).HasPrecision(10, 7);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
        });

        // Configure BloodCenter
        modelBuilder.Entity<BloodCenter>(entity =>
        {
            entity.ToTable("blood_centers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LegalName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.TradeName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Document).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Website).HasMaxLength(255);
            entity.Property(e => e.OperatingHours).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.Address)
                .WithMany()
                .HasForeignKey(e => e.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure BloodCenterConfigurationVacancy
        modelBuilder.Entity<BloodCenterConfigurationVacancy>(entity =>
        {
            entity.ToTable("blood_center_configuration_vacancies");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.RecurrenceType).IsRequired()
                .HasConversion<string>();
            entity.Property(e => e.Weekdays).HasMaxLength(50);
            entity.Property(e => e.SlotsPerDay).IsRequired();
            entity.Property(e => e.StartTime).IsRequired();
            entity.Property(e => e.EndTime).IsRequired();
            entity.Property(e => e.Active).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.BloodCenter)
                .WithMany(b => b.ConfigurationVacancies)
                .HasForeignKey(e => e.BloodCenterId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Address)
                .WithMany()
                .HasForeignKey(e => e.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure BloodCenterAlternativeVacancy
        modelBuilder.Entity<BloodCenterAlternativeVacancy>(entity =>
        {
            entity.ToTable("blood_center_alternative_vacancies");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.AvailableAmount).IsRequired();
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.Blocked).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.BloodCenter)
                .WithMany(b => b.AlternativeVacancies)
                .HasForeignKey(e => e.BloodCenterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Gender).HasConversion<string>();
            entity.Property(e => e.BloodType).HasConversion<string>();
            entity.Property(e => e.RhFactor).HasConversion<string>();
            entity.Property(e => e.UserType).IsRequired().HasConversion<string>();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasIndex(e => e.Email);

            entity.HasOne(e => e.Address)
                .WithMany()
                .HasForeignKey(e => e.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure UserAuth
        modelBuilder.Entity<UserAuth>(entity =>
        {
            entity.ToTable("user_auths");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Provider).IsRequired().HasConversion<string>();
            entity.Property(e => e.ProviderUid).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PhotoUrl).HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired().HasConversion<string>();
            entity.Property(e => e.EmailVerified).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasIndex(e => new { e.Provider, e.ProviderUid }).IsUnique();
            entity.HasIndex(e => e.Email);

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserAuths)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure UserRefreshToken
        modelBuilder.Entity<UserRefreshToken>(entity =>
        {
            entity.ToTable("user_refresh_tokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.IsRevoked).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.UserAuth)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(e => e.UserAuthId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure EmailVerificationCode
        modelBuilder.Entity<EmailVerificationCode>(entity =>
        {
            entity.ToTable("email_verification_codes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CodeHash).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.IsUsed).IsRequired();
            entity.Property(e => e.AttemptCount).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.UserAuth)
                .WithMany(u => u.EmailVerificationCodes)
                .HasForeignKey(e => e.UserAuthId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure BloodDonation
        modelBuilder.Entity<BloodDonation>(entity =>
        {
            entity.ToTable("blood_donations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ScheduledDate).IsRequired();
            entity.Property(e => e.ScheduledTime).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasConversion<string>();
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            entity.HasOne(e => e.User)
                .WithMany(u => u.BloodDonations)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SlotConfiguration)
                .WithMany(s => s.BloodDonations)
                .HasForeignKey(e => e.SlotConfigurationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
