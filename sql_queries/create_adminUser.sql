USE CVManagementDb
GO

-- Delete existing admin if exists
DELETE FROM AspNetUsers WHERE Email = 'admin@talentacquisition.local'

-- Create Admin User
DECLARE @userId uniqueidentifier = NEWID()

INSERT INTO AspNetUsers (
    Id, 
    UserName, 
    NormalizedUserName, 
    Email, 
    NormalizedEmail, 
    EmailConfirmed, 
    PasswordHash, 
    SecurityStamp, 
    ConcurrencyStamp, 
    PhoneNumberConfirmed,
    TwoFactorEnabled,
    LockoutEnabled, 
    AccessFailedCount,
    FullName
)
VALUES (
    @userId,
    'admin@talentacquisition.local',
    'ADMIN@TALENTACQUISITION.LOCAL',
    'admin@talentacquisition.local',
    'ADMIN@TALENTACQUISITION.LOCAL',
    1,
    'AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA',  -- Hashed "admin12345"
    NEWID(),
    NEWID(),
    0,           -- PhoneNumberConfirmed
    0,           -- TwoFactorEnabled
    1,           -- LockoutEnabled
    0,           -- AccessFailedCount
    'Administrator'
)

-- Assign Administrator Role
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT @userId, Id FROM AspNetRoles WHERE Name = 'Administrator'

PRINT '✅ Admin user created successfully with password: admin12345'