IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE TABLE [Patients] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] nvarchar(80) NOT NULL,
        [LastName] nvarchar(80) NOT NULL,
        [Cin] nvarchar(20) NOT NULL,
        [BirthDate] date NOT NULL,
        [Gender] nvarchar(20) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Address] nvarchar(250) NULL,
        CONSTRAINT [PK_Patients] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE TABLE [ServiceHospitals] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(120) NOT NULL,
        CONSTRAINT [PK_ServiceHospitals] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [PasswordHash] nvarchar(400) NOT NULL,
        [FullName] nvarchar(120) NOT NULL,
        [RoleId] int NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE TABLE [Doctors] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Specialty] nvarchar(120) NOT NULL,
        [ServiceHospitalId] int NOT NULL,
        CONSTRAINT [PK_Doctors] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Doctors_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Doctors_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Name])
    VALUES (1, N''Admin''),
    (2, N''Agent''),
    (3, N''Doctor'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'IsActive', N'PasswordHash', N'RoleId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [FullName], [IsActive], [PasswordHash], [RoleId], [Username])
    VALUES (1, N''Administrator'', CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co='', 1, N''admin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'IsActive', N'PasswordHash', N'RoleId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Doctors_ServiceHospitalId] ON [Doctors] ([ServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Doctors_UserId] ON [Doctors] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Patients_Cin] ON [Patients] ([Cin]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ServiceHospitals_Name] ON [ServiceHospitals] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_RoleId] ON [Users] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415174025_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260415174025_InitialCreate', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    ALTER TABLE [Users] ADD [HospitalUnitId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    ALTER TABLE [Users] ADD [ServiceHospitalId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    CREATE TABLE [HospitalUnits] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(120) NOT NULL,
        [ServiceHospitalId] int NOT NULL,
        CONSTRAINT [PK_HospitalUnits] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalUnits_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (1, N''Administration'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [HospitalUnitId] = 1, [ServiceHospitalId] = 1
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (1, N''Unité Centrale'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    CREATE INDEX [IX_Users_HospitalUnitId] ON [Users] ([HospitalUnitId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    CREATE INDEX [IX_Users_ServiceHospitalId] ON [Users] ([ServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    CREATE UNIQUE INDEX [IX_HospitalUnits_ServiceHospitalId_Name] ON [HospitalUnits] ([ServiceHospitalId], [Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_HospitalUnits_HospitalUnitId] FOREIGN KEY ([HospitalUnitId]) REFERENCES [HospitalUnits] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260415180259_AddUserServiceAndUnit'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260415180259_AddUserServiceAndUnit', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416004659_SeedTestMenuUsers'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Name])
    VALUES (4, N''Infirmier Chef''),
    (5, N''Infirmier'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416004659_SeedTestMenuUsers'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (2, N''Médecin''),
    (3, N''SAA''),
    (4, N''Pharmacie''),
    (5, N''Chirurgie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416004659_SeedTestMenuUsers'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (2, N''Consultation'', 2),
    (3, N''Hospitalisation'', 2),
    (4, N''Régie'', 3),
    (5, N''Stock'', 4),
    (6, N''Bloc'', 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416004659_SeedTestMenuUsers'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'HospitalUnitId', N'IsActive', N'PasswordHash', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [FullName], [HospitalUnitId], [IsActive], [PasswordHash], [RoleId], [ServiceHospitalId], [Username])
    VALUES (2, N''Dr Amine'', 2, CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co='', 3, 2, N''medecin1''),
    (3, N''Sara Chef'', 3, CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co='', 4, 2, N''infirmierchef1''),
    (4, N''Agent Régie'', 4, CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co='', 2, 3, N''regie1''),
    (5, N''Pharmacien Yassine'', 5, CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co='', 2, 4, N''pharma1''),
    (6, N''Omar Infirmier'', 6, CAST(1 AS bit), N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co='', 5, 5, N''infirmier1'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'FullName', N'HospitalUnitId', N'IsActive', N'PasswordHash', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260416004659_SeedTestMenuUsers'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260416004659_SeedTestMenuUsers', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    DROP INDEX [IX_Patients_Cin] ON [Patients];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'FullName');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Users] ALTER COLUMN [FullName] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [Cin] nvarchar(20) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [Email] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [EtablissementId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [ExpirationDate] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [FirstName] nvarchar(80) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [LastName] nvarchar(80) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD [Phone] nvarchar(40) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Patients] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Patients] ADD [EtablissementId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Action] nvarchar(500) NOT NULL,
        [ActionDate] datetime2 NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AuditLogs_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE TABLE [Etablissements] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [City] nvarchar(120) NULL,
        [Type] nvarchar(80) NULL,
        [Address] nvarchar(300) NULL,
        [Phone] nvarchar(40) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Etablissements] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE TABLE [LoginHistories] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [LoginDate] datetime2 NOT NULL,
        [IPAddress] nvarchar(64) NULL,
        CONSTRAINT [PK_LoginHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoginHistories_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE TABLE [Modules] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Route] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_Modules] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE TABLE [RoleModules] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ModuleId] int NOT NULL,
        CONSTRAINT [PK_RoleModules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleModules_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RoleModules_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'City', N'Code', N'IsActive', N'Name', N'Phone', N'Type') AND [object_id] = OBJECT_ID(N'[Etablissements]'))
        SET IDENTITY_INSERT [Etablissements] ON;
    EXEC(N'INSERT INTO [Etablissements] ([Id], [Address], [City], [Code], [IsActive], [Name], [Phone], [Type])
    VALUES (1, N''Centre-ville'', N''Oujda'', N''HP_OUJDA'', CAST(1 AS bit), N''HP Oujda'', N''+212-5-36-00-00-00'', N''HP''),
    (2, N''Route de l’hôpital'', N''Tanger'', N''CHU_TNG'', CAST(1 AS bit), N''CHU Tanger'', N''+212-5-39-00-00-00'', N''CHU''),
    (3, N''Quartier administratif'', N''Rabat'', N''H_RABAT'', CAST(1 AS bit), N''Hôpital Rabat'', N''+212-5-37-00-00-00'', N''Hôpital'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'City', N'Code', N'IsActive', N'Name', N'Phone', N'Type') AND [object_id] = OBJECT_ID(N'[Etablissements]'))
        SET IDENTITY_INSERT [Etablissements] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    UPDATE dbo.Patients SET EtablissementId = 1 WHERE EtablissementId = 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [ServiceHospitals] SET [Name] = N''Médecine''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (6, N''Régie''),
    (7, N''Urgences''),
    (8, N''Bloc Opératoire'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Régie Centrale'', [ServiceHospitalId] = 6
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Bloc A''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (7, N''Unité SAA'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] ON;
    EXEC(N'INSERT INTO [Modules] ([Id], [Name], [Route])
    VALUES (1, N''Planification Hospitalière'', N''/mod/planification''),
    (2, N''Dossier Consultation'', N''/mod/dossier-consultation''),
    (3, N''Tableaux BI'', N''/mod/tableaux-bi''),
    (4, N''Pharmacie'', N''/mod/pharmacie''),
    (5, N''Hospitalisation'', N''/mod/hospitalisation''),
    (6, N''Urgence'', N''/mod/urgence''),
    (7, N''Bloc Opératoire'', N''/mod/bloc-operatoire''),
    (8, N''Régie'', N''/mod/regie''),
    (9, N''Recouvrement'', N''/mod/recouvrement''),
    (10, N''Gestion Facturation'', N''/mod/facturation'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Name] = N''AdminLocal''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Name] = N''Medecin''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Name] = N''InfirmierChef''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Name])
    VALUES (6, N''AdminNational''),
    (7, N''Pharmacien'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Administrator'', [LastName] = N''Système'', [Phone] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Amine'', [LastName] = N''Médecin'', [Phone] = NULL
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Sara'', [LastName] = N''Chef'', [Phone] = NULL
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Agent'', [LastName] = N''Régie'', [Phone] = NULL, [ServiceHospitalId] = 6
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Yassine'', [LastName] = N''Pharmacien'', [Phone] = NULL, [RoleId] = 7
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [Cin] = NULL, [CreatedAt] = ''2026-01-01T00:00:00.0000000Z'', [Email] = NULL, [EtablissementId] = 1, [ExpirationDate] = NULL, [FirstName] = N''Omar'', [LastName] = N''Infirmier'', [Phone] = NULL
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (8, N''Bloc principal'', 8)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cin', N'CreatedAt', N'Email', N'EtablissementId', N'ExpirationDate', N'FirstName', N'FullName', N'HospitalUnitId', N'IsActive', N'LastName', N'PasswordHash', N'Phone', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
    VALUES (7, NULL, ''2026-01-01T00:00:00.0000000Z'', NULL, NULL, NULL, N''Super'', N''Super Administrateur National'', 1, CAST(1 AS bit), N''Administrateur'', N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co='', NULL, 6, 1, N''superadmin''),
    (8, NULL, ''2026-01-01T00:00:00.0000000Z'', NULL, 1, NULL, N''Admin'', N''Admin HP Oujda'', 1, CAST(1 AS bit), N''HP Oujda'', N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co='', NULL, 1, 1, N''admin_oujda'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cin', N'CreatedAt', N'Email', N'EtablissementId', N'ExpirationDate', N'FirstName', N'FullName', N'HospitalUnitId', N'IsActive', N'LastName', N'PasswordHash', N'Phone', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE INDEX [IX_Users_EtablissementId] ON [Users] ([EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Patients_EtablissementId_Cin] ON [Patients] ([EtablissementId], [Cin]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_UserId] ON [AuditLogs] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Etablissements_Code] ON [Etablissements] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE INDEX [IX_LoginHistories_UserId] ON [LoginHistories] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Modules_Name] ON [Modules] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE INDEX [IX_RoleModules_ModuleId] ON [RoleModules] ([ModuleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RoleModules_RoleId_ModuleId] ON [RoleModules] ([RoleId], [ModuleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Patients] ADD CONSTRAINT [FK_Patients_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419012049_NationalSihMultiEstablishment'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260419012049_NationalSihMultiEstablishment', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    DROP INDEX [IX_Etablissements_Code] ON [Etablissements];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    ALTER TABLE [Etablissements] ADD [DeletedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    ALTER TABLE [Etablissements] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    EXEC(N'UPDATE [Etablissements] SET [DeletedAt] = NULL, [IsDeleted] = CAST(0 AS bit)
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    EXEC(N'UPDATE [Etablissements] SET [DeletedAt] = NULL, [IsDeleted] = CAST(0 AS bit)
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    EXEC(N'UPDATE [Etablissements] SET [DeletedAt] = NULL, [IsDeleted] = CAST(0 AS bit)
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Etablissements_Code] ON [Etablissements] ([Code]) WHERE [IsDeleted] = 0');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260419013539_AddEtablissementSoftDeleteAndFilteredCodeIndex', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419020447_SeedEtablissementChuFes'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'City', N'Code', N'DeletedAt', N'IsActive', N'IsDeleted', N'Name', N'Phone', N'Type') AND [object_id] = OBJECT_ID(N'[Etablissements]'))
        SET IDENTITY_INSERT [Etablissements] ON;
    EXEC(N'INSERT INTO [Etablissements] ([Id], [Address], [City], [Code], [DeletedAt], [IsActive], [IsDeleted], [Name], [Phone], [Type])
    VALUES (4, N''Quartier médical'', N''Fès'', N''CHU_FES'', NULL, CAST(1 AS bit), CAST(0 AS bit), N''CHU Fès'', N''+212-5-35-00-00-00'', N''CHU'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'City', N'Code', N'DeletedAt', N'IsActive', N'IsDeleted', N'Name', N'Phone', N'Type') AND [object_id] = OBJECT_ID(N'[Etablissements]'))
        SET IDENTITY_INSERT [Etablissements] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419020447_SeedEtablissementChuFes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260419020447_SeedEtablissementChuFes', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419022731_SeedAdminLocalTangerRabat'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cin', N'CreatedAt', N'Email', N'EtablissementId', N'ExpirationDate', N'FirstName', N'FullName', N'HospitalUnitId', N'IsActive', N'LastName', N'PasswordHash', N'Phone', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
    VALUES (9, NULL, ''2026-01-01T00:00:00.0000000Z'', N''admin.tanger@chu.ma'', 2, NULL, N''Admin'', N''Admin CHU Tanger'', 1, CAST(1 AS bit), N''CHU Tanger'', N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co='', NULL, 1, 1, N''admin_tanger''),
    (10, NULL, ''2026-01-01T00:00:00.0000000Z'', N''admin.rabat@hopital.ma'', 3, NULL, N''Admin'', N''Admin Hôpital Rabat'', 1, CAST(1 AS bit), N''Hôpital Rabat'', N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$fCJgWABMwZBr/qTA7amX3D7ZhHF3IlGvUxx2jdlR8co='', NULL, 1, 1, N''admin_rabat'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cin', N'CreatedAt', N'Email', N'EtablissementId', N'ExpirationDate', N'FirstName', N'FullName', N'HospitalUnitId', N'IsActive', N'LastName', N'PasswordHash', N'Phone', N'RoleId', N'ServiceHospitalId', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260419022731_SeedAdminLocalTangerRabat'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260419022731_SeedAdminLocalTangerRabat', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421184827_SeedLocalUsersOujdaSample'
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'med_oujda')
       AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 11)
    BEGIN
        SET IDENTITY_INSERT [Users] ON;
        INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
        VALUES (11, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Amine', N'Dr Amine (Oujda)', 2, CAST(1 AS bit), N'Médecin Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 3, 2, N'med_oujda');
        SET IDENTITY_INSERT [Users] OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'inf_oujda')
       AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 12)
    BEGIN
        SET IDENTITY_INSERT [Users] ON;
        INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
        VALUES (12, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Omar', N'Omar Infirmier (Oujda)', 3, CAST(1 AS bit), N'Infirmier Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 5, 2, N'inf_oujda');
        SET IDENTITY_INSERT [Users] OFF;
    END

    IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = N'agent_oujda')
       AND NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 13)
    BEGIN
        SET IDENTITY_INSERT [Users] ON;
        INSERT INTO [Users] ([Id], [Cin], [CreatedAt], [Email], [EtablissementId], [ExpirationDate], [FirstName], [FullName], [HospitalUnitId], [IsActive], [LastName], [PasswordHash], [Phone], [RoleId], [ServiceHospitalId], [Username])
        VALUES (13, NULL, '2026-01-01T00:00:00.0000000Z', NULL, 1, NULL, N'Sara', N'Sara Agent (Oujda)', 4, CAST(1 AS bit), N'Agent Oujda', N'PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$XfaJ+w8jB/Reiu8oYTiHuYepvIOocuHhkJxL9feb1co=', NULL, 2, 6, N'agent_oujda');
        SET IDENTITY_INSERT [Users] OFF;
    END
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421184827_SeedLocalUsersOujdaSample'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260421184827_SeedLocalUsersOujdaSample', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Allergies] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [City] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Commentaire] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [DebtorType] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Email] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Insurance] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Ipp] nvarchar(40) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Nationality] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Notes] nvarchar(2000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Organisme] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [PhotoPath] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    ALTER TABLE [Patients] ADD [Region] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    CREATE TABLE [PatientEstablishmentShares] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [EtablissementId] int NOT NULL,
        [LinkedAt] datetime2 NOT NULL,
        [LinkedByUserId] int NULL,
        CONSTRAINT [PK_PatientEstablishmentShares] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientEstablishmentShares_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientEstablishmentShares_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Patients_EtablissementId_Ipp] ON [Patients] ([EtablissementId], [Ipp]) WHERE [Ipp] IS NOT NULL AND [Ipp] <> N''''');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    CREATE INDEX [IX_PatientEstablishmentShares_EtablissementId] ON [PatientEstablishmentShares] ([EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PatientEstablishmentShares_PatientId_EtablissementId] ON [PatientEstablishmentShares] ([PatientId], [EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260421210644_PatientModuleExtended'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260421210644_PatientModuleExtended', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034041_AdvancedAccessAdmin_UserModules'
)
BEGIN
    CREATE TABLE [UserModules] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ModuleId] int NOT NULL,
        [IsActive] bit NOT NULL,
        [AssignedAt] datetime2 NOT NULL,
        [AssignedByUserId] int NULL,
        CONSTRAINT [PK_UserModules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserModules_Modules_ModuleId] FOREIGN KEY ([ModuleId]) REFERENCES [Modules] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserModules_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034041_AdvancedAccessAdmin_UserModules'
)
BEGIN
    CREATE INDEX [IX_UserModules_ModuleId] ON [UserModules] ([ModuleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034041_AdvancedAccessAdmin_UserModules'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserModules_UserId_ModuleId] ON [UserModules] ([UserId], [ModuleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034041_AdvancedAccessAdmin_UserModules'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260422034041_AdvancedAccessAdmin_UserModules', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034514_AdvancedAccessAdmin_ModuleCatalogExtensions'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] ON;
    EXEC(N'INSERT INTO [Modules] ([Id], [Name], [Route])
    VALUES (11, N''Tableau de Bord'', N''/menu''),
    (12, N''Patients'', N''/patients''),
    (13, N''Admissions'', N''/mod/admissions''),
    (14, N''Gestion RDV'', N''/mod/rdv''),
    (15, N''Rapports'', N''/mod/rapports''),
    (16, N''Dossier Médical'', N''/mod/dossier-medical''),
    (17, N''Facturation (gestion)'', N''/mod/facturation/gestion'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422034514_AdvancedAccessAdmin_ModuleCatalogExtensions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260422034514_AdvancedAccessAdmin_ModuleCatalogExtensions', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    UPDATE [Users] SET [ServiceHospitalId] = 3 WHERE [ServiceHospitalId] = 6;
    UPDATE [HospitalUnits] SET [ServiceHospitalId] = 3 WHERE [ServiceHospitalId] = 6;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [ServiceHospitalId] = 3
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    EXEC(N'DELETE FROM [ServiceHospitals]
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (9, N''Maternité''),
    (10, N''Laboratoire'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (9, N''Bloc maternité'', 9),
    (10, N''Laboratoire central'', 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] ON;
    EXEC(N'INSERT INTO [Modules] ([Id], [Name], [Route])
    VALUES (18, N''Laboratoire'', N''/mod/laboratoire'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422041829_HospitalOrg_SaaRegieLaboratoire'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260422041829_HospitalOrg_SaaRegieLaboratoire', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Guichet — encaissement & accueil''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Pôle accueil & orientation''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Name] = N''Administratif''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    EXEC(N'UPDATE [ServiceHospitals] SET [Name] = N''Service d''''Accueil et Admission (SAA)''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [FirstName] = N''Karim'', [FullName] = N''Karim Guichet'', [LastName] = N''Guichet''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422043129_HospitalAccessModelCleanup'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260422043129_HospitalAccessModelCleanup', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422045401_SaaDefaultUnitLabel'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''SAA''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260422045401_SaaDefaultUnitLabel'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260422045401_SaaDefaultUnitLabel', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE TABLE [PatientAdmissions] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [EtablissementId] int NOT NULL,
        [AdmissionNumber] nvarchar(32) NOT NULL,
        [ServiceHospitalId] int NOT NULL,
        [HospitalUnitId] int NOT NULL,
        [MotifAdmission] nvarchar(200) NOT NULL,
        [TypeAdmission] nvarchar(120) NOT NULL,
        [RealAdmissionDate] date NOT NULL,
        [TreatingDoctorId] int NULL,
        [PrescriberDoctorId] int NULL,
        [DebtorType] nvarchar(80) NOT NULL,
        [Organisme] nvarchar(200) NULL,
        [Commentaire] nvarchar(2000) NULL,
        [TotalPatient] decimal(18,2) NOT NULL,
        [TotalOrganisme] decimal(18,2) NOT NULL,
        [PaymentStatus] nvarchar(40) NOT NULL,
        [AdmissionStatus] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_PatientAdmissions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientAdmissions_Doctors_PrescriberDoctorId] FOREIGN KEY ([PrescriberDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAdmissions_Doctors_TreatingDoctorId] FOREIGN KEY ([TreatingDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAdmissions_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAdmissions_HospitalUnits_HospitalUnitId] FOREIGN KEY ([HospitalUnitId]) REFERENCES [HospitalUnits] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientAdmissions_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PatientAdmissions_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (15, N''Consultation maternité'', 9),
    (16, N''Hospitalisation maternité'', 9),
    (17, N''Biologie'', 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (11, N''Radiologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (11, N''Echo'', 11),
    (12, N''RX'', 11),
    (13, N''TDM'', 11),
    (14, N''IRM'', 11)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PatientAdmissions_EtablissementId_AdmissionNumber] ON [PatientAdmissions] ([EtablissementId], [AdmissionNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_HospitalUnitId] ON [PatientAdmissions] ([HospitalUnitId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_PatientId_EtablissementId] ON [PatientAdmissions] ([PatientId], [EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_PrescriberDoctorId] ON [PatientAdmissions] ([PrescriberDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_ServiceHospitalId] ON [PatientAdmissions] ([ServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_TreatingDoctorId] ON [PatientAdmissions] ([TreatingDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423034044_PatientAdmissionsWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260423034044_PatientAdmissionsWorkflow', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423041214_PatientAdmissionDebtorExtendedColumns'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [AssureNom] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423041214_PatientAdmissionDebtorExtendedColumns'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [Convention] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423041214_PatientAdmissionDebtorExtendedColumns'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [NumeroImmatriculation] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423041214_PatientAdmissionDebtorExtendedColumns'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260423041214_PatientAdmissionDebtorExtendedColumns', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    ALTER TABLE [Patients] ADD [DefaultAssureNom] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    ALTER TABLE [Patients] ADD [DefaultConvention] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    ALTER TABLE [Patients] ADD [DefaultDebtorType] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    ALTER TABLE [Patients] ADD [DefaultNumeroImmatriculation] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    ALTER TABLE [Patients] ADD [DefaultOrganisme] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423043255_PatientDefaultDebtorProfile'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260423043255_PatientDefaultDebtorProfile', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (12, N''ORL'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (13, N''Pédiatrie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (14, N''Cardiologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (15, N''Ophtalmologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (16, N''Dermatologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (17, N''Neurologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (18, N''Pneumologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (19, N''Gastro-entérologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (20, N''Traumatologie'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] ON;
    EXEC(N'INSERT INTO [ServiceHospitals] ([Id], [Name])
    VALUES (21, N''Réanimation'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceHospitals]'))
        SET IDENTITY_INSERT [ServiceHospitals] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (18, N''Consultation'', 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (19, N''Hospitalisation'', 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (20, N''Consultation'', 13)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (21, N''Hospitalisation'', 13)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (22, N''Consultation'', 14)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (23, N''Hospitalisation'', 14)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (24, N''Consultation'', 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (25, N''Hospitalisation'', 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (26, N''Consultation'', 16)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (27, N''Hospitalisation'', 16)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (28, N''Consultation'', 17)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (29, N''Hospitalisation'', 17)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (30, N''Consultation'', 18)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (31, N''Hospitalisation'', 18)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (32, N''Consultation'', 19)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (33, N''Hospitalisation'', 19)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (34, N''Consultation'', 20)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (35, N''Hospitalisation'', 20)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (36, N''Consultation'', 21)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (37, N''Hospitalisation'', 21)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (38, N''Admission'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (39, N''Facturation'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (40, N''Accueil'', 3)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (41, N''Consultation'', 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (42, N''Hospitalisation'', 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (43, N''Pharmacie'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (44, N''Administration'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (45, N''Urgences'', 7)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (46, N''Bloc'', 8)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (47, N''Biologie Médicale'', 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (48, N''Radiologie'', 11)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (49, N''Consultation'', 9)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (50, N''Hospitalisation'', 9)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] ON;
    EXEC(N'INSERT INTO [HospitalUnits] ([Id], [Name], [ServiceHospitalId])
    VALUES (51, N''Accouchement'', 9)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'ServiceHospitalId') AND [object_id] = OBJECT_ID(N'[HospitalUnits]'))
        SET IDENTITY_INSERT [HospitalUnits] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260423193058_ExpandHospitalServicesAndUnitsAdmin'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260423193058_ExpandHospitalServicesAndUnitsAdmin', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    ALTER TABLE [Patients] ADD [ChronicDiseases] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE TABLE [Consultations] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [DoctorId] int NOT NULL,
        [ConsultedAtUtc] datetime2 NOT NULL,
        [Motif] nvarchar(500) NOT NULL,
        [Diagnostic] nvarchar(2000) NOT NULL,
        [Observation] nvarchar(4000) NULL,
        [DecisionCode] nvarchar(40) NOT NULL,
        [DecisionNotes] nvarchar(500) NULL,
        CONSTRAINT [PK_Consultations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Consultations_Doctors_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Consultations_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE TABLE [Prescriptions] (
        [Id] int NOT NULL IDENTITY,
        [ConsultationId] int NOT NULL,
        CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prescriptions_Consultations_ConsultationId] FOREIGN KEY ([ConsultationId]) REFERENCES [Consultations] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE TABLE [RequestedExams] (
        [Id] int NOT NULL IDENTITY,
        [ConsultationId] int NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_RequestedExams] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RequestedExams_Consultations_ConsultationId] FOREIGN KEY ([ConsultationId]) REFERENCES [Consultations] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE TABLE [PrescriptionItems] (
        [Id] int NOT NULL IDENTITY,
        [PrescriptionId] int NOT NULL,
        [MedicineName] nvarchar(200) NOT NULL,
        [Dosage] nvarchar(120) NOT NULL,
        [Duration] nvarchar(120) NOT NULL,
        CONSTRAINT [PK_PrescriptionItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrescriptionItems_Prescriptions_PrescriptionId] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescriptions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE INDEX [IX_Consultations_DoctorId] ON [Consultations] ([DoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE INDEX [IX_Consultations_PatientAdmissionId] ON [Consultations] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE INDEX [IX_PrescriptionItems_PrescriptionId] ON [PrescriptionItems] ([PrescriptionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Prescriptions_ConsultationId] ON [Prescriptions] ([ConsultationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    CREATE INDEX [IX_RequestedExams_ConsultationId] ON [RequestedExams] ([ConsultationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260427041903_ConsultationWorkflowAndPatientChronic'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260427041903_ConsultationWorkflowAndPatientChronic', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [TotalGlobal] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE TABLE [PrestationCatalogs] (
        [Id] int NOT NULL IDENTITY,
        [EtablissementId] int NOT NULL,
        [ServiceHospitalId] int NOT NULL,
        [Code] nvarchar(32) NOT NULL,
        [Label] nvarchar(200) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_PrestationCatalogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PrestationCatalogs_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PrestationCatalogs_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE TABLE [AdmissionPrestations] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [PrestationCatalogId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_AdmissionPrestations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionPrestations_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AdmissionPrestations_PrestationCatalogs_PrestationCatalogId] FOREIGN KEY ([PrestationCatalogId]) REFERENCES [PrestationCatalogs] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE INDEX [IX_AdmissionPrestations_PatientAdmissionId] ON [AdmissionPrestations] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE INDEX [IX_AdmissionPrestations_PrestationCatalogId] ON [AdmissionPrestations] ([PrestationCatalogId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PrestationCatalogs_EtablissementId_Code] ON [PrestationCatalogs] ([EtablissementId], [Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    CREATE INDEX [IX_PrestationCatalogs_ServiceHospitalId] ON [PrestationCatalogs] ([ServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 2, N''ORL-CONS'', N''Consultation ORL'', 250.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 2, N''CARDIO-CONS'', N''Consultation Cardiologie'', 300.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 11, N''RADIO-RX'', N''Radiographie'', 400.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 10, N''LAB-AB'', N''Analyse biologique'', 150.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 2, N''MED-INJ'', N''Injection'', 80.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 11, N''RADIO-ECHO'', N''Échographie'', 500.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (1, 2, N''MED-HOSP-J'', N''Hospitalisation (journée)'', 1200.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 2, N''ORL-CONS'', N''Consultation ORL'', 250.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 2, N''CARDIO-CONS'', N''Consultation Cardiologie'', 300.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 11, N''RADIO-RX'', N''Radiographie'', 400.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 10, N''LAB-AB'', N''Analyse biologique'', 150.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 2, N''MED-INJ'', N''Injection'', 80.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 11, N''RADIO-ECHO'', N''Échographie'', 500.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (2, 2, N''MED-HOSP-J'', N''Hospitalisation (journée)'', 1200.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 2, N''ORL-CONS'', N''Consultation ORL'', 250.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 2, N''CARDIO-CONS'', N''Consultation Cardiologie'', 300.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 11, N''RADIO-RX'', N''Radiographie'', 400.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 10, N''LAB-AB'', N''Analyse biologique'', 150.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 2, N''MED-INJ'', N''Injection'', 80.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 11, N''RADIO-ECHO'', N''Échographie'', 500.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (3, 2, N''MED-HOSP-J'', N''Hospitalisation (journée)'', 1200.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 2, N''ORL-CONS'', N''Consultation ORL'', 250.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 2, N''CARDIO-CONS'', N''Consultation Cardiologie'', 300.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 11, N''RADIO-RX'', N''Radiographie'', 400.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 10, N''LAB-AB'', N''Analyse biologique'', 150.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 2, N''MED-INJ'', N''Injection'', 80.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 11, N''RADIO-ECHO'', N''Échographie'', 500.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] ON;
    EXEC(N'INSERT INTO [PrestationCatalogs] ([EtablissementId], [ServiceHospitalId], [Code], [Label], [UnitPrice], [IsActive])
    VALUES (4, 2, N''MED-HOSP-J'', N''Hospitalisation (journée)'', 1200.0, CAST(1 AS bit))');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EtablissementId', N'ServiceHospitalId', N'Code', N'Label', N'UnitPrice', N'IsActive') AND [object_id] = OBJECT_ID(N'[PrestationCatalogs]'))
        SET IDENTITY_INSERT [PrestationCatalogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506200646_PrestationCatalogAndAdmissionLines'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260506200646_PrestationCatalogAndAdmissionLines', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE TABLE [Factures] (
        [Id] int NOT NULL IDENTITY,
        [FactureNumber] nvarchar(40) NOT NULL,
        [PatientAdmissionId] int NOT NULL,
        [PatientId] int NOT NULL,
        [EtablissementId] int NOT NULL,
        [DateCreation] datetime2 NOT NULL,
        [TotalGlobal] decimal(18,2) NOT NULL,
        [TotalPatient] decimal(18,2) NOT NULL,
        [TotalOrganisme] decimal(18,2) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [GeneratedByUserId] int NOT NULL,
        [IsPrinted] bit NOT NULL,
        CONSTRAINT [PK_Factures] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Factures_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Factures_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Factures_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Factures_Users_GeneratedByUserId] FOREIGN KEY ([GeneratedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE TABLE [Encaissements] (
        [Id] int NOT NULL IDENTITY,
        [FactureId] int NOT NULL,
        [PatientAdmissionId] int NOT NULL,
        [PatientId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMethod] nvarchar(40) NOT NULL,
        [Date] datetime2 NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [Reference] nvarchar(120) NULL,
        [CreatedByUserId] int NOT NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Encaissements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Encaissements_Factures_FactureId] FOREIGN KEY ([FactureId]) REFERENCES [Factures] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Encaissements_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Encaissements_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Encaissements_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE TABLE [FactureLines] (
        [Id] int NOT NULL IDENTITY,
        [FactureId] int NOT NULL,
        [LineOrder] int NOT NULL,
        [Code] nvarchar(32) NOT NULL,
        [Label] nvarchar(200) NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_FactureLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FactureLines_Factures_FactureId] FOREIGN KEY ([FactureId]) REFERENCES [Factures] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Encaissements_CreatedByUserId] ON [Encaissements] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Encaissements_FactureId] ON [Encaissements] ([FactureId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Encaissements_PatientAdmissionId] ON [Encaissements] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Encaissements_PatientId] ON [Encaissements] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FactureLines_FactureId_LineOrder] ON [FactureLines] ([FactureId], [LineOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Factures_EtablissementId_FactureNumber] ON [Factures] ([EtablissementId], [FactureNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Factures_GeneratedByUserId] ON [Factures] ([GeneratedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Factures_PatientAdmissionId] ON [Factures] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    CREATE INDEX [IX_Factures_PatientId] ON [Factures] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260506202602_FactureAndEncaissement'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260506202602_FactureAndEncaissement', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    DELETE FROM UserModules;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 32;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 33;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 34;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 35;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 36;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 37;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 38;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 39;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    UPDATE [Modules] SET [Name] = CONCAT(N'_MIGR_', CAST([Id] AS nvarchar(10))), [Route] = CONCAT(N'/__migr/', CAST([Id] AS nvarchar(10))) WHERE [Id] BETWEEN 1 AND 9;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Tableau de bord'', [Route] = N''/menu''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Gestion de facturation'', [Route] = N''/mod/facturation''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Recouvrement'', [Route] = N''/mod/recouvrement''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Régie'', [Route] = N''/mod/regie''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Pharmacie'', [Route] = N''/mod/pharmacie''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Dossier de Consultation Médicale (DMC)'', [Route] = N''/mod/dossier-consultation''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Hospitalisation'', [Route] = N''/mod/hospitalisation''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Bloc opératoire'', [Route] = N''/mod/bloc-operatoire''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Gestion RDV'', [Route] = N''/mod/rdv''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    DELETE FROM [RoleModules] WHERE [Id] BETWEEN 10 AND 31;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] ON;
    EXEC(N'INSERT INTO [RoleModules] ([Id], [ModuleId], [RoleId])
    VALUES (10, 1, 1),
    (11, 2, 1),
    (12, 3, 1),
    (13, 4, 1),
    (14, 5, 1),
    (15, 6, 1),
    (16, 7, 1),
    (17, 8, 1),
    (18, 9, 1),
    (19, 6, 3),
    (20, 7, 3),
    (21, 9, 3),
    (22, 1, 4),
    (23, 5, 4),
    (24, 7, 4),
    (25, 1, 5),
    (26, 7, 5),
    (27, 5, 7),
    (28, 3, 7),
    (29, 2, 7),
    (30, 1, 2),
    (31, 2, 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510205840_OfficialHospitalModulesV9'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260510205840_OfficialHospitalModulesV9', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] ON;
    EXEC(N'INSERT INTO [Modules] ([Id], [Name], [Route])
    VALUES (10, N''Planification hospitalière'', N''/mod/planification''),
    (11, N''Urgences'', N''/mod/urgence'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 10, [RoleId] = 6
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 11, [RoleId] = 6
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 1
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 2
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 3
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 4
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 5
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 6
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 7
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 8, [RoleId] = 1
    WHERE [Id] = 19;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 9, [RoleId] = 1
    WHERE [Id] = 20;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 10, [RoleId] = 1
    WHERE [Id] = 21;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 11, [RoleId] = 1
    WHERE [Id] = 22;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 6, [RoleId] = 3
    WHERE [Id] = 23;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [RoleId] = 3
    WHERE [Id] = 24;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 9, [RoleId] = 3
    WHERE [Id] = 25;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 10, [RoleId] = 3
    WHERE [Id] = 26;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 11, [RoleId] = 3
    WHERE [Id] = 27;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 1, [RoleId] = 4
    WHERE [Id] = 28;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 5, [RoleId] = 4
    WHERE [Id] = 29;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 7, [RoleId] = 4
    WHERE [Id] = 30;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    EXEC(N'UPDATE [RoleModules] SET [ModuleId] = 10, [RoleId] = 4
    WHERE [Id] = 31;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] ON;
    EXEC(N'INSERT INTO [RoleModules] ([Id], [ModuleId], [RoleId])
    VALUES (32, 1, 5),
    (33, 7, 5),
    (35, 5, 7),
    (36, 3, 7),
    (37, 2, 7),
    (38, 1, 2),
    (39, 2, 2),
    (34, 11, 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510214628_OfficialModulesPlanificationUrgenceV10'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260510214628_OfficialModulesPlanificationUrgenceV10', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    DELETE FROM UserModules WHERE ModuleId = 10;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 37;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 38;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    EXEC(N'DELETE FROM [RoleModules]
    WHERE [Id] = 39;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    DELETE FROM [RoleModules] WHERE [Id] BETWEEN 10 AND 36;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] ON;
    EXEC(N'INSERT INTO [RoleModules] ([Id], [ModuleId], [RoleId])
    VALUES (10, 11, 6),
    (11, 1, 1),
    (12, 2, 1),
    (13, 3, 1),
    (14, 4, 1),
    (15, 5, 1),
    (16, 6, 1),
    (17, 7, 1),
    (18, 8, 1),
    (19, 9, 1),
    (20, 11, 1),
    (21, 6, 3),
    (22, 7, 3),
    (23, 9, 3),
    (24, 11, 3),
    (25, 1, 4),
    (26, 5, 4),
    (27, 7, 4),
    (28, 9, 4),
    (29, 1, 5),
    (30, 7, 5),
    (31, 11, 5),
    (32, 5, 7),
    (33, 3, 7),
    (34, 2, 7),
    (35, 1, 2),
    (36, 2, 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ModuleId', N'RoleId') AND [object_id] = OBJECT_ID(N'[RoleModules]'))
        SET IDENTITY_INSERT [RoleModules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260510220129_RemovePlanificationModuleUnifiedRdv'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260510220129_RemovePlanificationModuleUnifiedRdv', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [RequestedExams] ADD [Result] nvarchar(2000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [RequestedExams] ADD [ResultUpdatedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [RequestedExams] ADD [Status] nvarchar(40) NOT NULL DEFAULT N'Demandé';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [PrescriptionItems] ADD [Frequency] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [Patients] ADD [CurrentTreatments] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [Patients] ADD [SurgicalHistory] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ConsultationStatus] nvarchar(40) NOT NULL DEFAULT N'En attente';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [Consultations] ADD [DiagnosticSeverity] nvarchar(40) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    ALTER TABLE [Consultations] ADD [Symptoms] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    CREATE TABLE [SpecialistOpinionRequests] (
        [Id] int NOT NULL IDENTITY,
        [ConsultationId] int NOT NULL,
        [RequestedServiceHospitalId] int NULL,
        [RequestedDoctorId] int NULL,
        [Reason] nvarchar(500) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [Response] nvarchar(2000) NULL,
        [RequestedAtUtc] datetime2 NOT NULL,
        [RespondedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_SpecialistOpinionRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SpecialistOpinionRequests_Consultations_ConsultationId] FOREIGN KEY ([ConsultationId]) REFERENCES [Consultations] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SpecialistOpinionRequests_Doctors_RequestedDoctorId] FOREIGN KEY ([RequestedDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SpecialistOpinionRequests_ServiceHospitals_RequestedServiceHospitalId] FOREIGN KEY ([RequestedServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    CREATE INDEX [IX_SpecialistOpinionRequests_ConsultationId] ON [SpecialistOpinionRequests] ([ConsultationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    CREATE INDEX [IX_SpecialistOpinionRequests_RequestedDoctorId] ON [SpecialistOpinionRequests] ([RequestedDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    CREATE INDEX [IX_SpecialistOpinionRequests_RequestedServiceHospitalId] ON [SpecialistOpinionRequests] ([RequestedServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260512032622_EnovaConsultationWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260512032622_EnovaConsultationWorkflow', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    ALTER TABLE [Patients] ADD [BloodGroup] nvarchar(20) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    ALTER TABLE [Patients] ADD [HeightCm] decimal(9,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    ALTER TABLE [Patients] ADD [WeightKg] decimal(9,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalStays] (
        [Id] int NOT NULL IDENTITY,
        [EtablissementId] int NOT NULL,
        [PatientId] int NOT NULL,
        [PatientAdmissionId] int NOT NULL,
        [ServiceHospitalId] int NOT NULL,
        [HospitalUnitId] int NOT NULL,
        [RoomCode] nvarchar(40) NOT NULL,
        [BedCode] nvarchar(40) NOT NULL,
        [HospitalizationType] nvarchar(60) NOT NULL,
        [Motif] nvarchar(500) NOT NULL,
        [EntryDateUtc] datetime2 NOT NULL,
        [ExpectedDischargeDateUtc] datetime2 NULL,
        [ActualDischargeDateUtc] datetime2 NULL,
        [Status] nvarchar(40) NOT NULL,
        [TreatingDoctorId] int NULL,
        [CreatedByUserId] int NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_HospitalStays] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalStays_Doctors_TreatingDoctorId] FOREIGN KEY ([TreatingDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_HospitalUnits_HospitalUnitId] FOREIGN KEY ([HospitalUnitId]) REFERENCES [HospitalUnits] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_ServiceHospitals_ServiceHospitalId] FOREIGN KEY ([ServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStays_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalBiologyOrders] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [AuthorDoctorId] int NOT NULL,
        [AnalysisType] nvarchar(80) NOT NULL,
        [Priority] nvarchar(40) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [Notes] nvarchar(2000) NULL,
        [ResultText] nvarchar(4000) NULL,
        [OrderedAtUtc] datetime2 NOT NULL,
        [ResultAtUtc] datetime2 NULL,
        CONSTRAINT [PK_HospitalBiologyOrders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalBiologyOrders_Doctors_AuthorDoctorId] FOREIGN KEY ([AuthorDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalBiologyOrders_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalDischargeSummaries] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [AuthorDoctorId] int NOT NULL,
        [ClinicalSummary] nvarchar(4000) NULL,
        [Diagnosis] nvarchar(2000) NULL,
        [Interventions] nvarchar(4000) NULL,
        [DischargePrescription] nvarchar(4000) NULL,
        [Recommendations] nvarchar(2000) NULL,
        [Orientation] nvarchar(500) NULL,
        [FollowUpAppointment] nvarchar(500) NULL,
        [Status] nvarchar(40) NOT NULL,
        [ValidatedAtUtc] datetime2 NULL,
        [ValidatedByDoctorId] int NULL,
        [UpdatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_HospitalDischargeSummaries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalDischargeSummaries_Doctors_AuthorDoctorId] FOREIGN KEY ([AuthorDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalDischargeSummaries_Doctors_ValidatedByDoctorId] FOREIGN KEY ([ValidatedByDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalDischargeSummaries_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalObservations] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [AuthorUserId] int NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [Text] nvarchar(4000) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_HospitalObservations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalObservations_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_HospitalObservations_Users_AuthorUserId] FOREIGN KEY ([AuthorUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalPrescriptions] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [AuthorDoctorId] int NOT NULL,
        [Section] nvarchar(40) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [ValidatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_HospitalPrescriptions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalPrescriptions_Doctors_AuthorDoctorId] FOREIGN KEY ([AuthorDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalPrescriptions_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalStayMovements] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [MovementType] nvarchar(60) NOT NULL,
        [FromRoomCode] nvarchar(40) NULL,
        [FromBedCode] nvarchar(40) NULL,
        [ToRoomCode] nvarchar(40) NULL,
        [ToBedCode] nvarchar(40) NULL,
        [FromServiceHospitalId] int NULL,
        [ToServiceHospitalId] int NULL,
        [OccurredAtUtc] datetime2 NOT NULL,
        [PerformedByUserId] int NOT NULL,
        [Notes] nvarchar(2000) NULL,
        CONSTRAINT [PK_HospitalStayMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalStayMovements_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_HospitalStayMovements_ServiceHospitals_FromServiceHospitalId] FOREIGN KEY ([FromServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStayMovements_ServiceHospitals_ToServiceHospitalId] FOREIGN KEY ([ToServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalStayMovements_Users_PerformedByUserId] FOREIGN KEY ([PerformedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalTransfusions] (
        [Id] int NOT NULL IDENTITY,
        [HospitalStayId] int NOT NULL,
        [AuthorDoctorId] int NOT NULL,
        [ProductType] nvarchar(80) NOT NULL,
        [PatientBloodGroup] nvarchar(20) NULL,
        [PerformedAtUtc] datetime2 NOT NULL,
        [Incidents] nvarchar(2000) NULL,
        [Notes] nvarchar(2000) NULL,
        CONSTRAINT [PK_HospitalTransfusions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalTransfusions_Doctors_AuthorDoctorId] FOREIGN KEY ([AuthorDoctorId]) REFERENCES [Doctors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HospitalTransfusions_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE TABLE [HospitalPrescriptionLines] (
        [Id] int NOT NULL IDENTITY,
        [HospitalPrescriptionId] int NOT NULL,
        [DrugName] nvarchar(200) NOT NULL,
        [Dosage] nvarchar(120) NULL,
        [Route] nvarchar(80) NULL,
        [Frequency] nvarchar(120) NULL,
        [Duration] nvarchar(120) NULL,
        [Notes] nvarchar(1000) NULL,
        CONSTRAINT [PK_HospitalPrescriptionLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HospitalPrescriptionLines_HospitalPrescriptions_HospitalPrescriptionId] FOREIGN KEY ([HospitalPrescriptionId]) REFERENCES [HospitalPrescriptions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    UPDATE [Modules] SET [Route] = N'/mod/hospitalisations' WHERE [Id] = 7;

    SET IDENTITY_INSERT [Modules] ON;

    MERGE [Modules] AS t
    USING (VALUES
        (12, N'Gestion des patients', N'/patients'),
        (13, N'Admissions', N'/mod/admissions'),
        (14, N'Bilans', N'/mod/bilans'),
        (15, N'Ordonnances', N'/mod/ordonnances'),
        (16, N'Avis spécialisés', N'/mod/avis-specialises'),
        (17, N'Dossier anesthésie', N'/mod/dossier-anesthesie'),
        (18, N'Comptes rendus opératoires', N'/mod/comptes-rendus-operatoires')
    ) AS s([Id], [Name], [Route]) ON t.[Id] = s.[Id]
    WHEN MATCHED THEN UPDATE SET [Name] = s.[Name], [Route] = s.[Route]
    WHEN NOT MATCHED BY TARGET AND NOT EXISTS (SELECT 1 FROM [Modules] x WHERE x.[Name] = s.[Name])
        THEN INSERT ([Id], [Name], [Route]) VALUES (s.[Id], s.[Name], s.[Route]);

    SET IDENTITY_INSERT [Modules] OFF;

    DELETE FROM [RoleModules] WHERE [Id] BETWEEN 11 AND 56;

    SET IDENTITY_INSERT [RoleModules] ON;

    INSERT INTO [RoleModules] ([Id], [ModuleId], [RoleId]) VALUES
    (11, 12, 6), (12, 13, 6), (13, 14, 6), (14, 15, 6), (15, 16, 6), (16, 17, 6), (17, 18, 6),
    (18, 1, 1), (19, 2, 1), (20, 3, 1), (21, 4, 1), (22, 5, 1), (23, 6, 1), (24, 7, 1), (25, 8, 1), (26, 9, 1), (27, 11, 1),
    (28, 12, 1), (29, 13, 1), (30, 14, 1), (31, 15, 1), (32, 16, 1), (33, 17, 1), (34, 18, 1),
    (35, 1, 3), (36, 6, 3), (37, 7, 3), (38, 12, 3), (39, 14, 3), (40, 15, 3), (41, 16, 3), (42, 17, 3), (43, 18, 3),
    (44, 1, 4), (45, 5, 4), (46, 7, 4), (47, 9, 4), (48, 1, 5), (49, 7, 5), (50, 11, 5), (51, 5, 7), (52, 3, 7), (53, 2, 7), (54, 1, 2), (55, 12, 2), (56, 13, 2);

    SET IDENTITY_INSERT [RoleModules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalBiologyOrders_AuthorDoctorId] ON [HospitalBiologyOrders] ([AuthorDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalBiologyOrders_HospitalStayId] ON [HospitalBiologyOrders] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalDischargeSummaries_AuthorDoctorId] ON [HospitalDischargeSummaries] ([AuthorDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE UNIQUE INDEX [IX_HospitalDischargeSummaries_HospitalStayId] ON [HospitalDischargeSummaries] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalDischargeSummaries_ValidatedByDoctorId] ON [HospitalDischargeSummaries] ([ValidatedByDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalObservations_AuthorUserId] ON [HospitalObservations] ([AuthorUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalObservations_HospitalStayId] ON [HospitalObservations] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalPrescriptionLines_HospitalPrescriptionId] ON [HospitalPrescriptionLines] ([HospitalPrescriptionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalPrescriptions_AuthorDoctorId] ON [HospitalPrescriptions] ([AuthorDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalPrescriptions_HospitalStayId] ON [HospitalPrescriptions] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStayMovements_FromServiceHospitalId] ON [HospitalStayMovements] ([FromServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStayMovements_HospitalStayId] ON [HospitalStayMovements] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStayMovements_PerformedByUserId] ON [HospitalStayMovements] ([PerformedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStayMovements_ToServiceHospitalId] ON [HospitalStayMovements] ([ToServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_CreatedByUserId] ON [HospitalStays] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HospitalStays_EtablissementId_RoomCode_BedCode] ON [HospitalStays] ([EtablissementId], [RoomCode], [BedCode]) WHERE [Status] = N''Active''');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_HospitalUnitId] ON [HospitalStays] ([HospitalUnitId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_PatientAdmissionId_Status] ON [HospitalStays] ([PatientAdmissionId], [Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_PatientId] ON [HospitalStays] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_ServiceHospitalId] ON [HospitalStays] ([ServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalStays_TreatingDoctorId] ON [HospitalStays] ([TreatingDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalTransfusions_AuthorDoctorId] ON [HospitalTransfusions] ([AuthorDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    CREATE INDEX [IX_HospitalTransfusions_HospitalStayId] ON [HospitalTransfusions] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515014752_HospitalisationModelSync'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260515014752_HospitalisationModelSync', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$s0zjk4E7c/rqoLE7Udij4YgOn/Xzf6+8BPYPRytDQz4=''
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [PasswordHash] = N''PBKDF2$100000$/XBkMIk86y3cNV1/25lstA==$WZi6mXsANkCyOt9nsO1fxBS8J6dtTIfpy5f2ZVsvFYQ=''
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515163238_RepairAuthCredentialsAdmin123'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260515163238_RepairAuthCredentialsAdmin123', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Régie''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''SAA''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Recouvrement''
    WHERE [Id] = 38;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''RDV''
    WHERE [Id] = 39;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    EXEC(N'UPDATE [HospitalUnits] SET [Name] = N''Accueil (archivé)''
    WHERE [Id] = 40;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515170519_SaaServiceUnitsCanonicalSeed'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260515170519_SaaServiceUnitsCanonicalSeed', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    DELETE FROM UserModules WHERE ModuleId IN (12, 13, 14, 15, 16, 17, 18);
    DELETE FROM RoleModules;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 14;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 15;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 16;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 17;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'DELETE FROM [Modules]
    WHERE [Id] = 18;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Tableau de bord BI''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Gestion de Facturation''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Dossier de Consultation''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Bloc Opératoire''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Planification Hospitalière (Gestion RDV)''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    EXEC(N'UPDATE [Modules] SET [Name] = N''Urgence''
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260515172928_OfficialModulesCatalogSync'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260515172928_OfficialModulesCatalogSync', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [DatePriseEnCharge] date NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [MontantPecAccorde] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [MontantPecDemande] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ReferencePecExterne] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [TauxPecComplementaire] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Encaissements]') AND [c].[name] = N'FactureId');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Encaissements] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [Encaissements] ALTER COLUMN [FactureId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [CashRegister] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [CollectionType] nvarchar(40) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [ReceiptNumber] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [Rubrique] nvarchar(40) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionAdvances] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [PatientId] int NOT NULL,
        [EtablissementId] int NOT NULL,
        [AdvanceNumber] nvarchar(32) NOT NULL,
        [TypeAdvance] nvarchar(40) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Bank] nvarchar(120) NULL,
        [BankNumber] nvarchar(60) NULL,
        [ChequeNumber] nvarchar(60) NULL,
        [Status] nvarchar(40) NOT NULL,
        [FactureId] int NULL,
        [EncaissementId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedByUserId] int NOT NULL,
        CONSTRAINT [PK_AdmissionAdvances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionAdvances_Encaissements_EncaissementId] FOREIGN KEY ([EncaissementId]) REFERENCES [Encaissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AdmissionAdvances_Factures_FactureId] FOREIGN KEY ([FactureId]) REFERENCES [Factures] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AdmissionAdvances_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AdmissionAdvances_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AdmissionAdvances_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionCompanions] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [Relationship] nvarchar(80) NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [IdNumber] nvarchar(40) NULL,
        [Phone1] nvarchar(40) NULL,
        [Address] nvarchar(500) NULL,
        [Comment] nvarchar(500) NULL,
        CONSTRAINT [PK_AdmissionCompanions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionCompanions_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionDiagnostics] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [Kind] nvarchar(20) NOT NULL,
        [Label] nvarchar(300) NOT NULL,
        CONSTRAINT [PK_AdmissionDiagnostics] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionDiagnostics_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionDocuments] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [FileName] nvarchar(260) NULL,
        [Comment] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AdmissionDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionDocuments_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionMovements] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [Label] nvarchar(200) NOT NULL,
        [EntryDate] datetime2 NULL,
        [ExitDate] datetime2 NULL,
        [MovementType] nvarchar(80) NULL,
        [StayType] nvarchar(120) NULL,
        [RoomType] nvarchar(120) NULL,
        [ServiceName] nvarchar(120) NULL,
        [UnitName] nvarchar(120) NULL,
        CONSTRAINT [PK_AdmissionMovements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionMovements_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionPharmacyLines] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [Code] nvarchar(40) NULL,
        [Label] nvarchar(200) NOT NULL,
        [Family] nvarchar(80) NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [PecPercent] decimal(18,2) NOT NULL,
        [PartPatient] decimal(18,2) NOT NULL,
        [PartOrganisme] decimal(18,2) NOT NULL,
        [DispenseDate] datetime2 NULL,
        [IsInvoiced] bit NOT NULL,
        CONSTRAINT [PK_AdmissionPharmacyLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionPharmacyLines_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionRefunds] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [TypeRefund] nvarchar(80) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Description] nvarchar(500) NULL,
        [Status] nvarchar(40) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedByUserId] int NOT NULL,
        CONSTRAINT [PK_AdmissionRefunds] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionRefunds_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE TABLE [AdmissionStayLines] (
        [Id] int NOT NULL IDENTITY,
        [PatientAdmissionId] int NOT NULL,
        [AdmissionMovementId] int NULL,
        [Label] nvarchar(200) NOT NULL,
        [Duration] int NOT NULL,
        [Tariff] decimal(18,2) NOT NULL,
        [Total] decimal(18,2) NOT NULL,
        [PecPercent] decimal(18,2) NOT NULL,
        [PecComplementPercent] decimal(18,2) NOT NULL,
        [PartPatient] decimal(18,2) NOT NULL,
        [PartOrganisme] decimal(18,2) NOT NULL,
        [PartOrganismeComplementaire] decimal(18,2) NOT NULL,
        [StayType] nvarchar(120) NULL,
        [RoomType] nvarchar(120) NULL,
        [ServiceName] nvarchar(120) NULL,
        [UnitName] nvarchar(120) NULL,
        [IsInvoiced] bit NOT NULL,
        CONSTRAINT [PK_AdmissionStayLines] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdmissionStayLines_AdmissionMovements_AdmissionMovementId] FOREIGN KEY ([AdmissionMovementId]) REFERENCES [AdmissionMovements] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionAdvances_CreatedByUserId] ON [AdmissionAdvances] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionAdvances_EncaissementId] ON [AdmissionAdvances] ([EncaissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AdmissionAdvances_EtablissementId_AdvanceNumber] ON [AdmissionAdvances] ([EtablissementId], [AdvanceNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionAdvances_FactureId] ON [AdmissionAdvances] ([FactureId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionAdvances_PatientAdmissionId] ON [AdmissionAdvances] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionAdvances_PatientId] ON [AdmissionAdvances] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionCompanions_PatientAdmissionId] ON [AdmissionCompanions] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionDiagnostics_PatientAdmissionId] ON [AdmissionDiagnostics] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionDocuments_PatientAdmissionId] ON [AdmissionDocuments] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionMovements_PatientAdmissionId] ON [AdmissionMovements] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionPharmacyLines_PatientAdmissionId] ON [AdmissionPharmacyLines] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionRefunds_PatientAdmissionId] ON [AdmissionRefunds] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionStayLines_AdmissionMovementId] ON [AdmissionStayLines] ([AdmissionMovementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    CREATE INDEX [IX_AdmissionStayLines_PatientAdmissionId] ON [AdmissionStayLines] ([PatientAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260518183957_FacturationEnovaSchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260518183957_FacturationEnovaSchema', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519144425_AdmissionForfaitHospitalisation'
)
BEGIN
    ALTER TABLE [AdmissionAdvances] DROP CONSTRAINT [FK_AdmissionAdvances_Users_CreatedByUserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519144425_AdmissionForfaitHospitalisation'
)
BEGIN
    ALTER TABLE [AdmissionStayLines] DROP CONSTRAINT [FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519144425_AdmissionForfaitHospitalisation'
)
BEGIN
    ALTER TABLE [AdmissionAdvances] ADD CONSTRAINT [FK_AdmissionAdvances_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519144425_AdmissionForfaitHospitalisation'
)
BEGIN
    ALTER TABLE [AdmissionStayLines] ADD CONSTRAINT [FK_AdmissionStayLines_PatientAdmissions_PatientAdmissionId] FOREIGN KEY ([PatientAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519144425_AdmissionForfaitHospitalisation'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260519144425_AdmissionForfaitHospitalisation', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ForfaitApplied] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ForfaitAppliedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [CreatedByUserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    CREATE INDEX [IX_PatientAdmissions_CreatedByUserId] ON [PatientAdmissions] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD CONSTRAINT [FK_PatientAdmissions_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519145208_AdmissionCreatedByOperator'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260519145208_AdmissionCreatedByOperator', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE TABLE [Vehicles] (
        [Id] int NOT NULL IDENTITY,
        [EtablissementId] int NOT NULL,
        [Matricule] nvarchar(20) NOT NULL,
        [Type] nvarchar(40) NOT NULL,
        [Brand] nvarchar(60) NOT NULL,
        [Model] nvarchar(60) NOT NULL,
        [Year] int NOT NULL DEFAULT 2020,
        [Kilometrage] int NOT NULL DEFAULT 0,
        [Status] nvarchar(40) NOT NULL,
        [FuelType] nvarchar(30) NOT NULL,
        [LastMaintenanceDate] date NULL,
        [InsuranceExpiration] date NULL,
        [TechnicalVisitExpiration] date NULL,
        [Notes] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Vehicles_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE TABLE [FuelLogs] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [Quantity] decimal(18,2) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Station] nvarchar(120) NOT NULL,
        [DriverName] nvarchar(120) NOT NULL,
        [Date] datetime2 NOT NULL,
        [Kilometrage] int NOT NULL,
        CONSTRAINT [PK_FuelLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FuelLogs_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE TABLE [VehicleMaintenances] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [MaintenanceType] nvarchar(80) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [Cost] decimal(18,2) NOT NULL,
        [MaintenanceDate] date NOT NULL,
        [NextMaintenanceDate] date NULL,
        [ProviderName] nvarchar(120) NULL,
        [Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_VehicleMaintenances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VehicleMaintenances_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE TABLE [VehicleMissions] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [DriverName] nvarchar(120) NOT NULL,
        [PatientName] nvarchar(160) NULL,
        [Destination] nvarchar(200) NOT NULL,
        [DepartureDate] datetime2 NOT NULL,
        [ReturnDate] datetime2 NULL,
        [DepartureKm] int NOT NULL,
        [ReturnKm] int NULL,
        [Priority] nvarchar(20) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(2000) NULL,
        CONSTRAINT [PK_VehicleMissions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VehicleMissions_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] ON;
    EXEC(N'INSERT INTO [Modules] ([Id], [Name], [Route])
    VALUES (12, N''Parc Automobile'', N''/mod/park-auto'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Route') AND [object_id] = OBJECT_ID(N'[Modules]'))
        SET IDENTITY_INSERT [Modules] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Brand', N'CreatedAt', N'EtablissementId', N'FuelType', N'InsuranceExpiration', N'Kilometrage', N'LastMaintenanceDate', N'Matricule', N'Model', N'Notes', N'Status', N'TechnicalVisitExpiration', N'Type', N'Year') AND [object_id] = OBJECT_ID(N'[Vehicles]'))
        SET IDENTITY_INSERT [Vehicles] ON;
    EXEC(N'INSERT INTO [Vehicles] ([Id], [Brand], [CreatedAt], [EtablissementId], [FuelType], [InsuranceExpiration], [Kilometrage], [LastMaintenanceDate], [Matricule], [Model], [Notes], [Status], [TechnicalVisitExpiration], [Type], [Year])
    VALUES (1, N''Mercedes'', ''2026-01-01T00:00:00.0000000Z'', 1, N''Diesel'', ''2026-09-19'', 45200, ''2026-03-19'', N''A-102'', N''Sprinter Ambulance'', N''Ambulance SMUR — équipement complet'', N''Disponible'', ''2026-07-19'', N''Ambulance'', 2022),
    (2, N''Renault'', ''2026-01-01T00:00:00.0000000Z'', 1, N''Diesel'', ''2026-06-08'', 78500, ''2026-01-19'', N''ADM-4587'', N''Master'', NULL, N''Disponible'', ''2026-11-19'', N''Administratif'', 2021),
    (3, N''Ford'', ''2026-01-01T00:00:00.0000000Z'', 1, N''Diesel'', ''2027-01-19'', 112300, ''2026-05-14'', N''UT-3310'', N''Transit'', NULL, N''Maintenance'', ''2026-08-19'', N''Utilitaire'', 2020),
    (4, N''Dacia'', ''2026-01-01T00:00:00.0000000Z'', 1, N''Essence'', ''2027-03-19'', 22100, ''2026-04-19'', N''ADM-9021'', N''Duster'', NULL, N''En mission'', ''2026-06-03'', N''Administratif'', 2023)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Brand', N'CreatedAt', N'EtablissementId', N'FuelType', N'InsuranceExpiration', N'Kilometrage', N'LastMaintenanceDate', N'Matricule', N'Model', N'Notes', N'Status', N'TechnicalVisitExpiration', N'Type', N'Year') AND [object_id] = OBJECT_ID(N'[Vehicles]'))
        SET IDENTITY_INSERT [Vehicles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Date', N'DriverName', N'Kilometrage', N'Price', N'Quantity', N'Station', N'VehicleId') AND [object_id] = OBJECT_ID(N'[FuelLogs]'))
        SET IDENTITY_INSERT [FuelLogs] ON;
    EXEC(N'INSERT INTO [FuelLogs] ([Id], [Date], [DriverName], [Kilometrage], [Price], [Quantity], [Station], [VehicleId])
    VALUES (1, ''2026-05-10T09:15:00.0000000Z'', N''EL IDRISSI Youssef'', 44500, 1040.0, 65.0, N''Afriquia Oujda Centre'', 1),
    (2, ''2026-05-12T11:00:00.0000000Z'', N''CHAKIR Nadia'', 78000, 768.0, 48.0, N''Shell Oujda'', 2),
    (3, ''2026-05-18T07:45:00.0000000Z'', N''BENRKIA ABDERRAHMANE'', 21950, 672.0, 42.0, N''Total Energies'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Date', N'DriverName', N'Kilometrage', N'Price', N'Quantity', N'Station', N'VehicleId') AND [object_id] = OBJECT_ID(N'[FuelLogs]'))
        SET IDENTITY_INSERT [FuelLogs] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cost', N'Description', N'MaintenanceDate', N'MaintenanceType', N'NextMaintenanceDate', N'ProviderName', N'Status', N'VehicleId') AND [object_id] = OBJECT_ID(N'[VehicleMaintenances]'))
        SET IDENTITY_INSERT [VehicleMaintenances] ON;
    EXEC(N'INSERT INTO [VehicleMaintenances] ([Id], [Cost], [Description], [MaintenanceDate], [MaintenanceType], [NextMaintenanceDate], [ProviderName], [Status], [VehicleId])
    VALUES (1, 4200.0, N''Vidange, filtres, freins'', ''2026-05-14'', N''Révision générale'', ''2026-11-19'', N''Garage HP Oujda'', N''Terminée'', 3),
    (2, 850.0, N''Visite technique annuelle'', ''2026-06-19'', N''Contrôle technique'', NULL, N''Centre agréé Oujda'', N''Planifiée'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Cost', N'Description', N'MaintenanceDate', N'MaintenanceType', N'NextMaintenanceDate', N'ProviderName', N'Status', N'VehicleId') AND [object_id] = OBJECT_ID(N'[VehicleMaintenances]'))
        SET IDENTITY_INSERT [VehicleMaintenances] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DepartureDate', N'DepartureKm', N'Destination', N'DriverName', N'Notes', N'PatientName', N'Priority', N'ReturnDate', N'ReturnKm', N'Status', N'VehicleId') AND [object_id] = OBJECT_ID(N'[VehicleMissions]'))
        SET IDENTITY_INSERT [VehicleMissions] ON;
    EXEC(N'INSERT INTO [VehicleMissions] ([Id], [DepartureDate], [DepartureKm], [Destination], [DriverName], [Notes], [PatientName], [Priority], [ReturnDate], [ReturnKm], [Status], [VehicleId])
    VALUES (1, ''2026-05-18T08:30:00.0000000Z'', 22000, N''CHU Tanger — transfert'', N''BENRKIA ABDERRAHMANE'', N''Transfert inter-établissement'', N''ALAMI Fatima'', N''Urgente'', NULL, NULL, N''En cours'', 4),
    (2, ''2026-05-17T14:00:00.0000000Z'', 44800, N''Laboratoire ville — prélèvement'', N''EL IDRISSI Youssef'', NULL, N''BENALI Ahmed'', N''Normale'', ''2026-05-17T16:20:00.0000000Z'', 45120, N''Terminée'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DepartureDate', N'DepartureKm', N'Destination', N'DriverName', N'Notes', N'PatientName', N'Priority', N'ReturnDate', N'ReturnKm', N'Status', N'VehicleId') AND [object_id] = OBJECT_ID(N'[VehicleMissions]'))
        SET IDENTITY_INSERT [VehicleMissions] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE INDEX [IX_FuelLogs_VehicleId] ON [FuelLogs] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE INDEX [IX_VehicleMaintenances_VehicleId] ON [VehicleMaintenances] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE INDEX [IX_VehicleMissions_VehicleId] ON [VehicleMissions] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Vehicles_EtablissementId_Matricule] ON [Vehicles] ([EtablissementId], [Matricule]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519181354_ParkAutoModule'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260519181354_ParkAutoModule', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [BankName] nvarchar(80) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [Observation] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [TransferId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    CREATE TABLE [EncaissementTransfers] (
        [Id] int NOT NULL IDENTITY,
        [EtablissementId] int NOT NULL,
        [TransferDateUtc] datetime2 NOT NULL,
        [CreatedByUserId] int NOT NULL,
        [ReceivedByUserId] int NULL,
        [ReceivedAtUtc] datetime2 NULL,
        [CashRegisterFrom] nvarchar(120) NOT NULL,
        [CashRegisterTo] nvarchar(120) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [AmountCash] decimal(18,2) NOT NULL,
        [AmountCheque] decimal(18,2) NOT NULL,
        [AmountTpe] decimal(18,2) NOT NULL,
        [AmountVirement] decimal(18,2) NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_EncaissementTransfers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EncaissementTransfers_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EncaissementTransfers_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EncaissementTransfers_Users_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    CREATE INDEX [IX_Encaissements_TransferId] ON [Encaissements] ([TransferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    CREATE INDEX [IX_EncaissementTransfers_CreatedByUserId] ON [EncaissementTransfers] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    CREATE INDEX [IX_EncaissementTransfers_EtablissementId] ON [EncaissementTransfers] ([EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    CREATE INDEX [IX_EncaissementTransfers_ReceivedByUserId] ON [EncaissementTransfers] ([ReceivedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    ALTER TABLE [Encaissements] ADD CONSTRAINT [FK_Encaissements_EncaissementTransfers_TransferId] FOREIGN KEY ([TransferId]) REFERENCES [EncaissementTransfers] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520003934_RegieEncaissementTransfers'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260520003934_RegieEncaissementTransfers', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [Encaissements] ADD [VersementId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [AdmissionRefunds] ADD [CashRegister] nvarchar(120) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [AdmissionRefunds] ADD [ProcessedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [AdmissionRefunds] ADD [RefundNumber] nvarchar(40) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    CREATE TABLE [RegieVersements] (
        [Id] int NOT NULL IDENTITY,
        [EtablissementId] int NOT NULL,
        [PaymentDateUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedByUserId] int NOT NULL,
        [AmountCash] decimal(18,2) NOT NULL,
        [AmountCheque] decimal(18,2) NOT NULL,
        [AmountTpe] decimal(18,2) NOT NULL,
        [AmountVirement] decimal(18,2) NOT NULL,
        [Status] nvarchar(40) NOT NULL,
        [ReceiptNumber] nvarchar(80) NULL,
        [BankName] nvarchar(120) NULL,
        [BankAccount] nvarchar(120) NULL,
        [AttachmentFileName] nvarchar(260) NULL,
        CONSTRAINT [PK_RegieVersements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RegieVersements_Etablissements_EtablissementId] FOREIGN KEY ([EtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RegieVersements_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    CREATE INDEX [IX_Encaissements_VersementId] ON [Encaissements] ([VersementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    CREATE INDEX [IX_AdmissionRefunds_CreatedByUserId] ON [AdmissionRefunds] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    CREATE INDEX [IX_RegieVersements_CreatedByUserId] ON [RegieVersements] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    CREATE INDEX [IX_RegieVersements_EtablissementId] ON [RegieVersements] ([EtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [AdmissionRefunds] ADD CONSTRAINT [FK_AdmissionRefunds_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    ALTER TABLE [Encaissements] ADD CONSTRAINT [FK_Encaissements_RegieVersements_VersementId] FOREIGN KEY ([VersementId]) REFERENCES [RegieVersements] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260520005703_RegieRemboursementsVersements'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260520005703_RegieRemboursementsVersements', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD [HospitalStayId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    EXEC(N'UPDATE [VehicleMissions] SET [HospitalStayId] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    EXEC(N'UPDATE [VehicleMissions] SET [HospitalStayId] = NULL
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    CREATE INDEX [IX_VehicleMissions_HospitalStayId] ON [VehicleMissions] ([HospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_HospitalStays_HospitalStayId] FOREIGN KEY ([HospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260522040445_VehicleMissionHospitalStayLink'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260522040445_VehicleMissionHospitalStayLink', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD [DestinationEtablissementId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD [OriginEtablissementId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD [PatientId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD [TransferReason] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AdmissionStayLines]') AND [c].[name] = N'PecPercent');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AdmissionStayLines] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [AdmissionStayLines] ALTER COLUMN [PecPercent] decimal(5,2) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AdmissionStayLines]') AND [c].[name] = N'PecComplementPercent');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [AdmissionStayLines] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [AdmissionStayLines] ALTER COLUMN [PecComplementPercent] decimal(5,2) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AdmissionPharmacyLines]') AND [c].[name] = N'PecPercent');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [AdmissionPharmacyLines] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [AdmissionPharmacyLines] ALTER COLUMN [PecPercent] decimal(5,2) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE TABLE [PatientInterEtabTransfers] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [OriginEtablissementId] int NOT NULL,
        [DestinationEtablissementId] int NOT NULL,
        [OriginAdmissionId] int NULL,
        [OriginHospitalStayId] int NULL,
        [DestinationAdmissionId] int NULL,
        [VehicleMissionId] int NULL,
        [Reason] nvarchar(500) NOT NULL,
        [ClinicalSummary] nvarchar(2000) NULL,
        [Status] nvarchar(40) NOT NULL,
        [InitiatedAtUtc] datetime2 NOT NULL,
        [InitiatedByUserId] int NULL,
        [ReceivedAtUtc] datetime2 NULL,
        [ReceivedByUserId] int NULL,
        [SimulationMarker] nvarchar(80) NULL,
        CONSTRAINT [PK_PatientInterEtabTransfers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_Etablissements_DestinationEtablissementId] FOREIGN KEY ([DestinationEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientInterEtabTransfers_Etablissements_OriginEtablissementId] FOREIGN KEY ([OriginEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientInterEtabTransfers_HospitalStays_OriginHospitalStayId] FOREIGN KEY ([OriginHospitalStayId]) REFERENCES [HospitalStays] ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_PatientAdmissions_DestinationAdmissionId] FOREIGN KEY ([DestinationAdmissionId]) REFERENCES [PatientAdmissions] ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_PatientAdmissions_OriginAdmissionId] FOREIGN KEY ([OriginAdmissionId]) REFERENCES [PatientAdmissions] ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientInterEtabTransfers_Users_InitiatedByUserId] FOREIGN KEY ([InitiatedByUserId]) REFERENCES [Users] ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_Users_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId]) REFERENCES [Users] ([Id]),
        CONSTRAINT [FK_PatientInterEtabTransfers_VehicleMissions_VehicleMissionId] FOREIGN KEY ([VehicleMissionId]) REFERENCES [VehicleMissions] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    EXEC(N'UPDATE [VehicleMissions] SET [DestinationEtablissementId] = NULL, [OriginEtablissementId] = NULL, [PatientId] = NULL, [TransferReason] = NULL
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    EXEC(N'UPDATE [VehicleMissions] SET [DestinationEtablissementId] = NULL, [OriginEtablissementId] = NULL, [PatientId] = NULL, [TransferReason] = NULL
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_VehicleMissions_DestinationEtablissementId] ON [VehicleMissions] ([DestinationEtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_VehicleMissions_OriginEtablissementId] ON [VehicleMissions] ([OriginEtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_VehicleMissions_PatientId] ON [VehicleMissions] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_DestinationAdmissionId] ON [PatientInterEtabTransfers] ([DestinationAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_DestinationEtablissementId] ON [PatientInterEtabTransfers] ([DestinationEtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_InitiatedByUserId] ON [PatientInterEtabTransfers] ([InitiatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_OriginAdmissionId] ON [PatientInterEtabTransfers] ([OriginAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_OriginEtablissementId] ON [PatientInterEtabTransfers] ([OriginEtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_OriginHospitalStayId] ON [PatientInterEtabTransfers] ([OriginHospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_PatientId] ON [PatientInterEtabTransfers] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_ReceivedByUserId] ON [PatientInterEtabTransfers] ([ReceivedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_PatientInterEtabTransfers_SimulationMarker] ON [PatientInterEtabTransfers] ([SimulationMarker]) WHERE [SimulationMarker] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_VehicleMissionId] ON [PatientInterEtabTransfers] ([VehicleMissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Etablissements_DestinationEtablissementId] FOREIGN KEY ([DestinationEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Etablissements_OriginEtablissementId] FOREIGN KEY ([OriginEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260523153710_InterEtabTransferAndMissionEtabLinks'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260523153710_InterEtabTransferAndMissionEtabLinks', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] DROP CONSTRAINT [FK_VehicleMissions_Etablissements_DestinationEtablissementId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] DROP CONSTRAINT [FK_VehicleMissions_Etablissements_OriginEtablissementId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] DROP CONSTRAINT [FK_VehicleMissions_Patients_PatientId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Etablissements_DestinationEtablissementId] FOREIGN KEY ([DestinationEtablissementId]) REFERENCES [Etablissements] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Etablissements_OriginEtablissementId] FOREIGN KEY ([OriginEtablissementId]) REFERENCES [Etablissements] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    ALTER TABLE [VehicleMissions] ADD CONSTRAINT [FK_VehicleMissions_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524133631_ConsultationInterEtabTransferSheets'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260524133631_ConsultationInterEtabTransferSheets', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    DROP INDEX [IX_PatientInterEtabTransfers_OriginAdmissionId] ON [PatientInterEtabTransfers];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DestinationNotifiedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DispatchedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [ExpectedArrivalAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE TABLE [InterEtabTransferAmbulanceSheets] (
        [Id] int NOT NULL IDENTITY,
        [TransferId] int NOT NULL,
        [ParamedicName] nvarchar(120) NOT NULL,
        [ParamedicMatricule] nvarchar(40) NULL,
        [DriverName] nvarchar(120) NOT NULL,
        [VehicleId] int NULL,
        [Priority] nvarchar(20) NOT NULL,
        [VitalSignsAtDeparture] nvarchar(500) NULL,
        [EquipmentOnBoard] nvarchar(500) NULL,
        [TransportInstructions] nvarchar(1000) NULL,
        [PickupLocation] nvarchar(200) NOT NULL,
        [DepartureTimeUtc] datetime2 NULL,
        [EstimatedArrivalUtc] datetime2 NULL,
        [TransportObservations] nvarchar(2000) NULL,
        [CompletedAtUtc] datetime2 NULL,
        [CompletedByUserId] int NULL,
        CONSTRAINT [PK_InterEtabTransferAmbulanceSheets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterEtabTransferAmbulanceSheets_PatientInterEtabTransfers_TransferId] FOREIGN KEY ([TransferId]) REFERENCES [PatientInterEtabTransfers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InterEtabTransferAmbulanceSheets_Users_CompletedByUserId] FOREIGN KEY ([CompletedByUserId]) REFERENCES [Users] ([Id]),
        CONSTRAINT [FK_InterEtabTransferAmbulanceSheets_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE TABLE [InterEtabTransferNurseSheets] (
        [Id] int NOT NULL IDENTITY,
        [TransferId] int NOT NULL,
        [NurseName] nvarchar(120) NOT NULL,
        [NurseMatricule] nvarchar(40) NULL,
        [DiagnosisSummary] nvarchar(500) NULL,
        [TreatmentInProgress] nvarchar(500) NULL,
        [AllergiesAndAlerts] nvarchar(300) NULL,
        [MonitoringDuringTransport] nvarchar(500) NULL,
        [ClinicalHandoverNotes] nvarchar(2000) NULL,
        [DestinationServiceContact] nvarchar(300) NULL,
        [CompletedAtUtc] datetime2 NULL,
        [CompletedByUserId] int NULL,
        CONSTRAINT [PK_InterEtabTransferNurseSheets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterEtabTransferNurseSheets_PatientInterEtabTransfers_TransferId] FOREIGN KEY ([TransferId]) REFERENCES [PatientInterEtabTransfers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InterEtabTransferNurseSheets_Users_CompletedByUserId] FOREIGN KEY ([CompletedByUserId]) REFERENCES [Users] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_OriginAdmissionId_Status] ON [PatientInterEtabTransfers] ([OriginAdmissionId], [Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferAmbulanceSheets_CompletedByUserId] ON [InterEtabTransferAmbulanceSheets] ([CompletedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterEtabTransferAmbulanceSheets_TransferId] ON [InterEtabTransferAmbulanceSheets] ([TransferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferAmbulanceSheets_VehicleId] ON [InterEtabTransferAmbulanceSheets] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferNurseSheets_CompletedByUserId] ON [InterEtabTransferNurseSheets] ([CompletedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterEtabTransferNurseSheets_TransferId] ON [InterEtabTransferNurseSheets] ([TransferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524134249_AddConsultationInterEtabTransferSheetsSchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260524134249_AddConsultationInterEtabTransferSheetsSchema', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [UrgencyLevel] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    ALTER TABLE [InterEtabTransferNurseSheets] ADD [AccompanyingRole] nvarchar(40) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    ALTER TABLE [InterEtabTransferNurseSheets] ADD [AccompanyingUserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferNurseSheets_AccompanyingUserId] ON [InterEtabTransferNurseSheets] ([AccompanyingUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    ALTER TABLE [InterEtabTransferNurseSheets] ADD CONSTRAINT [FK_InterEtabTransferNurseSheets_Users_AccompanyingUserId] FOREIGN KEY ([AccompanyingUserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260524140930_TransferWorkflowUrgencyAndAccompanying'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260524140930_TransferWorkflowUrgencyAndAccompanying', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles'
)
BEGIN
    EXEC(N'UPDATE [Roles] SET [Name] = N''AgentDeSaisie''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [Name])
    VALUES (8, N''Regisseur'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [RoleId] = 8
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles'
)
BEGIN
    EXEC(N'UPDATE [Users] SET [HospitalUnitId] = 7
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260526130544_SplitSaaAgentDeSaisieAndRegisseurRoles', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE TABLE [EtablissementNotifications] (
        [Id] int NOT NULL IDENTITY,
        [DestinationEtablissementId] int NOT NULL,
        [OriginEtablissementId] int NOT NULL,
        [Type] nvarchar(40) NOT NULL,
        [TargetModule] nvarchar(40) NOT NULL,
        [TransferId] int NULL,
        [VehicleMissionId] int NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [DispatchedAtUtc] datetime2 NULL,
        [ExpectedArrivalAtUtc] datetime2 NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [ReadAtUtc] datetime2 NULL,
        [ReadByUserId] int NULL,
        CONSTRAINT [PK_EtablissementNotifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EtablissementNotifications_Etablissements_DestinationEtablissementId] FOREIGN KEY ([DestinationEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EtablissementNotifications_Etablissements_OriginEtablissementId] FOREIGN KEY ([OriginEtablissementId]) REFERENCES [Etablissements] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EtablissementNotifications_PatientInterEtabTransfers_TransferId] FOREIGN KEY ([TransferId]) REFERENCES [PatientInterEtabTransfers] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_EtablissementNotifications_Users_ReadByUserId] FOREIGN KEY ([ReadByUserId]) REFERENCES [Users] ([Id]),
        CONSTRAINT [FK_EtablissementNotifications_VehicleMissions_VehicleMissionId] FOREIGN KEY ([VehicleMissionId]) REFERENCES [VehicleMissions] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE INDEX [IX_EtablissementNotifications_DestinationEtablissementId_ReadAtUtc_CreatedAtUtc] ON [EtablissementNotifications] ([DestinationEtablissementId], [ReadAtUtc], [CreatedAtUtc]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE INDEX [IX_EtablissementNotifications_OriginEtablissementId] ON [EtablissementNotifications] ([OriginEtablissementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE INDEX [IX_EtablissementNotifications_ReadByUserId] ON [EtablissementNotifications] ([ReadByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE INDEX [IX_EtablissementNotifications_TransferId] ON [EtablissementNotifications] ([TransferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    CREATE INDEX [IX_EtablissementNotifications_VehicleMissionId] ON [EtablissementNotifications] ([VehicleMissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260526144134_AddEtablissementNotifications'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260526144134_AddEtablissementNotifications', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529120000_RenameAgentDeSaisieRoleToAdministratif'
)
BEGIN
    UPDATE [Roles] SET [Name] = N'Administratif' WHERE [Id] = 2;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529120000_RenameAgentDeSaisieRoleToAdministratif'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260529120000_RenameAgentDeSaisieRoleToAdministratif', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529130000_AddUserMustChangePassword'
)
BEGIN
    ALTER TABLE [Users] ADD [MustChangePassword] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529130000_AddUserMustChangePassword'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260529130000_AddUserMustChangePassword', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529140000_AddUserPasswordChangedAt'
)
BEGIN
    ALTER TABLE [Users] ADD [PasswordChangedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529140000_AddUserPasswordChangedAt'
)
BEGIN
    UPDATE Users
    SET PasswordChangedAt = CreatedAt
    WHERE PasswordChangedAt IS NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529140000_AddUserPasswordChangedAt'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260529140000_AddUserPasswordChangedAt', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529150000_AlignPasswordPolicyExistingAccounts'
)
BEGIN
    UPDATE [Users]
    SET [MustChangePassword] = 0,
        [PasswordChangedAt] = SYSUTCDATETIME()
    WHERE NOT ([MustChangePassword] = 1 AND [PasswordChangedAt] IS NULL);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529150000_AlignPasswordPolicyExistingAccounts'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260529150000_AlignPasswordPolicyExistingAccounts', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529160000_AddConsultationStartedAtUtc'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ConsultationStartedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529160000_AddConsultationStartedAtUtc'
)
BEGIN
    UPDATE a
    SET ConsultationStartedAtUtc = c.FirstConsultedAtUtc
    FROM PatientAdmissions a
    INNER JOIN (
        SELECT PatientAdmissionId, MIN(ConsultedAtUtc) AS FirstConsultedAtUtc
        FROM Consultations
        GROUP BY PatientAdmissionId
    ) c ON c.PatientAdmissionId = a.Id
    WHERE a.ConsultationStartedAtUtc IS NULL
      AND a.ConsultationStatus IN (N'En cours', N'Terminé', N'Terminee');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260529160000_AddConsultationStartedAtUtc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260529160000_AddConsultationStartedAtUtc', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE TABLE [PatientClinicalRecords] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [RecordType] nvarchar(40) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Content] nvarchar(4000) NULL,
        [ResultText] nvarchar(4000) NULL,
        [Status] nvarchar(40) NOT NULL,
        [RecordDateUtc] datetime2 NOT NULL,
        [SourceConsultationId] int NULL,
        [SourceAdmissionId] int NULL,
        [SourceHospitalStayId] int NULL,
        [CreatedByUserId] int NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_PatientClinicalRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientClinicalRecords_Consultations_SourceConsultationId] FOREIGN KEY ([SourceConsultationId]) REFERENCES [Consultations] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_PatientClinicalRecords_HospitalStays_SourceHospitalStayId] FOREIGN KEY ([SourceHospitalStayId]) REFERENCES [HospitalStays] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_PatientClinicalRecords_PatientAdmissions_SourceAdmissionId] FOREIGN KEY ([SourceAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_PatientClinicalRecords_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientClinicalRecords_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE TABLE [PatientMedicalHistoryEntries] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] int NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Details] nvarchar(2000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [RecordedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [ResolvedAtUtc] datetime2 NULL,
        [RecordedByUserId] int NULL,
        [UpdatedByUserId] int NULL,
        [SourceAdmissionId] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_PatientMedicalHistoryEntries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PatientMedicalHistoryEntries_PatientAdmissions_SourceAdmissionId] FOREIGN KEY ([SourceAdmissionId]) REFERENCES [PatientAdmissions] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_PatientMedicalHistoryEntries_Patients_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PatientMedicalHistoryEntries_Users_RecordedByUserId] FOREIGN KEY ([RecordedByUserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientClinicalRecords_CreatedByUserId] ON [PatientClinicalRecords] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientClinicalRecords_PatientId_RecordType] ON [PatientClinicalRecords] ([PatientId], [RecordType]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientClinicalRecords_SourceAdmissionId] ON [PatientClinicalRecords] ([SourceAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientClinicalRecords_SourceConsultationId] ON [PatientClinicalRecords] ([SourceConsultationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientClinicalRecords_SourceHospitalStayId] ON [PatientClinicalRecords] ([SourceHospitalStayId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientMedicalHistoryEntries_PatientId_Category_Status] ON [PatientMedicalHistoryEntries] ([PatientId], [Category], [Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientMedicalHistoryEntries_RecordedByUserId] ON [PatientMedicalHistoryEntries] ([RecordedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    CREATE INDEX [IX_PatientMedicalHistoryEntries_SourceAdmissionId] ON [PatientMedicalHistoryEntries] ([SourceAdmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613021228_AddPatientMedicalHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260613021228_AddPatientMedicalHistory', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DecisionAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DecisionByUserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DecisionNotes] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [DestinationServiceHospitalId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [MissionCreatedByUserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [RefusalReason] nvarchar(1000) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [UpdatedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [ValidationRequestedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [ValidationRequestedByUserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE TABLE [InterEtabTransferAttachments] (
        [Id] int NOT NULL IDENTITY,
        [TransferId] int NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [FileName] nvarchar(260) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedByUserId] int NULL,
        CONSTRAINT [PK_InterEtabTransferAttachments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterEtabTransferAttachments_PatientInterEtabTransfers_TransferId] FOREIGN KEY ([TransferId]) REFERENCES [PatientInterEtabTransfers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InterEtabTransferAttachments_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_DecisionByUserId] ON [PatientInterEtabTransfers] ([DecisionByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_DestinationServiceHospitalId] ON [PatientInterEtabTransfers] ([DestinationServiceHospitalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_MissionCreatedByUserId] ON [PatientInterEtabTransfers] ([MissionCreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_PatientInterEtabTransfers_ValidationRequestedByUserId] ON [PatientInterEtabTransfers] ([ValidationRequestedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferAttachments_CreatedByUserId] ON [InterEtabTransferAttachments] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    CREATE INDEX [IX_InterEtabTransferAttachments_TransferId] ON [InterEtabTransferAttachments] ([TransferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD CONSTRAINT [FK_PatientInterEtabTransfers_ServiceHospitals_DestinationServiceHospitalId] FOREIGN KEY ([DestinationServiceHospitalId]) REFERENCES [ServiceHospitals] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD CONSTRAINT [FK_PatientInterEtabTransfers_Users_DecisionByUserId] FOREIGN KEY ([DecisionByUserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD CONSTRAINT [FK_PatientInterEtabTransfers_Users_MissionCreatedByUserId] FOREIGN KEY ([MissionCreatedByUserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD CONSTRAINT [FK_PatientInterEtabTransfers_Users_ValidationRequestedByUserId] FOREIGN KEY ([ValidationRequestedByUserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613033538_AddInterEtabTransferValidationWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260613033538_AddInterEtabTransferValidationWorkflow', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613153604_AddInterEtabTransferPatientSnapshot'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [PatientCinSnapshot] nvarchar(20) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613153604_AddInterEtabTransferPatientSnapshot'
)
BEGIN
    ALTER TABLE [PatientInterEtabTransfers] ADD [PatientDisplayName] nvarchar(160) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613153604_AddInterEtabTransferPatientSnapshot'
)
BEGIN
    UPDATE t
    SET
        PatientDisplayName = NULLIF(LTRIM(RTRIM(CONCAT(p.FirstName, ' ', p.LastName))), ''),
        PatientCinSnapshot = NULLIF(LTRIM(RTRIM(p.Cin)), '')
    FROM PatientInterEtabTransfers t
    INNER JOIN Patients p ON p.Id = t.PatientId
    WHERE t.PatientDisplayName IS NULL OR t.PatientCinSnapshot IS NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613153604_AddInterEtabTransferPatientSnapshot'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260613153604_AddInterEtabTransferPatientSnapshot', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613200001_AddAdmissionClosedAtUtc'
)
BEGIN
    ALTER TABLE [PatientAdmissions] ADD [ClosedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260613200001_AddAdmissionClosedAtUtc'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260613200001_AddAdmissionClosedAtUtc', N'8.0.15');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614150148_AddInterEtabTransferAttachmentRelativePath'
)
BEGIN
    ALTER TABLE [InterEtabTransferAttachments] ADD [RelativePath] nvarchar(300) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260614150148_AddInterEtabTransferAttachmentRelativePath'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260614150148_AddInterEtabTransferAttachmentRelativePath', N'8.0.15');
END;
GO

COMMIT;
GO

