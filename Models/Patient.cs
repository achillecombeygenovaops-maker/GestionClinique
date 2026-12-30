
using System;
namespace GestionClinique.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string prenom { get; set; } = string.Empty;

        public DateTime DateNaissance { get; set; }

        public string Telephone { get; set; } = string.Empty;

        public string Adresse { get; set; } = string.Empty;
    }
}