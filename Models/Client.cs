using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestionVenteFact.Models
{
    public class Client
    {
        [Key]
        public int IdCL { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        [Column("Nom")]
        public string Nom { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Format de téléphone invalide")]
        [StringLength(20)]
        [Column("Telephone")]
        public string? Telephone { get; set; }

        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        [StringLength(100)]
        [Column("Email")]
        public string? Email { get; set; }

        [StringLength(200)]
        [Column("Adresse")]
        public string? Adresse { get; set; }

        // Navigation property
        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}
