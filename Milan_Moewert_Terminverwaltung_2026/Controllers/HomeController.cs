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

        // ── INDEX ────────────────────────────────────────────
        public IActionResult Index() => View();

        // ── LISTEN ───────────────────────────────────────────
        public IActionResult Standort()
        {
            var daten = _context.Standorts.Include(s => s.Unternehmen).ToList();
            return View(daten);
        }

        public IActionResult Mitarbeiter()
        {
            var daten = _context.Mitarbeiters.Include(m => m.Abteilung).ToList();
            return View(daten);
        }

        public IActionResult Unternehmen()
        {
            var daten = _context.Unternehmen.Include(u => u.Standort).ToList();
            return View(daten);
        }

        public IActionResult Abteilung()
        {
            var daten = _context.Abteilungs.Include(a => a.Unternehmen).ToList();
            return View(daten);
        }

        public IActionResult Termine()
        {
            var daten = _context.Termines.Include(t => t.Mitarbeiter).ToList();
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
            var daten = _context.Urlaubs.Include(u => u.Mitarbeiter).ToList();
            return View(daten);
        }

        // ══════════════════════════════════════════════════════
        // URLAUB
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MitarbeiterId,Tage,ZeitraumVon,ZeitraumBis")] Urlaub urlaub)
        {
            ModelState.Remove("Mitarbeiter");
            if (ModelState.IsValid)
            {
                _context.Urlaubs.Add(urlaub);
                _context.SaveChanges();
                return RedirectToAction("Urlaub");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", urlaub.MitarbeiterId);
            return View(urlaub);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var urlaub = _context.Urlaubs.Find(id);
            if (urlaub == null) return NotFound();
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", urlaub.MitarbeiterId);
            return View(urlaub);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("UrlaubId,MitarbeiterId,Tage,ZeitraumVon,ZeitraumBis")] Urlaub urlaub)
        {
            ModelState.Remove("Mitarbeiter");
            if (id != urlaub.UrlaubId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Urlaubs.Update(urlaub);
                _context.SaveChanges();
                return RedirectToAction("Urlaub");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", urlaub.MitarbeiterId);
            return View(urlaub);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var urlaub = _context.Urlaubs.Find(id);
            if (urlaub == null) return NotFound();
            _context.Urlaubs.Remove(urlaub);
            _context.SaveChanges();
            return RedirectToAction("Urlaub");
        }

        // ══════════════════════════════════════════════════════
        // MITARBEITER
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult MitarbeiterCreate()
        {
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult MitarbeiterCreate([Bind("Vorname,Nachname,Telefonnummer,Email,AbteilungId")] Mitarbeiter mitarbeiter)
        {
            ModelState.Remove("Abteilung");
            ModelState.Remove("Besprechungs");
            ModelState.Remove("Termines");
            ModelState.Remove("Urlaubs");
            if (ModelState.IsValid)
            {
                _context.Mitarbeiters.Add(mitarbeiter);
                _context.SaveChanges();
                return RedirectToAction("Mitarbeiter");
            }
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", mitarbeiter.AbteilungId);
            return View(mitarbeiter);
        }

        [HttpGet]
        public IActionResult MitarbeiterEdit(int id)
        {
            var mitarbeiter = _context.Mitarbeiters.Find(id);
            if (mitarbeiter == null) return NotFound();
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", mitarbeiter.AbteilungId);
            return View(mitarbeiter);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult MitarbeiterEdit(int id, [Bind("MitarbeiterId,Vorname,Nachname,Telefonnummer,Email,AbteilungId")] Mitarbeiter mitarbeiter)
        {
            ModelState.Remove("Abteilung");
            ModelState.Remove("Besprechungs");
            ModelState.Remove("Termines");
            ModelState.Remove("Urlaubs");
            if (id != mitarbeiter.MitarbeiterId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Mitarbeiters.Update(mitarbeiter);
                _context.SaveChanges();
                return RedirectToAction("Mitarbeiter");
            }
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", mitarbeiter.AbteilungId);
            return View(mitarbeiter);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult MitarbeiterDelete(int id)
        {
            var mitarbeiter = _context.Mitarbeiters.Find(id);
            if (mitarbeiter == null) return NotFound();
            _context.Mitarbeiters.Remove(mitarbeiter);
            _context.SaveChanges();
            return RedirectToAction("Mitarbeiter");
        }

        // ══════════════════════════════════════════════════════
        // TERMINE
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult TermineCreate()
        {
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult TermineCreate([Bind("MitarbeiterId,ZeitraumVon,ZeitraumBis,Beschreibung")] Termine termin)
        {
            ModelState.Remove("Mitarbeiter");
            if (ModelState.IsValid)
            {
                _context.Termines.Add(termin);
                _context.SaveChanges();
                return RedirectToAction("Termine");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", termin.MitarbeiterId);
            return View(termin);
        }

        [HttpGet]
        public IActionResult TermineEdit(int id)
        {
            var termin = _context.Termines.Find(id);
            if (termin == null) return NotFound();
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", termin.MitarbeiterId);
            return View(termin);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult TermineEdit(int id, [Bind("TerminId,MitarbeiterId,ZeitraumVon,ZeitraumBis,Beschreibung")] Termine termin)
        {
            ModelState.Remove("Mitarbeiter");
            if (id != termin.TerminId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Termines.Update(termin);
                _context.SaveChanges();
                return RedirectToAction("Termine");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", termin.MitarbeiterId);
            return View(termin);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult TermineDelete(int id)
        {
            var termin = _context.Termines.Find(id);
            if (termin == null) return NotFound();
            _context.Termines.Remove(termin);
            _context.SaveChanges();
            return RedirectToAction("Termine");
        }

        // ══════════════════════════════════════════════════════
        // BESPRECHUNG
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult BesprechungCreate()
        {
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname");
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult BesprechungCreate([Bind("AbteilungId,MitarbeiterId,ZeitraumVon,ZeitraumBis,Thema")] Besprechung besprechung)
        {
            ModelState.Remove("Mitarbeiter");
            ModelState.Remove("Abteilung");
            if (ModelState.IsValid)
            {
                _context.Besprechungs.Add(besprechung);
                _context.SaveChanges();
                return RedirectToAction("Besprechung");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", besprechung.MitarbeiterId);
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", besprechung.AbteilungId);
            return View(besprechung);
        }

        [HttpGet]
        public IActionResult BesprechungEdit(int id)
        {
            var besprechung = _context.Besprechungs.Find(id);
            if (besprechung == null) return NotFound();
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", besprechung.MitarbeiterId);
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", besprechung.AbteilungId);
            return View(besprechung);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult BesprechungEdit(int id, [Bind("BesprechungId,AbteilungId,MitarbeiterId,ZeitraumVon,ZeitraumBis,Thema")] Besprechung besprechung)
        {
            ModelState.Remove("Mitarbeiter");
            ModelState.Remove("Abteilung");
            if (id != besprechung.BesprechungId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Besprechungs.Update(besprechung);
                _context.SaveChanges();
                return RedirectToAction("Besprechung");
            }
            ViewBag.MitarbeiterId = new SelectList(_context.Mitarbeiters.ToList(), "MitarbeiterId", "Vorname", besprechung.MitarbeiterId);
            ViewBag.AbteilungId = new SelectList(_context.Abteilungs.ToList(), "AbteilungId", "NameAbteilung", besprechung.AbteilungId);
            return View(besprechung);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult BesprechungDelete(int id)
        {
            var besprechung = _context.Besprechungs.Find(id);
            if (besprechung == null) return NotFound();
            _context.Besprechungs.Remove(besprechung);
            _context.SaveChanges();
            return RedirectToAction("Besprechung");
        }

        // ══════════════════════════════════════════════════════
        // ABTEILUNG
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult AbteilungCreate()
        {
            ViewBag.UnternehmenId = new SelectList(_context.Unternehmen.ToList(), "UnternehmenId", "Name");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AbteilungCreate([Bind("NameAbteilung,UnternehmenId")] Abteilung abteilung)
        {
            ModelState.Remove("Unternehmen");
            ModelState.Remove("Besprechungs");
            ModelState.Remove("Mitarbeiters");
            if (ModelState.IsValid)
            {
                _context.Abteilungs.Add(abteilung);
                _context.SaveChanges();
                return RedirectToAction("Abteilung");
            }
            ViewBag.UnternehmenId = new SelectList(_context.Unternehmen.ToList(), "UnternehmenId", "Name", abteilung.UnternehmenId);
            return View(abteilung);
        }

        [HttpGet]
        public IActionResult AbteilungEdit(int id)
        {
            var abteilung = _context.Abteilungs.Find(id);
            if (abteilung == null) return NotFound();
            ViewBag.UnternehmenId = new SelectList(_context.Unternehmen.ToList(), "UnternehmenId", "Name", abteilung.UnternehmenId);
            return View(abteilung);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AbteilungEdit(int id, [Bind("AbteilungId,NameAbteilung,UnternehmenId")] Abteilung abteilung)
        {
            ModelState.Remove("Unternehmen");
            ModelState.Remove("Besprechungs");
            ModelState.Remove("Mitarbeiters");
            if (id != abteilung.AbteilungId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Abteilungs.Update(abteilung);
                _context.SaveChanges();
                return RedirectToAction("Abteilung");
            }
            ViewBag.UnternehmenId = new SelectList(_context.Unternehmen.ToList(), "UnternehmenId", "Name", abteilung.UnternehmenId);
            return View(abteilung);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AbteilungDelete(int id)
        {
            var abteilung = _context.Abteilungs.Find(id);
            if (abteilung == null) return NotFound();
            _context.Abteilungs.Remove(abteilung);
            _context.SaveChanges();
            return RedirectToAction("Abteilung");
        }

        // ══════════════════════════════════════════════════════
        // STANDORT
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult StandortCreate()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult StandortCreate([Bind("Plz,Ort")] Standort standort)
        {
            ModelState.Remove("Unternehmen");
            if (ModelState.IsValid)
            {
                _context.Standorts.Add(standort);
                _context.SaveChanges();
                return RedirectToAction("Standort");
            }
            return View(standort);
        }

        [HttpGet]
        public IActionResult StandortEdit(int id)
        {
            var standort = _context.Standorts.Find(id);
            if (standort == null) return NotFound();
            return View(standort);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult StandortEdit(int id, [Bind("StandortId,Plz,Ort")] Standort standort)
        {
            ModelState.Remove("Unternehmen");
            if (id != standort.StandortId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Standorts.Update(standort);
                _context.SaveChanges();
                return RedirectToAction("Standort");
            }
            return View(standort);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult StandortDelete(int id)
        {
            var standort = _context.Standorts.Find(id);
            if (standort == null) return NotFound();
            _context.Standorts.Remove(standort);
            _context.SaveChanges();
            return RedirectToAction("Standort");
        }

        // ══════════════════════════════════════════════════════
        // UNTERNEHMEN
        // ══════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult UnternehmenCreate()
        {
            ViewBag.StandortId = new SelectList(_context.Standorts.ToList(), "StandortId", "Ort");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UnternehmenCreate([Bind("Name,Strasse,Plz,StandortId")] Unternehman unternehmen)
        {
            ModelState.Remove("Standort");
            ModelState.Remove("Abteilungs");
            if (ModelState.IsValid)
            {
                _context.Unternehmen.Add(unternehmen);
                _context.SaveChanges();
                return RedirectToAction("Unternehmen");
            }
            ViewBag.StandortId = new SelectList(_context.Standorts.ToList(), "StandortId", "Ort", unternehmen.StandortId);
            return View(unternehmen);
        }

        [HttpGet]
        public IActionResult UnternehmenEdit(int id)
        {
            var unternehmen = _context.Unternehmen.Find(id);
            if (unternehmen == null) return NotFound();
            ViewBag.StandortId = new SelectList(_context.Standorts.ToList(), "StandortId", "Ort", unternehmen.StandortId);
            return View(unternehmen);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UnternehmenEdit(int id, [Bind("UnternehmenId,Name,Strasse,Plz,StandortId")] Unternehman unternehmen)
        {
            ModelState.Remove("Standort");
            ModelState.Remove("Abteilungs");
            if (id != unternehmen.UnternehmenId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Unternehmen.Update(unternehmen);
                _context.SaveChanges();
                return RedirectToAction("Unternehmen");
            }
            ViewBag.StandortId = new SelectList(_context.Standorts.ToList(), "StandortId", "Ort", unternehmen.StandortId);
            return View(unternehmen);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UnternehmenDelete(int id)
        {
            var unternehmen = _context.Unternehmen.Find(id);
            if (unternehmen == null) return NotFound();
            _context.Unternehmen.Remove(unternehmen);
            _context.SaveChanges();
            return RedirectToAction("Unternehmen");
        }
    }
}