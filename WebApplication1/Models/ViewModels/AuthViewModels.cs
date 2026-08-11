using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.ViewModels;

/// <summary>
/// Giriş ekranı ViewModel'i.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

/// <summary>
/// Personel oluşturma/düzenleme ViewModel'i.
/// </summary>
public class EmployeeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Soyad")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Kullanıcı Adı")]
    public string Username { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "İşe Başlama Tarihi")]
    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "Maaş")]
    [Range(0, 1000000, ErrorMessage = "Maaş 0-1.000.000 arası olmalıdır.")]
    public decimal Salary { get; set; }

    [Display(Name = "Departman")]
    public int DepartmentId { get; set; }

    [Display(Name = "Rol")]
    public UserRole Role { get; set; } = UserRole.User;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Şifre - sadece oluştururken gerekli, güncellerken boş bırakılabilir.
    /// </summary>
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Password { get; set; }

    /// <summary>
    /// Dropdown için departman listesi
    /// </summary>
    public IEnumerable<Department>? Departments { get; set; }
}

/// <summary>
/// Departman oluşturma/düzenleme ViewModel'i.
/// </summary>
public class DepartmentViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Departman adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Departman Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Display(Name = "Müdür")]
    public int? ManagerId { get; set; }

    /// <summary>
    /// Dropdown için müdür listesi (Admin rolündeki personeller)
    /// </summary>
    public IEnumerable<Employee>? Managers { get; set; }
}

/// <summary>
/// Dashboard istatistikleri ViewModel'i.
/// </summary>
public class DashboardViewModel
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public decimal TotalSalaryCost { get; set; }
    public IEnumerable<DepartmentStatsDto> DepartmentStats { get; set; } = new List<DepartmentStatsDto>();
    public IEnumerable<RecentEmployeeDto> RecentEmployees { get; set; } = new List<RecentEmployeeDto>();
}

public class DepartmentStatsDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal TotalSalary { get; set; }
}

public class RecentEmployeeDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; }
}
