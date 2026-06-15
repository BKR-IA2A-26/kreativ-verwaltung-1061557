using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class HomeController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public HomeController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Standort()
        {
            var daten = _context.Standorts
                .Include(s => s.Unternehmen)
                .ToList();

            return View(daten);
        }

        public IActionResult Mitarbeiter()
        {
            var daten = _context.Mitarbeiters
                .Include(m => m.Abteilung)
                .ToList();

            return View(daten);
        }

        public IActionResult Unternehmen()
        {
            var daten = _context.Unternehmen
                .Include(u => u.Standort)
                .ToList();

            return View(daten);
        }

        public IActionResult Abteilung()
        {
            var daten = _context.Abteilungs
                .Include(a => a.Unternehmen)
                .ToList();

            return View(daten);
        }

        public IActionResult Termine()
        {
            var daten = _context.Termines
                .Include(t => t.Mitarbeiter)
                .ToList();

            return View(daten);
        }

        public IActionResult Besprechung()
        {
            var daten = _context.Besprechungs
                .Include(b => b.Mitarbeiter)
                .Include(b => b.Abteilung)
                .ToList();

            return View(daten);
        }

        public IActionResult Urlaub()
        {
            var daten = _context.Urlaubs
                .Include(u => u.Mitarbeiter)
                .ToList();

            return View(daten);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.MitarbeiterId = new SelectList(
                _context.Mitarbeiters.ToList(),
                "MitarbeiterId",
                "Vorname"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MitarbeiterId,Tage,ZeitraumVon,ZeitraumBis")] Urlaub urlaub)
        {
            ModelState.Remove("Mitarbeiter");

            if (ModelState.IsValid)
            {
                _context.Urlaubs.Add(urlaub);
                _context.SaveChanges();
                return RedirectToAction("Urlaub");
            }

            ViewBag.MitarbeiterId = new SelectList(
                _context.Mitarbeiters.ToList(),
                "MitarbeiterId",
                "Vorname",
                urlaub.MitarbeiterId
            );

            return View(urlaub);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var urlaub = _context.Urlaubs.Find(id);

            if (urlaub == null)
            {
                return NotFound();
            }

            ViewBag.MitarbeiterId = new SelectList(
                _context.Mitarbeiters.ToList(),
                "MitarbeiterId",
                "Vorname",
                urlaub.MitarbeiterId
            );

            return View(urlaub);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("UrlaubId,MitarbeiterId,Tage,ZeitraumVon,ZeitraumBis")] Urlaub urlaub)
        {
            ModelState.Remove("Mitarbeiter");

            if (id != urlaub.UrlaubId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Urlaubs.Update(urlaub);
                _context.SaveChanges();
                return RedirectToAction("Urlaub");
            }

            ViewBag.MitarbeiterId = new SelectList(
                _context.Mitarbeiters.ToList(),
                "MitarbeiterId",
                "Vorname",
                urlaub.MitarbeiterId
            );

            return View(urlaub);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var urlaub = _context.Urlaubs.Find(id);

            if (urlaub == null)
            {
                return NotFound();
            }

            _context.Urlaubs.Remove(urlaub);
            _context.SaveChanges();

            return RedirectToAction("Urlaub");
        }
    }
}