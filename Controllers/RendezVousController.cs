using Microsoft.AspNetCore.Mvc;
using GestionClinique.Models;

namespace GestionClinique.Controllers
{
    public class RendezVousController : Controller
    {
        // Liste en mémoire (remplace la base de données pour rester simple)
        private static List<RendezVous> _rendezVous = new List<RendezVous>();
        private static int _prochainId = 1;

        // 1. AFFICHER la liste des rendez-vous
        public IActionResult Index()
        {
            return View(_rendezVous);
        }

        // 2. AJOUTER - Afficher le formulaire vide
        public IActionResult Create()
        {
            return View();
        }

        // 2. AJOUTER - Enregistrer le formulaire envoyé
        [HttpPost]
        public IActionResult Create(RendezVous rdv)
        {
            VerifierPatientEtMedecin(rdv);
            if (!ModelState.IsValid) return View(rdv);

            rdv.Id = _prochainId++;
            _rendezVous.Add(rdv);
            return RedirectToAction("Index");
        }

        // 3. MODIFIER - Afficher le formulaire pré-rempli
        public IActionResult Edit(int id)
        {
            var rdv = _rendezVous.FirstOrDefault(r => r.Id == id);
            if (rdv == null) return NotFound();
            return View(rdv);
        }

        // 3. MODIFIER - Enregistrer les modifications
        [HttpPost]
        public IActionResult Edit(RendezVous rdv)
        {
            var existant = _rendezVous.FirstOrDefault(r => r.Id == rdv.Id);
            if (existant == null) return NotFound();

            VerifierPatientEtMedecin(rdv);
            if (!ModelState.IsValid) return View(rdv);

            existant.PatientId = rdv.PatientId;
            existant.MedecinId = rdv.MedecinId;
            existant.DateHeure = rdv.DateHeure;
            existant.Motif = rdv.Motif;
            existant.Statut = rdv.Statut;

            return RedirectToAction("Index");
        }

        // 4. SUPPRIMER un rendez-vous (en POST, car cela modifie les données)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var rdv = _rendezVous.FirstOrDefault(r => r.Id == id);
            if (rdv != null)
            {
                _rendezVous.Remove(rdv);
            }
            return RedirectToAction("Index");
        }

        // Relie les modules : le patient et le médecin doivent exister dans leurs listes
        private void VerifierPatientEtMedecin(RendezVous rdv)
        {
            if (!PatientsController.Patients.Any(p => p.Id == rdv.PatientId))
                ModelState.AddModelError("PatientId", "Aucun patient avec cet ID");

            if (!MedecinsController.Liste.Any(m => m.Id == rdv.MedecinId))
                ModelState.AddModelError("MedecinId", "Aucun médecin avec cet ID");
        }
    }
}