using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class UnternehmenController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public UnternehmenController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Unternehmen
                .Include(u => u.Standort)
                .ToList();

            return View(daten);
        }
    }
}