using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BDD_STOCK_EF;
using BDD_STOCK_EF.MODELS;
using Microsoft.EntityFrameworkCore;

namespace WEB_API_STOCKAGE.CONTROLLERS
{
    [Route("PRODUITS")]
    [ApiController]
    public class PRODUIT_CONTROLLER : ControllerBase
    {
        BDD_STOCK _Base = new BDD_STOCK();

        public PRODUIT_CONTROLLER(BDD_STOCK P_Base)
        {
            _Base = P_Base;
        }

        [HttpGet("Get_All")]

        public async Task<List<PRODUIT_DTO_MINIMAL>> Get_All()
        {
            return await _Base.Les_Produits.Select(p => new PRODUIT_DTO_MINIMAL
            {
                Id = p.Id,
                Nom = p.Nom,
                Reference = p.Reference
            }).ToListAsync();
        }


        [HttpGet("Get_By_Id/{id}")]

        public IQueryable<PRODUIT_DTO_DETAILLE> Get_By_Id([FromRoute(Name = "id")] int P_id)
        {
            var liste = _Base.Les_Produits.Include(nameof(PRODUIT.Son_Emballage));

            return liste.Select(p => new PRODUIT_DTO_DETAILLE
            {
                Id = p.Id,
                Nom = p.Nom,
                Reference = p.Reference,
                Nom_Emballage = p.Son_Emballage.Nom
            }).Where(p => p.Id == P_id);
          
        }

        [HttpPost("Add")]
        public async Task<bool> Ajouter([FromBody] PRODUIT_DTO_MINIMAL P_Produit)
        {   

            try
            {
                PRODUIT produit = await _Base.Les_Produits.Where(p => p.Nom == P_Produit.Nom).FirstAsync();
                return false;

            }
            catch
            {
                 await _Base.Les_Produits.AddAsync(new PRODUIT { Nom = P_Produit.Nom, Reference = P_Produit.Reference, EmballageId = 7});
                 await _Base.SaveChangesAsync();
                 return true;
                
            }

        }

        //[HttpPut("Update")]

        //public async Task<bool> Update()

    }

    public class PRODUIT_DTO_MINIMAL
    {   
        public string Nom { get; set; }
        public int Id { get; set; }
        public string Reference { get; set; }   

    }

    public class PRODUIT_DTO_DETAILLE
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Reference { get; set; }
        public string Nom_Emballage { get; set; }

    }


}
