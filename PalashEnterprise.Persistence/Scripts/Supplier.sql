/* =========================================================================
   Supplier Registration – tables + stored procedures
   Matches the existing ENT_tblSupplier / ENT_SupplierProductsReg_Trans
   structure. CREATE TABLE statements are guarded with IF NOT EXISTS so this
   script is safe to run against your existing database — it will not touch
   your tables if they already exist. Adjust column names/types below if
   your real table differs from what's shown in your SSMS screenshot.
   ========================================================================= */

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ENT_tblSupplier')
BEGIN
    CREATE TABLE ENT_tblSupplier
    (
        ID              INT IDENTITY(1,1) PRIMARY KEY,
        Name            NVARCHAR(200)   NOT NULL,
        ContactPerson   NVARCHAR(150)   NULL,
        Mobile          VARCHAR(10)     NOT NULL,
        Email           NVARCHAR(150)   NULL,
        Gst             VARCHAR(20)     NULL,
        DealsIn         NVARCHAR(200)   NULL,
        Address         NVARCHAR(300)   NOT NULL,
        City            NVARCHAR(100)   NULL,
        State           NVARCHAR(100)   NULL,
        PinCode         VARCHAR(6)      NULL,
        Remarks         NVARCHAR(500)   NULL,
        IsActive        BIT             NOT NULL DEFAULT (1),
        CBy             NVARCHAR(100)   NOT NULL,
        CDate           DATETIME        NOT NULL DEFAULT (GETDATE()),
        IsDelete        BIT             NOT NULL DEFAULT (0),
        IsVerify        BIT             NULL          -- NULL = pending verification
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ENT_SupplierProductsReg_Trans')
BEGIN
    CREATE TABLE ENT_SupplierProductsReg_Trans
    (
        ID                  INT IDENTITY(1,1) PRIMARY KEY,
        SupplierID          INT             NOT NULL,
        ProductName         NVARCHAR(200)   NOT NULL,
        ProductImageName    NVARCHAR(260)   NULL,
        CBy                 NVARCHAR(100)   NOT NULL,
        CDate               DATETIME        NOT NULL DEFAULT (GETDATE()),
        IsActive            BIT             NOT NULL DEFAULT (1),
        CONSTRAINT FK_SupplierProductsReg_Supplier
            FOREIGN KEY (SupplierID) REFERENCES ENT_tblSupplier(ID)
    );
END
GO

/* -------------------------------------------------------------------------
   USP_Supplier_Insert
   Inserts the supplier header row and returns the new SupplierID, the same
   way USP_Category_Insert already returns a new CategoryID via
   QueryFirstOrDefaultAsync<int>.
   ------------------------------------------------------------------------- */
IF OBJECT_ID('USP_Supplier_Insert', 'P') IS NOT NULL
    DROP PROCEDURE USP_Supplier_Insert
GO
CREATE PROCEDURE USP_Supplier_Insert
    @Name           NVARCHAR(200),
   
    @Mobile         VARCHAR(10),
    @Email          NVARCHAR(150) = NULL,
    @Gst            VARCHAR(20)   = NULL,

    @Address        NVARCHAR(300),
    @City           NVARCHAR(100) = NULL,
    @State          NVARCHAR(100) = NULL,
    @PinCode        VARCHAR(6)    = NULL,
    @Remarks        NVARCHAR(500) = NULL,
    @CreatedBy      NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO ENT_tblSupplier
        (Name,  Mobile, Email, Gst, Address,
         State, PinCode, IsActive,Remarks, CBy, CDate, IsDelete, IsVerify)
    VALUES
        (@Name,  @Mobile, @Email, @Gst, @Address,
         @State, @PinCode, 1,@Remarks, @CreatedBy, GETDATE(), 0, NULL);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

/* -------------------------------------------------------------------------
   USP_SupplierProduct_Insert
   Inserts one Product Name + Product Image row for a supplier. Called once
   per dynamically-added row from the Supplier Registration screen.
   ------------------------------------------------------------------------- */
IF OBJECT_ID('USP_SupplierProduct_Insert', 'P') IS NOT NULL
    DROP PROCEDURE USP_SupplierProduct_Insert
GO
CREATE PROCEDURE USP_SupplierProduct_Insert
    @SupplierID         INT,
    @ProductName        NVARCHAR(200),
    @ProductImageName   NVARCHAR(260) = NULL,
    @CreatedBy          NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO ENT_SupplierProductsReg_Trans
        (SupplierID, ProductName, ProductImageName, CBy, CDate, IsActive)
    VALUES
        (@SupplierID, @ProductName, @ProductImageName, @CreatedBy, GETDATE(), 1);
END
GO
