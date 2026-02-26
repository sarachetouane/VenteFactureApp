using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionVenteFact.Models
{
    public class Facture
    {
        [Key]
        public int IdF { get; set; }

        [Required(ErrorMessage = "La date est obligatoire")]
        public DateTime DateFacture { get; set; }

        [Required(ErrorMessage = "Le montant total est obligatoire")]
        [Range(0, double.MaxValue, ErrorMessage = "Le montant total doit être positif")]
        public decimal MontantTotal { get; set; }

        [Required(ErrorMessage = "La commande est obligatoire")]
        public int IdCMD { get; set; }

        public Commande Commande { get; set; } = null!;

        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}
