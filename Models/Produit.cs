using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionVenteFact.Models
{
    public class Produit
    {
        [Key]
        public int IdPR { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "Le stock est obligatoire")]
        [Range(0, int.MaxValue, ErrorMessage = "Le stock doit être positif")]
        public int QuantiteStock { get; set; }

        public ICollection<LigneCommande> LigneCommandes { get; set; } = new List<LigneCommande>();
    }
}
