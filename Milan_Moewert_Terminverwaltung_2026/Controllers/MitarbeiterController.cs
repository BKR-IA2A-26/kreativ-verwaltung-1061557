using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class MitarbeiterController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public MitarbeiterController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Mitarbeiters
                .Include(m => m.Abteilung)
                .ToList();

            return View(daten);
        }
    }
}