using WebApplication1.Enums;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class AnneeScolaire
    {
        [Key]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        public string Libelle { get; set; } = string.Empty;
        
        public StatutAnnee Statut { get; set; } = StatutAnnee.ENCOURS;
    }
}