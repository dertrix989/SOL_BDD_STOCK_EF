using BDD_STOCK_EF.MODELS;
using Microsoft.EntityFrameworkCore;

namespace TEST_BDD_STOCK;

internal class Program
{
    static async Task Main(string[] args)
    {
        BDD_STOCK Base = new BDD_STOCK();

        // quantité totale pour chaque produit

        var liste = Base.Les_Produits.Include(nameof(PRODUIT.Stockages));

        await liste.ForEachAsync(produit =>
        {
            int quantite_totale = 0;
            Console.WriteLine(produit.Nom);
            foreach (var stockage in produit.Stockages)
            {
                quantite_totale += stockage.Quantite;
            }
            Console.WriteLine(quantite_totale);
            Console.WriteLine("//////////////////////////");

        });

        
    }
}
