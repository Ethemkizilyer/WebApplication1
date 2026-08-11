using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers;

/// <summary>
/// Ana sayfa controller'ı - Dashboard istatistikleri.
/// </summary>
[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Dashboard - genel istatistikler ve özet bilgiler.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        // Kullanıcı bilgisini ViewBag'e aktar (Layout'ta gösterilecek)
        var fullName = User.FindFirst("FullName")?.Value ?? "Kullanıcı";
        ViewBag.CurrentUser = fullName;
        ViewBag.CurrentUserRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var viewModel = new DashboardViewModel
        {
            TotalEmployees = await _context.Employees.CountAsync(),
            ActiveEmployees = await _context.Employees.CountAsync(e => e.IsActive),
            TotalDepartments = await _context.Departments.CountAsync(),
            TotalSalaryCost = await _context.Employees
                .Where(e => e.IsActive)
                .SumAsync(e => e.Salary),

            // Departman bazlı istatistikler
            DepartmentStats = await _context.Departments
                .Select(d => new DepartmentStatsDto
                {
                    DepartmentName = d.Name,
                    EmployeeCount = d.Employees.Count,
                    TotalSalary = d.Employees.Where(e => e.IsActive).Sum(e => e.Salary)
                })
                .ToListAsync(),

            // Son eklenen 5 personel
            RecentEmployees = await _context.Employees
                .Include(e => e.Department)
                .OrderByDescending(e => e.CreatedDate)
                .Take(5)
                .Select(e => new RecentEmployeeDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    DepartmentName = e.Department != null ? e.Department.Name : "-",
                    HireDate = e.HireDate,
                    IsActive = e.IsActive
                })
                .ToListAsync()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
