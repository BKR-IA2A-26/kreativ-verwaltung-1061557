using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class StandortController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public StandortController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Standorts
                .Include(s => s.Unternehmen)
                .ToList();

            return View(daten);
        }
    }
}