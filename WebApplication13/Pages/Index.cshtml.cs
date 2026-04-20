using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication13.Data;
using WebApplication13.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace WebApplication13.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public List<Message> Messages { get; set; } = new();

        [BindProperty]
        public string Text { get; set; } = string.Empty;

        public void OnGet()
        {
            Messages = _db.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.DateTime)
                .ToList();
        }

        public IActionResult OnPost()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
                return RedirectToPage("/Login");

            var user = _db.Users.FirstOrDefault(u => u.Login == User.Identity.Name);

            if (user == null)
                return RedirectToPage("/Login");

            var msg = new Message
            {
                UserId = user.Id,
                Text = Text,
                DateTime = DateTime.Now
            };

            _db.Messages.Add(msg);
            _db.SaveChanges();

            return RedirectToPage();
        }
    }
}