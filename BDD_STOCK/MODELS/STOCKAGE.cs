using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BDD_STOCK.MODELS
{

    [Table("STOCKAGES")]
    [PrimaryKey(nameof(ProduitId), nameof(EntrepotId))]
    public  class STOCKAGE
    {   
        public int EntrepotId { get; set; }
        public int ProduitId { get; set; }


        [Column("Quantite")]
        public int Quantite { get; set; }

    }
}
