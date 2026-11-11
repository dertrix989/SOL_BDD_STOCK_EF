using BDD_STOCK_EF.MODELS;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;

namespace WEB_API_STOCKAGE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Factory = WebApplication.CreateBuilder();


           

            Factory.Services.AddOpenApi();
            Factory.Services.AddControllers();
            Factory.Services.AddDbContext<BDD_STOCK>();
            var Serveur = Factory.Build();

            Serveur.MapOpenApi();
            Serveur.MapScalarApiReference();

            Serveur.MapControllers();
            Serveur.Run();


        }
    }
}
