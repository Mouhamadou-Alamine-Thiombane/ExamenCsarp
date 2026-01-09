using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Classe
    {
        [Key]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        public string Libelle { get; set; } = string.Empty;
    }
}