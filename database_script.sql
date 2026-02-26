-- Script SQL pour créer la base de données complète
-- Compatible avec SQL Server et le projet ASP.NET Core

-- Créer la base de données si elle n'existe pas
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GestionVenteFact')
BEGIN
    CREATE DATABASE GestionVenteFact;
END
GO

USE GestionVenteFact;
GO

-- Supprimer les tables existantes si besoin (pour recréation propre)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'LigneCommandes')
    DROP TABLE LigneCommandes;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Paiements')
    DROP TABLE Paiements;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Factures')
    DROP TABLE Factures;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'BonCommandes')
    DROP TABLE BonCommandes;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Commandes')
    DROP TABLE Commandes;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Produits')
    DROP TABLE Produits;
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Clients')
    DROP TABLE Clients;
GO

-- Table Clients
CREATE TABLE Clients (
    IdCL INT IDENTITY(1,1) PRIMARY KEY,
    Nom NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    Adresse NVARCHAR(200) NULL
);
GO

-- Table Produits
CREATE TABLE Produits (
    IdPR INT IDENTITY(1,1) PRIMARY KEY,
    Nom NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Prix DECIMAL(18,2) NOT NULL,
    QuantiteStock INT NOT NULL DEFAULT 0
);
GO

-- Table Commandes
CREATE TABLE Commandes (
    IdCMD INT IDENTITY(1,1) PRIMARY KEY,
    DateCMD DATETIME2 NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL DEFAULT 'En cours',
    ClientIdCL INT NOT NULL,
    CONSTRAINT FK_Commandes_Clients FOREIGN KEY (ClientIdCL) REFERENCES Clients(IdCL)
);
GO

-- Table BonCommandes
CREATE TABLE BonCommandes (
    IdBC INT IDENTITY(1,1) PRIMARY KEY,
    NumBC NVARCHAR(50) NOT NULL,
    IdCMD INT NOT NULL,
    CONSTRAINT FK_BonCommandes_Commandes FOREIGN KEY (IdCMD) REFERENCES Commandes(IdCMD)
);
GO

-- Table Factures
CREATE TABLE Factures (
    IdF INT IDENTITY(1,1) PRIMARY KEY,
    DateFacture DATETIME2 NOT NULL DEFAULT GETDATE(),
    MontantTotal DECIMAL(18,2) NOT NULL,
    IdCMD INT NOT NULL,
    CONSTRAINT FK_Factures_Commandes FOREIGN KEY (IdCMD) REFERENCES Commandes(IdCMD)
);
GO

-- Table Paiements
CREATE TABLE Paiements (
    IdP INT IDENTITY(1,1) PRIMARY KEY,
    DatePaiement DATETIME2 NOT NULL DEFAULT GETDATE(),
    Montant DECIMAL(18,2) NOT NULL,
    ModePaiement NVARCHAR(50) NULL,
    IdF INT NOT NULL,
    CONSTRAINT FK_Paiements_Factures FOREIGN KEY (IdF) REFERENCES Factures(IdF)
);
GO

-- Table LigneCommandes
CREATE TABLE LigneCommandes (
    IdLC INT IDENTITY(1,1) PRIMARY KEY,
    Quantite INT NOT NULL DEFAULT 1,
    PrixUnitaire DECIMAL(18,2) NOT NULL,
    IdCMD INT NOT NULL,
    IdPR INT NOT NULL,
    CONSTRAINT FK_LigneCommandes_Commandes FOREIGN KEY (IdCMD) REFERENCES Commandes(IdCMD),
    CONSTRAINT FK_LigneCommandes_Produits FOREIGN KEY (IdPR) REFERENCES Produits(IdPR)
);
GO

-- Insérer des données de test
-- Clients
INSERT INTO Clients (Nom, Telephone, Email, Adresse) VALUES
('Client par défaut', '0123456789', 'client@default.com', 'Adresse par défaut'),
('Entreprise Alpha', '0234567890', 'alpha@entreprise.com', '123 Rue de la Paix, Paris'),
('Société Beta', '0345678901', 'beta@societe.com', '456 Avenue des Champs, Lyon'),
('SARL Gamma', '0456789012', 'gamma@sarl.com', '789 Boulevard Liberté, Marseille');
GO

-- Produits
INSERT INTO Produits (Nom, Description, Prix, QuantiteStock) VALUES
('Ordinateur Portable', 'PC portable 15 pouces, 8GB RAM, 256GB SSD', 899.99, 50),
('Souris Optique', 'Souris sans fil USB', 29.99, 200),
('Clavier Mécanique', 'Clavier RGB mécanique', 79.99, 100),
('Moniteur 24 pouces', 'Écran LED Full HD', 199.99, 75),
('Imprimante Laser', 'Imprimante noir et blanc', 299.99, 30);
GO

-- Commandes de test
INSERT INTO Commandes (DateCMD, Status, ClientIdCL) VALUES
(GETDATE(), 'En cours', 1),
(DATEADD(day, -1, GETDATE()), 'Terminée', 2),
(DATEADD(day, -2, GETDATE()), 'En attente', 3),
(DATEADD(day, -3, GETDATE()), 'En cours', 4);
GO

-- BonCommandes de test
INSERT INTO BonCommandes (NumBC, IdCMD) VALUES
('BC-2024-001', 1),
('BC-2024-002', 2),
('BC-2024-003', 3),
('BC-2024-004', 4);
GO

-- Factures de test
INSERT INTO Factures (DateFacture, MontantTotal, IdCMD) VALUES
(DATEADD(day, -1, GETDATE()), 1009.98, 1),
(DATEADD(day, -2, GETDATE()), 279.98, 2),
(DATEADD(day, -3, GETDATE()), 199.99, 3);
GO

-- Paiements de test
INSERT INTO Paiements (DatePaiement, Montant, ModePaiement, IdF) VALUES
(DATEADD(day, -1, GETDATE()), 1009.98, 'Carte bancaire', 1),
(DATEADD(day, -2, GETDATE()), 279.98, 'Virement bancaire', 2),
(DATEADD(day, -3, GETDATE()), 199.99, 'PayPal', 3);
GO

-- LigneCommandes de test
INSERT INTO LigneCommandes (Quantite, PrixUnitaire, IdCMD, IdPR) VALUES
(1, 899.99, 1, 1),
(1, 109.99, 1, 2),
(1, 279.98, 2, 3),
(1, 199.99, 3, 4);
GO

-- Vérifier les données
SELECT 'Clients' as TableName, COUNT(*) as RecordCount FROM Clients
UNION ALL
SELECT 'Produits', COUNT(*) FROM Produits
UNION ALL
SELECT 'Commandes', COUNT(*) FROM Commandes
UNION ALL
SELECT 'BonCommandes', COUNT(*) FROM BonCommandes
UNION ALL
SELECT 'Factures', COUNT(*) FROM Factures
UNION ALL
SELECT 'Paiements', COUNT(*) FROM Paiements
UNION ALL
SELECT 'LigneCommandes', COUNT(*) FROM LigneCommandes;
GO

PRINT 'Base de données GestionVenteFact créée avec succès!';
PRINT 'Données de test insérées!';
