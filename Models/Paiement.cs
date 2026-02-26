using System;
using System.ComponentModel.DataAnnotations;

namespace gestionVenteFact.Models
{
    public class Paiement
    {
        [Key]
        public int IdP { get; set; }
        public DateTime DateP { get; set; }
        public decimal Montant { get; set; }
        public string? ModePaiement { get; set; }
        public int IdF { get; set; }
        public Facture? Facture { get; set; }
    }
}
