using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class BesprechungController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public BesprechungController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Besprechungs
                .Include(b => b.Abteilung)
                .Include(b => b.Mitarbeiter)
                .ToList();

            return View(daten);
        }
    }
}