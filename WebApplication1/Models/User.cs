using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

/// <summary>
/// Personel entity'si - sisteme giriş yapan kullanıcı + çalışan bilgisi.
/// </summary>
public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// İşe başlama tarihi
    /// </summary>
    [Column(TypeName = "date")]
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Maaş (decimal - parasal değerlerde her zaman decimal kullanılır)
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Salary { get; set; }

    /// <summary>
    /// Kullanıcı rolü: Admin veya User
    /// </summary>
    public UserRole Role { get; set; } = UserRole.User;

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Departman ID (Foreign Key) - Employee -> Department (Many-to-One)
    /// </summary>
    public int DepartmentId { get; set; }

    /// <summary>
    /// Navigation property - bu personelin bağlı olduğu departman
    /// </summary>
    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Tam ad: "Ahmet Yılmaz"
    /// </summary>
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}

/// <summary>
/// Departman entity'si - personellerin bağlı olduğu birim.
/// </summary>
public class Department
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Departman müdürü (Employee ID)
    /// </summary>
    public int? ManagerId { get; set; }

    [ForeignKey(nameof(ManagerId))]
    public Employee? Manager { get; set; }

    /// <summary>
    /// Bu departmandaki personeller (One-to-Many)
    /// </summary>
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Kullanıcı rolleri - Role-Based Access Control (RBAC).
/// </summary>
public enum UserRole
{
    /// <summary>Normal personel (0)</summary>
    User = 0,

    /// <summary>Yönetici - tüm işlemleri yapabilir (1)</summary>
    Admin = 1
}