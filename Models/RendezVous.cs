using System.ComponentModel.DataAnnotations;

namespace GestionClinique.Models
{
    public class RendezVous
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int MedecinId { get; set; }
        public DateTime DateHeure { get; set; }
        [Required(ErrorMessage = "Le motif est obligatoire")]
        public string Motif { get; set; } = string.Empty;
        public string Statut { get; set; } = "Planifié";
    }
}