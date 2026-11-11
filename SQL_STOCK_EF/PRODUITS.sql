CREATE TABLE [dbo].[PRODUITS]
(
	[Id] INT NOT NULL PRIMARY KEY identity(1,1),
	[Reference] varchar(32),
	[Nom] varchar(32),
	[EmballageId] int, 
    CONSTRAINT [FK_PRODUITS_EMBALLAGES] FOREIGN KEY ([EmballageId]) REFERENCES [EMBALLAGES]([Id])
)
