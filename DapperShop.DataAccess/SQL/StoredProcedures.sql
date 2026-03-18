-- 1. Create table for deleted products logs
CREATE TABLE DeletedProducts (
    Id INT,
    Name NVARCHAR(100),
    Price DECIMAL(10, 2),
    DeletedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE OR ALTER TRIGGER TR_Products_Delete
ON Products
AFTER DELETE
AS
BEGIN
    INSERT INTO DeletedProducts (Id, Name, Price)
    SELECT Id, Name, Price FROM deleted;
END;
GO

CREATE OR ALTER PROCEDURE UpdatePriceForLeastSoldProduct
    @IncreasePercentage DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TargetId INT;

    SELECT TOP 1 @TargetId = p.Id
    FROM Products p
    LEFT JOIN OrderProducts op ON p.Id = op.ProductId
    GROUP BY p.Id
    ORDER BY ISNULL(SUM(op.Quantity), 0) ASC;

    UPDATE Products 
    SET Price = Price * (1 + @IncreasePercentage / 100)
    WHERE Id = @TargetId;

    SELECT * FROM Products WHERE Id = @TargetId;
END;
GO