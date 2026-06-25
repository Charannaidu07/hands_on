-- =========================================================================
-- SQL PRACTICE 1: ADVANCED STORED PROCEDURES, TRANSACTIONS, AND TRIGGERS
-- Database Context: Microsoft SQL Server syntax
-- =========================================================================

-- Setup Audit Log table
IF OBJECT_ID('dbo.ProductAuditLog', 'U') IS NOT NULL
    DROP TABLE dbo.ProductAuditLog;

CREATE TABLE dbo.ProductAuditLog (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    ActionType VARCHAR(10) NOT NULL, -- INSERT, UPDATE, DELETE
    OldName NVARCHAR(150),
    NewName NVARCHAR(150),
    OldPrice DECIMAL(18,2),
    NewPrice DECIMAL(18,2),
    ChangedBy NVARCHAR(100) DEFAULT SYSTEM_USER,
    ChangedAt DATETIME DEFAULT GETUTCDATE()
);
GO

-- =========================================================================
-- 1. ADVANCED TRIGGER: Maintaining audit log of name/price modifications
-- =========================================================================
IF OBJECT_ID('dbo.trg_ProductAudit', 'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_ProductAudit;
GO

CREATE TRIGGER dbo.trg_ProductAudit
ON dbo.Products
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Action VARCHAR(10);
    
    -- Determine action type
    IF EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted)
        SET @Action = 'UPDATE';
    ELSE IF EXISTS(SELECT * FROM inserted)
        SET @Action = 'INSERT';
    ELSE
        SET @Action = 'DELETE';

    -- Log UPDATE and INSERT events
    IF @Action IN ('INSERT', 'UPDATE')
    BEGIN
        INSERT INTO dbo.ProductAuditLog (ProductId, ActionType, OldName, NewName, OldPrice, NewPrice)
        SELECT 
            i.Id,
            @Action,
            d.Name,
            i.Name,
            d.Price,
            i.Price
        FROM inserted i
        LEFT JOIN deleted d ON i.Id = d.Id;
    END
    -- Log DELETE events
    ELSE IF @Action = 'DELETE'
    BEGIN
        INSERT INTO dbo.ProductAuditLog (ProductId, ActionType, OldName, NewName, OldPrice, NewPrice)
        SELECT 
            d.Id,
            'DELETE',
            d.Name,
            NULL,
            d.Price,
            NULL
        FROM deleted d;
    END
END;
GO

-- =========================================================================
-- 2. STORED PROCEDURE WITH TRANSACTION MANAGEMENT AND TRY-CATCH
-- =========================================================================
IF OBJECT_ID('dbo.sp_UpdateProductStock', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateProductStock;
GO

CREATE PROCEDURE dbo.sp_UpdateProductStock
    @ProductId INT,
    @QuantityChange INT,
    @UserId NVARCHAR(100),
    @NewStockLevel INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Start Transaction
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Verify product exists and is active
        IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Id = @ProductId AND IsDeleted = 0)
        BEGIN
            THROW 51000, 'Product does not exist or has been soft-deleted.', 1;
        END

        DECLARE @CurrentStock INT;
        SELECT @CurrentStock = StockQuantity FROM dbo.Products WHERE Id = @ProductId;

        -- Check if operation causes negative stock
        IF (@CurrentStock + @QuantityChange) < 0
        BEGIN
            DECLARE @ErrMsg NVARCHAR(200);
            SET @ErrMsg = N'Insufficient inventory. Product ID ' + CAST(@ProductId AS NVARCHAR(10)) + 
                          N' current stock: ' + CAST(@CurrentStock AS NVARCHAR(10)) + 
                          N', requested change: ' + CAST(@QuantityChange AS NVARCHAR(10));
            THROW 51001, @ErrMsg, 1;
        END

        -- Perform update
        UPDATE dbo.Products
        SET 
            StockQuantity = StockQuantity + @QuantityChange,
            UpdatedAt = GETUTCDATE()
        WHERE Id = @ProductId;

        -- Capture output value
        SELECT @NewStockLevel = StockQuantity FROM dbo.Products WHERE Id = @ProductId;

        -- Commit Transaction
        COMMIT TRANSACTION;
        
        PRINT 'Stock updated successfully. Transaction committed.';
    END TRY
    BEGIN CATCH
        -- Rollback Transaction on error
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
            PRINT 'Error occurred. Transaction rolled back.';
        END

        -- Re-throw error to calling application
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO
