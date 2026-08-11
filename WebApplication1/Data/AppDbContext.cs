using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

/// <summary>
/// Uygulamanın veritabanı bağlamı (DbContext).
/// Entity Framework Core'un kalbi - C# sınıflarını SQL tablolarına eşler.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Personeller tablosu
    /// </summary>
    public DbSet<Employee> Employees { get; set; }

    /// <summary>
    /// Departmanlar tablosu
    /// </summary>
    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ============================================================================
        //  EMPLOYEE (PERSONEL) KONFIGÜRASYONU
        // ============================================================================

        // Email unique - aynı e-posta ile ikinci kayıt yapılamaz
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique();

        // Username unique
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Username)
            .IsUnique();

        // Role default değer
        modelBuilder.Entity<Employee>()
            .Property(e => e.Role)
            .HasConversion<int>()
            .HasDefaultValue(UserRole.User);

        // IsActive default true
        modelBuilder.Entity<Employee>()
            .Property(e => e.IsActive)
            .HasDefaultValue(true);

        // Salary default 0
        modelBuilder.Entity<Employee>()
            .Property(e => e.Salary)
            .HasDefaultValue(0m);

        // CreatedDate default
        modelBuilder.Entity<Employee>()
            .Property(e => e.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        // ============================================================================
        //  DEPARTMENT (DEPARTMAN) KONFIGÜRASYONU
        // ============================================================================

        // Name unique
        modelBuilder.Entity<Department>()
            .HasIndex(d => d.Name)
            .IsUnique();

        modelBuilder.Entity<Department>()
            .Property(d => d.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()");

        // ============================================================================
        //  İLİŞKİLER (RELATIONSHIPS)
        // ============================================================================

        // Employee -> Department (Many-to-One)
        // Bir departmanın birden fazla personeli olabilir, ama her personel tek departmana bağlı
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict); // Departman silinince personeller silinmesin

        // Department -> Employee (Manager, Self-referencing)
        // Bir departmanın bir müdürü olabilir (opsiyonel)
        modelBuilder.Entity<Department>()
            .HasOne(d => d.Manager)
            .WithMany()
            .HasForeignKey(d => d.ManagerId)
            .OnDelete(DeleteBehavior.SetNull); // Müdür silinince ManagerId null olsun

        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// Veritabanına başlangıç verilerini ekler (seed data).
    /// Uygulama ilk açıldığında çalışır.
    /// </summary>
    public static async Task SeedAsync(AppDbContext context)
    {
        // Zaten veri varsa seed yapma
        if (await context.Departments.AnyAsync())
            return;

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Employee>();

        // ============================================================================
        //  DEPARTMANLAR
        // ============================================================================
        var itDept = new Department
        {
            Name = "Bilgi İşlem",
            Description = "Yazılım, altyapı ve teknik destek",
            CreatedDate = DateTime.UtcNow
        };
        var hrDept = new Department
        {
            Name = "İnsan Kaynakları",
            Description = "Personel alımı, özlük işleri",
            CreatedDate = DateTime.UtcNow
        };
        var financeDept = new Department
        {
            Name = "Finans",
            Description = "Muhasebe, bütçe ve raporlama",
            CreatedDate = DateTime.UtcNow
        };
        var salesDept = new Department
        {
            Name = "Satış ve Pazarlama",
            Description = "Satış, müşteri ilişkileri, reklam",
            CreatedDate = DateTime.UtcNow
        };

        context.Departments.AddRange(itDept, hrDept, financeDept, salesDept);
        await context.SaveChangesAsync();

        // ============================================================================
        //  PERSONELLER
        // ============================================================================
        var admin = new Employee
        {
            FirstName = "Sistem",
            LastName = "Yöneticisi",
            Email = "admin@firma.com",
            Username = "admin",
            PhoneNumber = "0555-000-0000",
            HireDate = new DateTime(2020, 1, 1),
            Salary = 50000,
            Role = UserRole.Admin,
            IsActive = true,
            DepartmentId = itDept.Id,
            CreatedDate = DateTime.UtcNow
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var ahmet = new Employee
        {
            FirstName = "Ahmet",
            LastName = "Yılmaz",
            Email = "ahmet.yilmaz@firma.com",
            Username = "ahmet",
            PhoneNumber = "0555-111-1111",
            HireDate = new DateTime(2021, 6, 15),
            Salary = 35000,
            Role = UserRole.User,
            IsActive = true,
            DepartmentId = itDept.Id,
            CreatedDate = DateTime.UtcNow
        };
        ahmet.PasswordHash = hasher.HashPassword(ahmet, "User123!");

        var ayse = new Employee
        {
            FirstName = "Ayşe",
            LastName = "Kaya",
            Email = "ayse.kaya@firma.com",
            Username = "ayse",
            PhoneNumber = "0555-222-2222",
            HireDate = new DateTime(2022, 3, 10),
            Salary = 32000,
            Role = UserRole.User,
            IsActive = true,
            DepartmentId = hrDept.Id,
            CreatedDate = DateTime.UtcNow
        };
        ayse.PasswordHash = hasher.HashPassword(ayse, "User123!");

        var mehmet = new Employee
        {
            FirstName = "Mehmet",
            LastName = "Demir",
            Email = "mehmet.demir@firma.com",
            Username = "mehmet",
            PhoneNumber = "0555-333-3333",
            HireDate = new DateTime(2023, 1, 5),
            Salary = 40000,
            Role = UserRole.User,
            IsActive = true,
            DepartmentId = financeDept.Id,
            CreatedDate = DateTime.UtcNow
        };
        mehmet.PasswordHash = hasher.HashPassword(mehmet, "User123!");

        var fatma = new Employee
        {
            FirstName = "Fatma",
            LastName = "Şahin",
            Email = "fatma.sahin@firma.com",
            Username = "fatma",
            PhoneNumber = "0555-444-4444",
            HireDate = new DateTime(2023, 9, 1),
            Salary = 38000,
            Role = UserRole.User,
            IsActive = false,
            DepartmentId = salesDept.Id,
            CreatedDate = DateTime.UtcNow
        };
        fatma.PasswordHash = hasher.HashPassword(fatma, "User123!");

        context.Employees.AddRange(admin, ahmet, ayse, mehmet, fatma);
        await context.SaveChangesAsync();

        // Departman müdürlerini ata
        itDept.ManagerId = admin.Id;
        hrDept.ManagerId = ayse.Id;
        financeDept.ManagerId = mehmet.Id;
        salesDept.ManagerId = fatma.Id;

        await context.SaveChangesAsync();
    }
}