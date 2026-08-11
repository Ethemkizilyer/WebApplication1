using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers;

/// <summary>
/// Departman controller'ı - CRUD işlemleri.
/// </summary>
[Authorize]
public class DepartmentsController : Controller
{
    private readonly AppDbContext _context;

    public DepartmentsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tüm departmanları listeler - personel sayısı ile birlikte.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var departments = await _context.Departments
            .Include(d => d.Employees)
            .Include(d => d.Manager)
            .OrderBy(d => d.Name)
            .ToListAsync();

        return View(departments);
    }

    /// <summary>
    /// Departman detayı - içindeki personeller listelenir.
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var department = await _context.Departments
            .Include(d => d.Employees)
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
            return NotFound();

        return View(department);
    }

    /// <summary>
    /// Yeni departman oluşturma formu.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var viewModel = new DepartmentViewModel
        {
            Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync()
        };
        return View(viewModel);
    }

    /// <summary>
    /// Yeni departman kaydeder.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(DepartmentViewModel model)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (!ModelState.IsValid)
        {
            model.Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync();
            return View(model);
        }

        // Duplicate departman adı kontrolü
        var nameExists = await _context.Departments
            .AnyAsync(d => d.Name.ToLower() == model.Name.ToLower());
        if (nameExists)
        {
            ModelState.AddModelError("Name", "Bu departman adı zaten mevcut.");
            model.Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync();
            return View(model);
        }

        var department = new Department
        {
            Name = model.Name,
            Description = model.Description,
            ManagerId = model.ManagerId,
            CreatedDate = DateTime.UtcNow
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Departman başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Departman düzenleme formu.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        var viewModel = new DepartmentViewModel
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            ManagerId = department.ManagerId,
            Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync()
        };

        return View(viewModel);
    }

    /// <summary>
    /// Departman günceller.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, DepartmentViewModel model)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            model.Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync();
            return View(model);
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        // Duplicate ad kontrolü
        var nameExists = await _context.Departments
            .AnyAsync(d => d.Name.ToLower() == model.Name.ToLower() && d.Id != id);
        if (nameExists)
        {
            ModelState.AddModelError("Name", "Bu departman adı zaten mevcut.");
            model.Managers = await _context.Employees
                .Where(e => e.IsActive && e.Role == UserRole.Admin)
                .ToListAsync();
            return View(model);
        }

        department.Name = model.Name;
        department.Description = model.Description;
        department.ManagerId = model.ManagerId;

        _context.Departments.Update(department);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Departman güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Departman silme onay sayfası.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        ViewBag.CurrentUser = User.FindFirst("FullName")?.Value;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
            return NotFound();

        // Departmanda personel varsa silmeyi engelle
        if (department.Employees.Any())
        {
            TempData["ErrorMessage"] = $"Bu departmanda {department.Employees.Count} personel var. Önce personelleri başka departmana taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        return View(department);
    }

    /// <summary>
    /// Departmanı siler.
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null)
            return NotFound();

        if (department.Employees.Any())
        {
            TempData["ErrorMessage"] = "Departmanda personel varken silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Departman silindi.";
        return RedirectToAction(nameof(Index));
    }
}
