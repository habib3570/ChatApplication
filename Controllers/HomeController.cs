using ChatApplication.Data;
using ChatApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ChatApplication.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _db.Messages
                .Include(m => m.Sender)
                .OrderByDescending(m => m.When)
                .Take(50)
                .OrderBy(m => m.When)
                .ToListAsync();

            return View(messages);
        }
    }

}
