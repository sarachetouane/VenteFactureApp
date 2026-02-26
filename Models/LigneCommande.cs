using System;
using System.ComponentModel.DataAnnotations;

namespace gestionVenteFact.Models
{
    public class LigneCommande
    {
        [Key]
        public int IdLC { get; set; }

        public int Quantite { get; set; }

        public decimal PrixUnitaireHT { get; set; }

        public decimal? Tva { get; set; }

        public decimal? Remise { get; set; }

        public int IdCMD { get; set; }

        public Commande? Commande { get; set; }

        public int IdPR { get; set; }

        public Produit? Produit { get; set; }
    }
}
