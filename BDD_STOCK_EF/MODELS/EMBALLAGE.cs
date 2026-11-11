using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BDD_STOCK_EF.MODELS
{

    [Table("EMBALLAGES")]
    public class EMBALLAGE
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("Nom")]
        public string Nom { get; set; }

        [InverseProperty(nameof(PRODUIT.Son_Emballage))]
        public ICollection<PRODUIT> Utilise_Par { get; set; }

    }
}
