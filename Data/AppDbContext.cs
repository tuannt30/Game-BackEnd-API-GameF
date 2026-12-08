using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<CharacterClass> CharacterClasses => Set<CharacterClass>();
    public DbSet<TopupPackage> TopupPackages => Set<TopupPackage>();
    public DbSet<TopupOrder> TopupOrders => Set<TopupOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(account => account.Id);
            entity.Property(account => account.Username).HasMaxLength(50).IsRequired();
            entity.Property(account => account.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(account => account.AccountCode).HasMaxLength(10).IsRequired();
            entity.Property(account => account.Balance).HasDefaultValue(0);
            entity.Property(account => account.RoleId).HasDefaultValue(2);
            entity.Property(account => account.CreatedAt).IsRequired();
            entity.HasIndex(account => account.Username).IsUnique();
            entity.HasIndex(account => account.AccountCode).IsUnique();
            entity.HasOne(account => account.Role)
                .WithMany(role => role.Accounts)
                .HasForeignKey(account => account.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(account => account.Characters)
                .WithOne(character => character.Account)
                .HasForeignKey(character => character.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(account => account.TopupOrders)
                .WithOne(order => order.Account)
                .HasForeignKey(order => order.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(account => account.ProcessedTopupOrders)
                .WithOne(order => order.ProcessedBy)
                .HasForeignKey(order => order.ProcessedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Character>(entity =>
        {
            entity.HasKey(character => character.Id);
            entity.Property(character => character.Name).HasMaxLength(50).IsRequired();
            entity.Property(character => character.ClassId).IsRequired();
            entity.Property(character => character.Level).HasDefaultValue(1);
            entity.Property(character => character.Hp).IsRequired();
            entity.Property(character => character.Attack).IsRequired();
            entity.Property(character => character.Defense).IsRequired();
            entity.Property(character => character.CreatedAt).IsRequired();
            entity.HasOne(character => character.CharacterClass)
                .WithMany(characterClass => characterClass.Characters)
                .HasForeignKey(character => character.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Name).HasMaxLength(20).IsRequired();
            entity.HasIndex(role => role.Name).IsUnique();
            entity.HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Player" }
            );
        });

        modelBuilder.Entity<CharacterClass>(entity =>
        {
            entity.HasKey(characterClass => characterClass.Id);
            entity.Property(characterClass => characterClass.Name).HasMaxLength(30).IsRequired();
            entity.HasIndex(characterClass => characterClass.Name).IsUnique();
            entity.HasData(
                new CharacterClass { Id = 1, Name = "Warrior", BaseHp = 150, BaseAttack = 12, BaseDefense = 10, HpPerLevel = 20, AttackPerLevel = 3, DefensePerLevel = 3 },
                new CharacterClass { Id = 2, Name = "Mage", BaseHp = 90, BaseAttack = 18, BaseDefense = 4, HpPerLevel = 10, AttackPerLevel = 5, DefensePerLevel = 1 },
                new CharacterClass { Id = 3, Name = "Archer", BaseHp = 110, BaseAttack = 15, BaseDefense = 6, HpPerLevel = 14, AttackPerLevel = 4, DefensePerLevel = 2 }
            );
        });

        modelBuilder.Entity<TopupPackage>(entity =>
        {
            entity.HasKey(topupPackage => topupPackage.Id);
            entity.Property(topupPackage => topupPackage.Name).HasMaxLength(50).IsRequired();
            entity.Property(topupPackage => topupPackage.Price).IsRequired();
            entity.Property(topupPackage => topupPackage.Xu).IsRequired();
            entity.Property(topupPackage => topupPackage.BonusXu).IsRequired();
            entity.Property(topupPackage => topupPackage.IsActive).IsRequired();
            entity.HasData(
                new TopupPackage { Id = 1, Name = "Gói Đồng", Price = 20000, Xu = 200, BonusXu = 0, IsActive = true },
                new TopupPackage { Id = 2, Name = "Gói Bạc", Price = 50000, Xu = 500, BonusXu = 25, IsActive = true },
                new TopupPackage { Id = 3, Name = "Gói Vàng", Price = 100000, Xu = 1000, BonusXu = 100, IsActive = true },
                new TopupPackage { Id = 4, Name = "Gói Kim Cương", Price = 200000, Xu = 2000, BonusXu = 300, IsActive = true }
            );
        });

        modelBuilder.Entity<TopupOrder>(entity =>
        {
            entity.HasKey(topupOrder => topupOrder.Id);
            entity.Property(topupOrder => topupOrder.Amount).IsRequired();
            entity.Property(topupOrder => topupOrder.XuReceived).IsRequired();
            entity.Property(topupOrder => topupOrder.TransferContent).HasMaxLength(10).IsRequired();
            entity.Property(topupOrder => topupOrder.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(topupOrder => topupOrder.Note).HasMaxLength(255);
            entity.Property(topupOrder => topupOrder.CreatedAt).IsRequired();
            entity.Property(topupOrder => topupOrder.ProcessedAt);
            entity.HasOne(topupOrder => topupOrder.Account)
                .WithMany(account => account.TopupOrders)
                .HasForeignKey(topupOrder => topupOrder.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(topupOrder => topupOrder.Package)
                .WithMany(topupPackage => topupPackage.Orders)
                .HasForeignKey(topupOrder => topupOrder.PackageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(topupOrder => topupOrder.ProcessedBy)
                .WithMany(account => account.ProcessedTopupOrders)
                .HasForeignKey(topupOrder => topupOrder.ProcessedById)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}