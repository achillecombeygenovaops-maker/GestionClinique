using System.ComponentModel.DataAnnotations;

namespace GestionClinique.Models
{
    public class Medecin
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire"), StringLength(50)]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire"), StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "La spécialité est obligatoire"), StringLength(80)]
        [Display(Name = "Spécialité")]
        public string Specialite { get; set; } = "";

        [Required(ErrorMessage = "Le téléphone est obligatoire"), Phone]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = "";
    }
}
