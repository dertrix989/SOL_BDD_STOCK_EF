using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BDD_STOCK_EF.MODELS
{


    [Table("ENTREPOTS")]
    public class ENTREPOT
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [Column("Adresse")]
        public string Adresse { get; set; }

        [InverseProperty(nameof(STOCKAGE.Entrepot))]
        public ICollection<STOCKAGE> Stockages { get; set; }
    }
}
