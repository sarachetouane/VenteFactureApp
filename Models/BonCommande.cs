using System;
using System.ComponentModel.DataAnnotations;

namespace gestionVenteFact.Models
{
    public class BonCommande
    {
        [Key]
        public int IdBon { get; set; }
        public string? NumBC { get; set; }
        public DateTime Date { get; set; }

        public int IdCMD { get; set; }
        public Commande? Commande { get; set; }
    }
}
