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
    }
}