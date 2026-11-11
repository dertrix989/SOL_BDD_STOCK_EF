using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BDD_STOCK_EF.MODELS
{

    [Table("PRODUITS")]
    
    public class PRODUIT
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("Reference")]
        public string Reference { get; set; }

        [Required]
        [Column("Nom")]
        public string Nom { get; set; }

        [Column("EmballageId")]
        public int EmballageId { get; set; }

        [ForeignKey(nameof(EmballageId))]
        public EMBALLAGE Son_Emballage { get; set; }

        [InverseProperty(nameof(STOCKAGE.Produit))]
        public ICollection<STOCKAGE> Stockages { get; set; }
    }
}
