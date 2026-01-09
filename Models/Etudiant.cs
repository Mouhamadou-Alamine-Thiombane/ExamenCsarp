using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Etudiant
    {
        [Key]
        public string Matricule { get; set; } = string.Empty;
        
        [Required]
        public string Nom { get; set; } = string.Empty;
        
        [Required]
        public string Prenom { get; set; } = string.Empty;
    }
}