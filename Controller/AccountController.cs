using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

public class AccountController : Controller
{
    private readonly IAuthService _auth;
    public AccountController(IAuthService auth)
    {
        _auth = auth;
    }

    public IActionResult AccessDenied() => View();

    [HttpGet]
    public IActionResult Login() { return View(); }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {

        if (!ModelState.IsValid) return View(model);

        var user = await _auth.ValidateAsync(model.Email, model.Password);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Role, user.UserRoleType)
    };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        switch (user.UserRoleType)
        {
            case "Admin":
                return RedirectToAction("Index", "Admin");
            case "Teacher":
                return RedirectToAction("Index", "Teacher");
            case "Student":
                return RedirectToAction("SInfo", "Student");
            default:
                return RedirectToAction("Login", "Account");
        }
    }

    [HttpGet]
    public IActionResult Register() { return View(); }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) { return View(model); }
        var result = await _auth.RegisterAsync(model.Email, model.Password, model.FullName,role:"Student");
        if (result == null)
        {
            ModelState.AddModelError(nameof(model.Email), "Registration failed. Please try again.");
            return View(model);
        }
        return RedirectToAction("Login", "Account");
    }
    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var token = await _auth.CreatePasswordResetTokenAsync(email);

        if (token != null)
        {
            var link = Url.Action("ResetPassword", "Account", new { email, token }, Request.Scheme);
            Console.WriteLine("PASSWORD RESET LINK: " + link);
        }
        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return NotFound();
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var ok = await _auth.ResetPasswordAsync(model.Email, model.Token, model.Password);
        if (!ok)
        {
            ModelState.AddModelError("", "This reset link is invalid or has expired.");
            return View(model);
        }
        return RedirectToAction(nameof(ResetPasswordConfirmation));
    }

    public IActionResult ResetPasswordConfirmation() => View();
}
