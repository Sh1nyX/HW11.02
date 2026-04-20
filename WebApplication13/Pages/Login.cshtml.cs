using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication13.Data;
using WebApplication13.Services;
using System.Linq;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace WebApplication13.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _db;

        public LoginModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public string Login { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            var hash = PasswordHasher.Hash(Password);
            var user = _db.Users.FirstOrDefault(u => u.Login == Login && u.PasswordHash == hash);

            if (user == null)
                return Page();

            var claims = new[] { new Claim(ClaimTypes.Name, user.Login) };
            var identity = new ClaimsIdentity(claims, "Cookies");

            HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

            return RedirectToPage("/Index");
        }
    }
}