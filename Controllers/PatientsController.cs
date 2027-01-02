using GestionClinique.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinique.Controllers
{
    public class PatientsController : Controller
    {
        public static List<Patient> Patients = new List<Patient>();
        private static int _nextId = 1;


        public IActionResult Index()
        {
            return View(Patients);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            if (!ModelState.IsValid) return View(patient);
            patient.Id = _nextId++;
            Patients.Add(patient);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var patient = Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            var index = Patients.FindIndex(p => p.Id == patient.Id);
            if (index == -1) return NotFound();
            if (!ModelState.IsValid) return View(patient);
            Patients[index] = patient;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Patients.RemoveAll(p => p.Id == id);
            return RedirectToAction("Index");
        }
    }
}