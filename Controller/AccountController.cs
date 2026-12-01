using Iknow_Project.Services;
using Iknow_Project.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System;

public class AccountController : Controller
{
    private readonly IAuthService _auth;
    public AccountController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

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
        Console.WriteLine("Logged in");
        // Authentication successful, redirect to the appropriate page based on user role
        switch (user.UserRoleType)
        {
            case "Admin":
                return RedirectToAction("Index", "Admin");
            case "Teacher":
                return RedirectToAction("Index", "Teacher");
            case "Student":
                return RedirectToAction("Index", "Student");
            default:
                ModelState.AddModelError("", "Unknown user role.");
                return View(model);
        }
    }
}
