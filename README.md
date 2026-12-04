# SOL_BDD_STOCK_EF: stock management with Entity Framework Core + Web API

Stock management for products, packaging and warehouses: a SQL Server database designed from a data model,
accessed through **Entity Framework Core**, and exposed through an **ASP.NET Core Web API**.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Data model
- **PRODUIT** (product): reference, name, packaging
- **EMBALLAGE** (packaging): name
- **ENTREPOT** (warehouse): address
- **STOCKAGE** (stock): quantity of a product in a warehouse (product + warehouse composite key)

The design notes (functional dependencies) are in `SQL_STOCK_EF/CONCEPTION.txt`.

## Solution structure
| Project | Role |
|---|---|
| `SQL_STOCK_EF` | SQL Server database project (tables and initialisation script) |
| `BDD_STOCK_EF` / `BDD_STOCK` | EF Core models and `DbContext` (shared projects) |
| `WEB_API_STOCKAGE` | ASP.NET Core Web API with a hand-written `PRODUITS` controller |
| `TEST_BDD_STOCK` | Console test project |

## API endpoints
- `GET /PRODUITS/Get_All`
- `GET /PRODUITS/Get_By_Id/{id}`
- `POST /PRODUITS/Add`

The API is documented with OpenAPI + Scalar.

## Tech stack
C# / .NET 10 · Entity Framework Core · SQL Server · ASP.NET Core Web API · OpenAPI / Scalar

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)
- A SQL Server instance: deploy the `SQL_STOCK_EF` project, then set your connection string

```bash
git clone https://github.com/dertrix989/SOL_BDD_STOCK_EF.git
cd SOL_BDD_STOCK_EF
dotnet run --project WEB_API_STOCKAGE
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.
