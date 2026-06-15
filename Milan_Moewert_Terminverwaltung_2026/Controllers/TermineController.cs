using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class TermineController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public TermineController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Termines
                .Include(t => t.Mitarbeiter)
                .ToList();

            return View(daten);
        }
    }
}