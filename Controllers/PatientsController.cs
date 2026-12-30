using GestionClinique.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinique.Controllers
{
    public class PatientsController : Controller
    {
        public static List<Patient> Patients = new List<Patient>();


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
            patient.Id = Patients.Count == 0 ? 1 : Patients.Max(p => p.Id) + 1;
            Patients.Add(patient);
            return RedirectToAction("Index");
        }
    }
}