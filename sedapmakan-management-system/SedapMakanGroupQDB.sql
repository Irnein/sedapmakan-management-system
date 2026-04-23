Create Database SedapMakanQ;
USE SedapMakanQ

-- Users table
CREATE TABLE Users (
    UserPK INT PRIMARY KEY IDENTITY(1,1),
    UserID VARCHAR(10) UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20),
    Address NVARCHAR(255),
    Password NVARCHAR(100) NOT NULL DEFAULT '',
    IsDeleted BIT NOT NULL DEFAULT 0
);

-- EWallet table
CREATE TABLE EWallet (
    WalletID INT PRIMARY KEY IDENTITY(1,1),
    UserPK INT FOREIGN KEY REFERENCES Users(UserPK),
    Balance DECIMAL(10,2) NOT NULL DEFAULT 0.00
);

-- EWallet Transactions
CREATE TABLE EWalletTransactions (
    TransactionID INT PRIMARY KEY IDENTITY(1,1),
    UserPK INT FOREIGN KEY REFERENCES Users(UserPK),
    TransactionType VARCHAR(10) CHECK (TransactionType IN ('TopUp', 'Usage', 'Refund')),
    Amount DECIMAL(10,2) NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE()
);

-- MenuItems table
CREATE TABLE MenuItems (
    MenuItemID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    Category NVARCHAR(50),
    Price DECIMAL(10,2) NOT NULL,
    Status VARCHAR(20) CHECK (Status IN ('Available', 'Unavailable')),
    ImagePath NVARCHAR(255),
    IsDeleted BIT NOT NULL DEFAULT 0
);

-- Orders table
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    CustomerPK INT FOREIGN KEY REFERENCES Users(UserPK),
    OrderDate DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) CHECK (Status IN ('Pending', 'In Progress', 'Completed', 'Cancelled')),
    TotalAmount DECIMAL(10,2) NOT NULL,
    ChefPK INT FOREIGN KEY REFERENCES Users(UserPK)
);

-- OrderDetails table
CREATE TABLE OrderDetails (
    OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    MenuItemID INT FOREIGN KEY REFERENCES MenuItems(MenuItemID),
    Quantity INT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL
);

-- Feedback table
CREATE TABLE Feedback (
    FeedbackID INT PRIMARY KEY IDENTITY(1,1),
    CustomerPK INT FOREIGN KEY REFERENCES Users(UserPK),
    Message NVARCHAR(MAX),
    SubmittedAt DATETIME DEFAULT GETDATE(),
    Response NVARCHAR(MAX),
    RespondedAt DATETIME
);

-- Refund Requests table
CREATE TABLE RefundRequests (
    RefundID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    CustomerPK INT FOREIGN KEY REFERENCES Users(UserPK),
    RequestDate DATETIME DEFAULT GETDATE(),
    Status VARCHAR(20) CHECK (Status IN ('Pending', 'Approved', 'Rejected')),
    Reason NVARCHAR(255)
);

INSERT INTO Users (UserID, FullName, Email, PhoneNumber, Address, Password)
VALUES 
('A0001', 'Ali Ahmad', 'ali.admin@sedapmakan.com', '0123456789', 'Admin HQ, KL', 'A0001'),
('M0001', 'Maria Lee', 'maria.manager@sedapmakan.com', '0198765432', 'Management Office, KL', 'M0001'),
('C0001', 'Jason Lim', 'jason.lim@gmail.com', '0172233445', 'No. 1, Jalan Bukit Jalil', 'C0001'),
('C0002', 'Aisha Tan', 'aisha.tan@gmail.com', '0161122334', 'No. 2, Jalan Klang Lama', 'C0002'),
('H0001', 'Chef Rizal', 'rizal.chef@sedapmakan.com', '0189988776', 'Kitchen HQ, KL', 'H0001');

INSERT INTO EWallet (UserPK, Balance)
VALUES 
(3, 50.00), -- Jason
(4, 30.00); -- Aisha

