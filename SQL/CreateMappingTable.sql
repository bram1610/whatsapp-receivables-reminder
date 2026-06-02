-- Script untuk membuat table CustomerWhatsAppMapping di SQL Server 2008 R2

IF OBJECT_ID('dbo.CustomerWhatsAppMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerWhatsAppMapping
    (
        Id INT PRIMARY KEY IDENTITY(1,1),
        KodePelanggan VARCHAR(50) NOT NULL,
        NamaPelanggan VARCHAR(255) NOT NULL,
        NoWhatsApp VARCHAR(20) NOT NULL,
        LastUpdated DATETIME DEFAULT GETDATE(),
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT UK_KodePelanggan UNIQUE (KodePelanggan)
    )

    CREATE INDEX IX_NoWhatsApp ON dbo.CustomerWhatsAppMapping(NoWhatsApp)
    CREATE INDEX IX_LastUpdated ON dbo.CustomerWhatsAppMapping(LastUpdated)

    PRINT 'Table CustomerWhatsAppMapping created successfully'
END
ELSE
BEGIN
    PRINT 'Table CustomerWhatsAppMapping already exists'
END

-- Sample Insert
/*
INSERT INTO CustomerWhatsAppMapping (KodePelanggan, NamaPelanggan, NoWhatsApp)
VALUES ('CUST001', 'PT Maju Jaya', '+6281234567890')
*/
