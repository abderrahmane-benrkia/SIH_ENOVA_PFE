-- Repair seeded credentials (Admin123! / Test123!) — run after migrations if login fails.
SET NOCOUNT ON;

DECLARE @AdminHash NVARCHAR(400) = N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=';
DECLARE @TestHash NVARCHAR(400) = N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=';

UPDATE Users SET PasswordHash = @AdminHash, IsActive = 1, ServiceHospitalId = 1, HospitalUnitId = 1
WHERE Username IN (N'admin', N'superadmin', N'admin_oujda', N'admin_tanger', N'admin_rabat');

UPDATE Users SET PasswordHash = @TestHash, IsActive = 1
WHERE Username IN (N'medecin1', N'infirmierchef1', N'regie1', N'pharma1', N'infirmier1', N'med_oujda', N'inf_oujda', N'agent_oujda');

SELECT Username, RoleId, ServiceHospitalId, HospitalUnitId, LEFT(PasswordHash, 48) AS HashPrefix
FROM Users
ORDER BY Id;
