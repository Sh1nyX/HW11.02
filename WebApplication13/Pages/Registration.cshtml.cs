using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication13.Data;
using WebApplication13.Models;
using WebApplication13.Services;
using System;

namespace WebApplication13.Pages
{
    public class RegistrationModel : PageModel
    {
        private readonly AppDbContext _db;

        public RegistrationModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public string Login { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Login) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                return Page();
            }

            if (Password != ConfirmPassword)
                return Page();

            var user = new User
            {
                Login = Login,
                PasswordHash = PasswordHasher.Hash(Password),
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return RedirectToPage("/Login");
        }
    }
}