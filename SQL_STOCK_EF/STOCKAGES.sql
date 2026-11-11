CREATE TABLE [dbo].[STOCKAGES]
(
	[EntrepotId] int not null,
	[ProduitId] int not null,
	[Quantite] int 
	CONSTRAINT [PK_STOCKAGES] PRIMARY KEY ([EntrepotId], [ProduitId]), 
    CONSTRAINT [FK_STOCKAGES_ENTREPOTS] FOREIGN KEY ([EntrepotId]) REFERENCES [ENTREPOTS]([Id]), 
    CONSTRAINT [FK_STOCKAGES_PRODUITS] FOREIGN KEY ([ProduitId]) REFERENCES [PRODUITS]([Id])
)
