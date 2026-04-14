Here are the **MySQL `CREATE TABLE` commands** for your *Gas Agency Management System*, designed with proper constraints, relationships, and validations:

---

# ✅ 1. Create Database

```sql
CREATE DATABASE GasAgencyDB;
USE GasAgencyDB;
```

---

# 👤 2. Customer Table

```sql
CREATE TABLE Customer (
    CustomerID VARCHAR(10) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(10) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    CreatedDate DATE NOT NULL,

    CONSTRAINT chk_name CHECK (CHAR_LENGTH(Name) >= 3),
    CONSTRAINT chk_phone CHECK (CHAR_LENGTH(Phone) = 10)
);
```

---

# 🛢️ 3. Cylinder Table

```sql
CREATE TABLE Cylinder (
    CylinderID INT AUTO_INCREMENT PRIMARY KEY,
    CylinderType VARCHAR(100) NOT NULL UNIQUE,
    Stock INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    GST DECIMAL(5,2) NOT NULL,

    CONSTRAINT chk_stock CHECK (Stock >= 0),
    CONSTRAINT chk_price CHECK (Price >= 0),
    CONSTRAINT chk_gst CHECK (GST >= 0 AND GST <= 100)
);

INSERT INTO Cylinder (CylinderType, Stock, Price, GST) VALUES
('Domestic Cylinders', 0, 0, 0),
('Commercial Cylinders', 0, 0, 0),
('Small / Portable Cylinders', 0, 0, 0),
('Industrial Cylinders', 0, 0, 0),
('Specialized Gas Cylinders', 0, 0, 0);
```

---

# 📦 4. Booking Table

```sql
CREATE TABLE Booking (
    BookingID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID VARCHAR(10),
    CylinderID INT,
    Quantity INT NOT NULL,
    BookingDate DATE NOT NULL,

    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
        ON DELETE CASCADE ON UPDATE CASCADE,

    FOREIGN KEY (CylinderID) REFERENCES Cylinder(CylinderID)
        ON DELETE CASCADE ON UPDATE CASCADE,

    CONSTRAINT chk_quantity CHECK (Quantity > 0)
);
```

---

# 🧾 5. Billing Table

```sql
CREATE TABLE Billing (
    BillID INT AUTO_INCREMENT PRIMARY KEY,
    BookingID INT,
    TotalAmount DECIMAL(10,2) NOT NULL,
    GSTAmount DECIMAL(10,2) NOT NULL,
    FinalAmount DECIMAL(10,2) NOT NULL,
    BillDate DATE NOT NULL,

    FOREIGN KEY (BookingID) REFERENCES Booking(BookingID)
        ON DELETE CASCADE ON UPDATE CASCADE
);
```

---

# 🛢️ 6. Insert Predefined Cylinder Types

```sql
INSERT INTO Cylinder (CylinderType, Stock, Price, GST) VALUES
('Domestic Cylinders', 0, 0, 0),
('Commercial Cylinders', 0, 0, 0),
('Small / Portable Cylinders', 0, 0, 0),
('Industrial Cylinders', 0, 0, 0),
('Specialized Gas Cylinders', 0, 0, 0);
```

---

# ⚠️ Important Notes

✔ MySQL **CHECK constraints work only in MySQL 8+**
✔ If using older version → validations must be handled in VB.NET (BLL)

✔ `CustomerID` is **VARCHAR** because you need format like:

```
CUST001, CUST002...
```

✔ Use **transactions** when:

* Booking → reduce stock
* Billing → generate invoice

---

# ✅ Next Step (Recommended)

If you want, I can now help you with:

👉 Auto ID generation (CUST001, BOOK001, etc.)
👉 VB.NET connection (MySQL)
👉 Full DAL + BLL code
👉 UI design (forms with validation)

Just tell me 👍
