using BDD_STOCK_EF.MODELS;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BDD_STOCK_EF.MODELS;


[Table("STOCKAGES")]
[PrimaryKey(nameof(ProduitId), nameof(EntrepotId))]
public class STOCKAGE
{
[Column("ProduitId")]
public int ProduitId { get; set; }
[Column("EntrepotId")]
public int EntrepotId { get; set; }
[Column("Quantite")]
public int Quantite { get; set; }
//..................
[ForeignKey(nameof(ProduitId))]
public PRODUIT Produit { get; set; } // navigation vers Produit Stockage (*) --> (1) Produit
[ForeignKey(nameof(EntrepotId))]
public ENTREPOT Entrepot { get; set; } // navigation vers Entrepot Stockage (*) --> (1) Entrepot
}
