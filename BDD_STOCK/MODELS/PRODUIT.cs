using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BDD_STOCK.MODELS
{
    [Tab]   

    
    public class PRODUIT
    {

        [Key]
        public int Id { get; set; }
        public string Reference { get; set; }
        public string Nom { get; set; }
        public  int EmballageId { get; set; }
    }
}
