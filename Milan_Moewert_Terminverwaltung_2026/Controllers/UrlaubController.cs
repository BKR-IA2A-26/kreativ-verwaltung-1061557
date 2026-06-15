using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milan_Moewert_Terminverwaltung_2026.Models;

namespace Milan_Moewert_Terminverwaltung_2026.Controllers
{
    public class UrlaubController : Controller
    {
        private readonly TerminverwaltungContext _context;

        public UrlaubController(TerminverwaltungContext context)
        {
            _context = context;
        }

        public IActionResult Index()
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
            if (!ModelState.IsValid)
            {
                ViewBag.MitarbeiterId = new SelectList(
                    _context.Mitarbeiters.ToList(),
                    "MitarbeiterId",
                    "Vorname",
                    urlaub.MitarbeiterId
                );

                return View(urlaub);
            }

            _context.Urlaubs.Add(urlaub);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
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
            if (id != urlaub.UrlaubId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.MitarbeiterId = new SelectList(
                    _context.Mitarbeiters.ToList(),
                    "MitarbeiterId",
                    "Vorname",
                    urlaub.MitarbeiterId
                );

                return View(urlaub);
            }

            _context.Urlaubs.Update(urlaub);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}