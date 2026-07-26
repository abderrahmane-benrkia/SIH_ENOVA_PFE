-- Idempotent: align Modules table with the 10 official VitaCore modules (stable IDs 1-9, 11).
SET NOCOUNT ON;

DECLARE @Official TABLE (Id INT PRIMARY KEY, Name NVARCHAR(200), Route NVARCHAR(200));
INSERT INTO @Official (Id, Name, Route) VALUES
    (1,  N'Tableau de bord BI', N'/menu'),
    (2,  N'Gestion de Facturation', N'/mod/facturation'),
    (3,  N'Recouvrement', N'/mod/recouvrement'),
    (4,  N'Régie', N'/mod/regie'),
    (5,  N'Pharmacie', N'/mod/pharmacie'),
    (6,  N'Dossier de Consultation', N'/mod/dossier-consultation'),
    (7,  N'Hospitalisation', N'/mod/hospitalisations'),
    (8,  N'Bloc Opératoire', N'/mod/bloc-operatoire'),
    (9,  N'Planification Hospitalière (Gestion RDV)', N'/mod/rdv'),
    (11, N'Urgence', N'/mod/urgence');

MERGE Modules AS target
USING @Official AS source ON target.Id = source.Id
WHEN MATCHED THEN
    UPDATE SET Name = source.Name, Route = source.Route
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, Name, Route) VALUES (source.Id, source.Name, source.Route);

-- Retired module IDs (non-official catalog extensions)
DECLARE @RetiredIds TABLE (Id INT PRIMARY KEY);
INSERT INTO @RetiredIds (Id) VALUES (12), (13), (14), (15), (16), (17), (18);

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = N'UserModules')
BEGIN
    DELETE um FROM UserModules um
    INNER JOIN @RetiredIds r ON um.ModuleId = r.Id;
END

IF EXISTS (SELECT 1 FROM sys.tables WHERE name = N'RoleModules')
BEGIN
    DELETE rm FROM RoleModules rm
    INNER JOIN @RetiredIds r ON rm.ModuleId = r.Id;
END

DELETE m FROM Modules m
INNER JOIN @RetiredIds r ON m.Id = r.Id;

SELECT Id, Name, Route FROM Modules
WHERE Id IN (SELECT Id FROM @Official)
ORDER BY Id;

PRINT 'Official VitaCore modules sync complete.';
