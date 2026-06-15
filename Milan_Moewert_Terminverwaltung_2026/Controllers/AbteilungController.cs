using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class AbteilungController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public AbteilungController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var daten = _context.Abteilungs
                .Include(a => a.Unternehmen)
                .ToList();

            return View(daten);
        }
    }
}