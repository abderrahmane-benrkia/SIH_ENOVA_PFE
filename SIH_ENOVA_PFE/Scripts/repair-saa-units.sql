-- Canonical SAA units (additive renames, stable ids 4/7/38/39; id 40 archived).
SET NOCOUNT ON;

UPDATE HospitalUnits SET Name = N'Régie' WHERE Id = 4 AND ServiceHospitalId = 3;
UPDATE HospitalUnits SET Name = N'SAA' WHERE Id = 7 AND ServiceHospitalId = 3;
UPDATE HospitalUnits SET Name = N'Recouvrement' WHERE Id = 38 AND ServiceHospitalId = 3;
UPDATE HospitalUnits SET Name = N'RDV' WHERE Id = 39 AND ServiceHospitalId = 3;
UPDATE HospitalUnits SET Name = N'Accueil (archivé)' WHERE Id = 40 AND ServiceHospitalId = 3;

SELECT Id, Name, ServiceHospitalId
FROM HospitalUnits
WHERE ServiceHospitalId = 3
ORDER BY Id;
