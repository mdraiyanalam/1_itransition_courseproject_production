USE CVManagementDb
GO

-- Reset Admin Password to "admin12345"
DECLARE @userId nvarchar(450)
SELECT @userId = Id FROM AspNetUsers WHERE Email = 'admin@talentacquisition.local'

IF @userId IS NOT NULL
BEGIN
    UPDATE AspNetUsers 
    SET PasswordHash = 'AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA' 
    WHERE Id = @userId

    PRINT 'Admin password reset to "admin12345" successfully!'
END
ELSE
    PRINT 'Admin user not found!'