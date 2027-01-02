
using System;
using System.ComponentModel.DataAnnotations;
namespace GestionClinique.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string prenom { get; set; } = string.Empty;

        public DateTime DateNaissance { get; set; }

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est obligatoire")]
        public string Adresse { get; set; } = string.Empty;
    }
}