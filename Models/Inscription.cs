using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Inscription
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        public DateTime Date { get; set; }
        
        [Column(TypeName = "decimal(10,2)")]
        public decimal Montant { get; set; }
        
        public string EtudiantMatricule { get; set; } = string.Empty;
        public string ClasseCode { get; set; } = string.Empty;
        public string AnneeScolaireCode { get; set; } = string.Empty;
        
        public Etudiant? Etudiant { get; set; }
        public Classe? Classe { get; set; }
        public AnneeScolaire? AnneeScolaire { get; set; }
    }
}