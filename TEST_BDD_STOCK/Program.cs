using BDD_STOCK_EF.MODELS;
using Microsoft.EntityFrameworkCore;

namespace TEST_BDD_STOCK;

internal class Program
{
    static async Task Main(string[] args)
    {
        BDD_STOCK Base = new BDD_STOCK();

        Base.Add(new PRODUIT { Nom = "test", Reference = "test" });
       

        
    }
}
