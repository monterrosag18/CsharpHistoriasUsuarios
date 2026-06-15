using System.ComponentModel.DataAnnotations;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Admin.Pages.Account;

public class LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, false, false);
        if (!result.Succeeded)
        {
            Message = "Credenciales invalidas. Verifica el correo y la contrasena.";
            return Page();
        }

        var user = await userManager.FindByEmailAsync(Input.Email);
        if (user is null || !await userManager.IsInRoleAsync(user, RoleNames.Administrator))
        {
            await signInManager.SignOutAsync();
            Message = "Tu cuenta pertenece al rol Cliente. El panel Razor solo permite administradores.";
            return Page();
        }

        return RedirectToPage("/Index");
    }

    public class LoginInput
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
