using GestionClinique.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinique.Controllers
{
    public class MedecinsController : Controller
    {
        // Liste partagée : le module Rendez-vous la lit avec MedecinsController.Liste
        public static List<Medecin> Liste { get; } = new();
        private static int _prochainId = 1;

        public IActionResult Index() => View(Liste.OrderBy(m => m.Nom).ToList());

        public IActionResult Create() => View(new Medecin());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Medecin medecin)
        {
            if (!ModelState.IsValid) return View(medecin);
            medecin.Id = _prochainId++;
            Liste.Add(medecin);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var medecin = Liste.FirstOrDefault(m => m.Id == id);
            return medecin == null ? NotFound() : View(medecin);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Medecin medecin)
        {
            var index = Liste.FindIndex(m => m.Id == id);
            if (index < 0 || id != medecin.Id) return NotFound();
            if (!ModelState.IsValid) return View(medecin);
            Liste[index] = medecin;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            Liste.RemoveAll(m => m.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
