-- =========================================================================
-- SQL PRACTICE 2: ADVANCED CTEs, WINDOW FUNCTIONS AND INDEXING
-- Database Context: Microsoft SQL Server syntax
-- =========================================================================

-- Setup Employee Hierarchical Data Table for Recursive CTE Demo
IF OBJECT_ID('dbo.Employees', 'U') IS NOT NULL
    DROP TABLE dbo.Employees;

CREATE TABLE dbo.Employees (
    EmployeeId INT PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    ManagerId INT NULL REFERENCES dbo.Employees(EmployeeId),
    Department NVARCHAR(50) NOT NULL,
    Salary DECIMAL(18,2) NOT NULL
);

-- Insert Seed Data
INSERT INTO dbo.Employees (EmployeeId, FirstName, LastName, ManagerId, Department, Salary) VALUES
(1, 'Sarah', 'CEO', NULL, 'Executive', 250000.00),
(2, 'Michael', 'VP', 1, 'Engineering', 160000.00),
(3, 'Robert', 'Manager', 2, 'Engineering', 120000.00),
(4, 'Emily', 'Staff', 3, 'Engineering', 95000.00),
(5, 'David', 'Staff', 3, 'Engineering', 90000.00),
(6, 'Jessica', 'VP', 1, 'Sales', 150000.00),
(7, 'James', 'Manager', 6, 'Sales', 110000.00),
(8, 'Amanda', 'Staff', 7, 'Sales', 80000.00);
GO

-- =========================================================================
-- 1. RECURSIVE CTE: Corporate Org Hierarchy Chart
-- =========================================================================
PRINT 'Org Hierarchy chart query:';

WITH OrgHierarchyCTE AS (
    -- Anchor Member: Select the top boss (no manager)
    SELECT 
        EmployeeId,
        FirstName + ' ' + LastName AS EmployeeName,
        ManagerId,
        1 AS HierarchyLevel,
        CAST(FirstName + ' ' + LastName AS NVARCHAR(500)) AS ReportingPath
    FROM dbo.Employees
    WHERE ManagerId IS NULL

    UNION ALL

    -- Recursive Member: Join subordinates with the recursive CTE
    SELECT 
        e.EmployeeId,
        e.FirstName + ' ' + e.LastName AS EmployeeName,
        e.ManagerId,
        o.HierarchyLevel + 1 AS HierarchyLevel,
        CAST(o.ReportingPath + ' -> ' + e.FirstName + ' ' + e.LastName AS NVARCHAR(500)) AS ReportingPath
    FROM dbo.Employees e
    INNER JOIN OrgHierarchyCTE o ON e.ManagerId = o.EmployeeId
)
SELECT 
    EmployeeId,
    SPACE((HierarchyLevel - 1) * 4) + EmployeeName AS OrganizationTree,
    HierarchyLevel,
    ReportingPath
FROM OrgHierarchyCTE
ORDER BY ReportingPath;
GO

-- =========================================================================
-- 2. WINDOW FUNCTIONS: Ranking, Lead/Lag, and Moving Averages
-- =========================================================================

-- We simulate running these queries on our Products table (schema matches EF Core tables)
PRINT 'Running Window Functions analysis on Products table:';

SELECT 
    p.Id,
    p.Name AS ProductName,
    c.Name AS CategoryName,
    p.Price,
    
    -- ROW_NUMBER: Unique sequential rank per category, even on duplicate prices
    ROW_NUMBER() OVER (PARTITION BY p.CategoryId ORDER BY p.Price DESC) AS PriceRowNumber,
    
    -- DENSE_RANK: Ranks products by price. Identical prices receive identical rank, next rank is sequential
    DENSE_RANK() OVER (PARTITION BY p.CategoryId ORDER BY p.Price DESC) AS PriceDenseRank,

    -- LEAD: Gets the price of the next expensive product in the same category
    LEAD(p.Price, 1, NULL) OVER (PARTITION BY p.CategoryId ORDER BY p.Price DESC) AS NextCheaperPrice,

    -- LAG: Gets the price of the previous expensive product in the same category
    LAG(p.Price, 1, 0) OVER (PARTITION BY p.CategoryId ORDER BY p.Price DESC) AS PreviousMoreExpensivePrice,

    -- Moving / Partition Average: Computes average price of the category for reference
    AVG(p.Price) OVER (PARTITION BY p.CategoryId) AS CategoryAveragePrice
FROM dbo.Products p
INNER JOIN dbo.Categories c ON p.CategoryId = c.Id
WHERE p.IsDeleted = 0;
GO

-- =========================================================================
-- 3. EXPLAINING INDEX OPTIMIZATION STRATEGIES
-- =========================================================================
/*
--- Indexing Concepts and Best Practices:

1. CLUSTERED INDEX:
   - Determines the physical storage order of the data rows in the table.
   - Only ONE clustered index is allowed per table.
   - Typically created automatically on the Primary Key.
   - Example: Index on `dbo.Employees(EmployeeId)` or `dbo.Products(Id)`.

2. NON-CLUSTERED INDEX (NC Index):
   - A separate structure that stores key columns alongside a pointer to the actual data row (RID or Clustered Key).
   - Speed up SEARCH/WHERE filters, JOIN lookups, and ORDER BY sorting.
   - Example: Creating index on CategoryId to optimize product queries.
     CREATE NONCLUSTERED INDEX IX_Products_CategoryId 
     ON dbo.Products (CategoryId);

3. COVERING INDEX:
   - A special Non-Clustered index that "includes" all columns needed by the query, eliminating the need to perform a Key Lookup (bookmark lookup) on the data page.
   - Significantly speeds up read performance for critical queries.
   - Example:
     CREATE NONCLUSTERED INDEX IX_Products_Category_Price_Covering
     ON dbo.Products (CategoryId, Price)
     INCLUDE (Name, Description);
   
   Why it covers:
   If a query requests: `SELECT Name, Description, Price FROM Products WHERE CategoryId = X AND Price > Y`,
   all columns (CategoryId, Price, Name, Description) are present inside this index structure. The engine completes the execution instantly without querying the actual database heap/clustered pages.
*/
