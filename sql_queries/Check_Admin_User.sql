USE CVManagementDb
GO

-- Check Admin User
SELECT * FROM AspNetUsers WHERE Email = 'admin@talentacquisition.local'

-- Check Roles
SELECT * FROM AspNetRoles

-- Check User-Role Mapping
SELECT u.Email, r.Name as RoleName 
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id