using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers;

/// <summary>
/// Hesap controller'ı - giriş, çıkış, erişim engellendi.
/// </summary>
public class AccountController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Employee> _passwordHasher;

    public AccountController(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Employee>();
    }

    /// <summary>
    /// Giriş sayfasını gösterir (GET).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    /// <summary>
    /// Giriş işlemini yapar (POST).
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Kullanıcıyı bul (kullanıcı adı ile)
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Username == model.Username);

        if (employee == null)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        if (!employee.IsActive)
        {
            ModelState.AddModelError("", "Hesabınız devre dışı bırakılmış. Yöneticinizle iletişime geçin.");
            return View(model);
        }

        // Şifre doğrula
        var result = _passwordHasher.VerifyHashedPassword(employee, employee.PasswordHash, model.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        // ============================================================================
        //  CLAIMS OLUŞTUR VE GİRİŞ YAP
        // ============================================================================
        // Claims, kullanıcı hakkında taşınan bilgilerdir (kimlik bilgileri).
        // Cookie içine yazılır ve her istekte sunucuya gönderilir.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, employee.Id.ToString()),
            new(ClaimTypes.Name, employee.Username),
            new(ClaimTypes.GivenName, employee.FirstName),
            new(ClaimTypes.Surname, employee.LastName),
            new(ClaimTypes.Email, employee.Email),
            new(ClaimTypes.Role, employee.Role.ToString()),
            new("FullName", employee.FullName),
            new("DepartmentId", employee.DepartmentId.ToString())
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        // ViewBag ile giriş yapan kullanıcı bilgisini set et
        ViewBag.CurrentUser = employee.FullName;
        ViewBag.CurrentUserRole = employee.Role.ToString();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Çıkış yapar.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    /// <summary>
    /// Erişim engellendi sayfası.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
