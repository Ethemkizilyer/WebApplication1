using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers;

/// <summary>
/// Personel controller'ı - CRUD işlemleri (Create, Read, Update, Delete).
/// </summary>
[Authorize]
public class EmployeesController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Employee> _passwordHasher;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Employee>();
    }

    /// <summary>
    /// Tüm personelleri listeler - tablo halinde gösterir.
    /// GET: /Employees
    /// </summary>
    public async Task<IActionResult> Index(string? searchTerm, int? departmentId, bool? isActive)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var query = _context.Employees
            .Include(e => e.Department)
            .AsQueryable();

        // Filtreleme: Arama (ad, soyad, e-posta)
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(term) ||
                e.LastName.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term) ||
                e.Username.ToLower().Contains(term));
            ViewBag.SearchTerm = searchTerm;
        }

        // Filtreleme: Departman
        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
            ViewBag.SelectedDepartment = departmentId.Value;
        }

        // Filtreleme: Aktif/Pasif
        if (isActive.HasValue)
        {
            query = query.Where(e => e.IsActive == isActive.Value);
            ViewBag.SelectedIsActive = isActive.Value;
        }

        // Departman listesini dropdown için hazırla
        ViewBag.Departments = await _context.Departments.ToListAsync();

        var employees = await query
            .OrderByDescending(e => e.CreatedDate)
            .ToListAsync();

        return View(employees);
    }

    /// <summary>
    /// Tek personel detayı.
    /// GET: /Employees/Details/5
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        return View(employee);
    }

    /// <summary>
    /// Yeni personel oluşturma formu.
    /// GET: /Employees/Create
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var viewModel = new EmployeeViewModel
        {
            Departments = await _context.Departments.ToListAsync()
        };
        return View(viewModel);
    }

    /// <summary>
    /// Yeni personel kaydeder.
    /// POST: /Employees/Create
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(EmployeeViewModel model)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        // Model doğrulama
        if (!ModelState.IsValid)
        {
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // Duplicate e-posta kontrolü
        var emailExists = await _context.Employees
            .AnyAsync(e => e.Email.ToLower() == model.Email.ToLower());
        if (emailExists)
        {
            ModelState.AddModelError("Email", "Bu e-posta zaten kayıtlı.");
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // Duplicate kullanıcı adı kontrolü
        var usernameExists = await _context.Employees
            .AnyAsync(e => e.Username.ToLower() == model.Username.ToLower());
        if (usernameExists)
        {
            ModelState.AddModelError("Username", "Bu kullanıcı adı zaten alınmış.");
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // Şifre kontrolü (yeni personelde şifre zorunlu)
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError("Password", "Şifre zorunludur.");
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        var employee = new Employee
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Username = model.Username,
            PhoneNumber = model.PhoneNumber,
            HireDate = model.HireDate,
            Salary = model.Salary,
            Role = model.Role,
            IsActive = model.IsActive,
            DepartmentId = model.DepartmentId,
            CreatedDate = DateTime.UtcNow
        };

        // Şifreyi hash'le
        employee.PasswordHash = _passwordHasher.HashPassword(employee, model.Password);

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Personel başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Personel düzenleme formu.
    /// GET: /Employees/Edit/5
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        var viewModel = new EmployeeViewModel
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Username = employee.Username,
            PhoneNumber = employee.PhoneNumber,
            HireDate = employee.HireDate,
            Salary = employee.Salary,
            Role = employee.Role,
            IsActive = employee.IsActive,
            DepartmentId = employee.DepartmentId,
            Departments = await _context.Departments.ToListAsync()
        };

        return View(viewModel);
    }

    /// <summary>
    /// Personel günceller.
    /// POST: /Employees/Edit/5
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, EmployeeViewModel model)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        // Duplicate e-posta kontrolü (kendi ID'si hariç)
        var emailExists = await _context.Employees
            .AnyAsync(e => e.Email.ToLower() == model.Email.ToLower() && e.Id != id);
        if (emailExists)
        {
            ModelState.AddModelError("Email", "Bu e-posta başka bir personel tarafından kullanılıyor.");
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // Duplicate kullanıcı adı kontrolü
        var usernameExists = await _context.Employees
            .AnyAsync(e => e.Username.ToLower() == model.Username.ToLower() && e.Id != id);
        if (usernameExists)
        {
            ModelState.AddModelError("Username", "Bu kullanıcı adı başka biri tarafından alınmış.");
            model.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        // Alanları güncelle
        employee.FirstName = model.FirstName;
        employee.LastName = model.LastName;
        employee.Email = model.Email;
        employee.Username = model.Username;
        employee.PhoneNumber = model.PhoneNumber;
        employee.HireDate = model.HireDate;
        employee.Salary = model.Salary;
        employee.Role = model.Role;
        employee.IsActive = model.IsActive;
        employee.DepartmentId = model.DepartmentId;
        employee.UpdatedDate = DateTime.UtcNow;

        // Şifre boşsa değiştirme, doluysa güncelle
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            employee.PasswordHash = _passwordHasher.HashPassword(employee, model.Password);
        }

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Personel bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Personel silme onay sayfası.
    /// GET: /Employees/Delete/5
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var employee = await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        // Kendini silmeyi engelle
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (currentUserId == employee.Id.ToString())
        {
            TempData["ErrorMessage"] = "Kendinizi silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        return View(employee);
    }

    /// <summary>
    /// Personeli siler.
    /// POST: /Employees/Delete/5
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        // Kendini silmeyi engelle
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (currentUserId == employee.Id.ToString())
        {
            TempData["ErrorMessage"] = "Kendinizi silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Personel silindi.";
        return RedirectToAction(nameof(Index));
    }
}
