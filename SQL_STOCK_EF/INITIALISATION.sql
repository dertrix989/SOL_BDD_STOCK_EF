/*
a ajouter le user avec droit 
*/

DELETE STOCKAGES 
DELETE PRODUITS 
DELETE ENTREPOTS 
DELETE EMBALLAGES 
 
SET IDENTITY_INSERT [dbo].[EMBALLAGES] ON  
GO 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (1, N'Petite Boite') 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (2, N'Grande Boite') 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (3, N'Petit Sachet') 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (4, N'Grand Sachet') 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (5, N'Petit Tube') 
INSERT [dbo].[EMBALLAGES] ([Id], [Nom]) VALUES (6, N'Grand Tube') 
GO 
 
SET IDENTITY_INSERT [dbo].[EMBALLAGES] OFF 
GO 
 
SET IDENTITY_INSERT [dbo].[PRODUITS] ON  
GO 
INSERT [dbo].[PRODUITS] ([Id], [Reference], [Nom], [EmballageId]) VALUES (1, N'R10', N'Resistance 10Ohms', 3) 
INSERT [dbo].[PRODUITS] ([Id], [Reference], [Nom], [EmballageId]) VALUES (2, N'R100', N'Resistannce 100Ohms', 3) 
INSERT [dbo].[PRODUITS] ([Id], [Reference], [Nom], [EmballageId]) VALUES (3, N'C10', N'Capacité 10uF', 2) 
INSERT [dbo].[PRODUITS] ([Id], [Reference], [Nom], [EmballageId]) VALUES (4, N'C100', N'Capacité 100uF', 2) 
INSERT [dbo].[PRODUITS] ([Id], [Reference], [Nom], [EmballageId]) VALUES (5, N'NE555', N'Timer 100Khz', 1) 
 
 
SET IDENTITY_INSERT [dbo].[PRODUITS] OFF 
GO 
 
SET IDENTITY_INSERT [dbo].[ENTREPOTS] ON  
GO 
INSERT [dbo].[ENTREPOTS] ([Id], [Adresse]) VALUES (1, N'Nimes') 
INSERT [dbo].[ENTREPOTS] ([Id], [Adresse]) VALUES (2, N'Montpellier') 
INSERT [dbo].[ENTREPOTS] ([Id], [Adresse]) VALUES (3, N'Arles') 
GO 
 
SET IDENTITY_INSERT [dbo].[ENTREPOTS] OFF 
GO 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (1, 1, 200) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (2, 1, 800) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (1, 2, 2000) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (3, 2, 3000) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (3, 3, 1000) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (3, 4, 3000) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (2, 5, 4000) 
INSERT [dbo].[STOCKAGES] ([EntrepotId], [ProduitId], [Quantite]) VALUES (3, 5, 8000) 
GO