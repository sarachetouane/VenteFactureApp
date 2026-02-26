using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionVenteFact.Models
{
    public class Commande
    {
        [Key]
        public int IdCMD { get; set; }

        public DateTime DateCMD { get; set; }

        public string Status { get; set; }

        //  Foreign Key - utilise le nom exact de la colonne dans la base de données
        public int ClientIdCL { get; set; }

        //  Navigation Property
        public Client Client { get; set; }

        //  Relations
        public ICollection<LigneCommande> Lignes { get; set; }

        public Facture Facture { get; set; }

        public BonCommande BonCommande { get; set; }
    }
}
