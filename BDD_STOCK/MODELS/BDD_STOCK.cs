using Microsoft.EntityFrameworkCore;

namespace BDD_STOCK.MODELS
{
    public class BDD_STOCK : DbContext
    {
        const string CHAINE_CONNEXION = @"Data Source=PC_MAORIS\SQLEXPRESS02;Initial Catalog=BDD_STOCK_EF;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        protected override void OnConfiguring(DbContextOptionsBuilder P_option)
        {
            base.OnConfiguring(P_option);

            P_option.UseSqlServer(CHAINE_CONNEXION);
        }

        public DbSet<PRODUIT> Les_Produits { get; set; }
        public DbSet<EMBALLAGE> Les_Emballages { get; set; }
        public DbSet<STOCKAGE> Les_Stockages { get; set; }
        public DbSet<ENTREPOT> Les_Entrepots { get; set; }
    }
}
