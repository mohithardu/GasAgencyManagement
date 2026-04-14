---

# 📌 1. Project Overview

**Project Name:** Gas Agency Management System
**Platform:** VB.NET (Windows Forms / WPF) using **Visual Studio**
**Database:** **MySQL** (hosted locally)

**Objective:**
To automate and manage gas agency operations including:

* Customer Management
* Cylinder Stock Management
* Booking System
* Billing System
* Reports Generation

---

# 📌 2. System Modules

---

## 👤 2.1 Customer Management Module

### Features:

* Add Customer
* Update Customer
* Delete Customer
* View/Search Customer

### Fields:

* CustomerID (Auto-generated, Primary Key, NOT editable)
* Name
* Phone Number
* Address
* Date (Auto-added, Date only – no time)

### Validations:

* CustomerID:

  * Auto-generated (e.g., CUST001)
  * Not editable by user

* Name:

  * Minimum 3 characters
  * Only alphabets allowed

* Phone Number:

  * Must be valid (10 digits for India)
  * Numeric only

* Address:

  * Cannot be empty
  * Minimum length (e.g., 10 characters)

* Date:

  * Automatically inserted (current date)
  * Stored as DATE (no time)

---

## 🛢️ 2.2 Cylinder Stock Module

### Cylinder Types (Predefined):

These must be inserted automatically if not present:

* Domestic Cylinders
* Commercial Cylinders
* Small / Portable Cylinders
* Industrial Cylinders
* Specialized Gas Cylinders

### Fields:

* CylinderID (Auto)
* CylinderType
* Stock Quantity
* Price
* GST (%)

### Validations:

* CylinderType:

  * Must match predefined list

* Stock:

  * Integer only
  * Cannot be negative

* Price:

  * Decimal
  * Must be > 0

* GST:

  * Range: 0–100%

* Prevent:

  * Negative values
  * Invalid data types
  * Special/unusual inputs

---

## 📦 2.3 Booking Module

### Features:

* Create Booking
* View Booking History

### Process:

1. Select Customer
2. Select Cylinder Type
3. Enter Quantity
4. Check Stock Availability
5. Confirm Booking

### Fields:

* BookingID (Auto)
* CustomerID (FK)
* CylinderID (FK)
* Quantity
* Booking Date

### Validations:

* Customer must exist
* Cylinder must exist
* Quantity > 0
* Stock must be available:

  * If stock < requested → ❌ Booking not allowed

---

## 🧾 2.4 Billing Module

### Features:
* BIlling only that which not previos billed. 
* Generate Bill from Booking
* Calculate Total Amount
* Print Bill

### Process:

1. Select Booking
2. Fetch Customer Details
3. Fetch Cylinder Details
4. Calculate:

   * Amount = Quantity × Price
   * GST Applied
   * Total Amount

### Fields:

* BillID (Auto)
* BookingID (FK)
* Total Amount
* GST Amount
* Final Amount
* Bill Date

### Output:

* Printable Bill (Invoice format)

---

## 📊 2.5 Reports Module (Integrated)

### Reports:

#### Customer Section:

* Customer List Report

#### Cylinder Section:

* Stock Report

#### Booking Section:

* Booking Report
Date wise sections
  sub section 
  Fulfield / pending

#### Billing Section:

* Billing Report
Date wise sections
  sub section 
  Fulfield / pending

### Features:

* Filter by date
* print into pdf

only Print button for each  report and seprate 
Customer , Cyclinder mana, booking , billing 

---

# 📌 3. Database Design (MySQL)

### Tables:

---

## Customer Table

```
CustomerID (PK)
Name
Phone
Address
CreatedDate (DATE)
```

---

## Cylinder Table

```
CylinderID (PK)
CylinderType
Stock
Price
GST
```

---

## Booking Table

```
BookingID (PK)
CustomerID (FK)
CylinderID (FK)
Quantity
BookingDate
```

---

## Billing Table

```
BillID (PK)
BookingID (FK)
TotalAmount
GSTAmount
FinalAmount
BillDate
```

---

# 📌 4. Application Architecture

### Layers:

* UI Layer (Windows Forms)
* Business Logic Layer (BLL)
* Data Access Layer (DAL)

---

---

# 📌 5. Key Functional Rules

* ❌ No negative values allowed anywhere
* ❌ No invalid or empty required fields
* ✅ Auto ID generation for all entities
* ✅ Date stored without time
* ✅ Stock must update after booking
* ✅ Billing only from valid booking
* ✅ Predefined cylinder types enforced

---

# 📌 6. Extra Recommendations (Important)

* Use **parameterized queries** (prevent SQL injection)
* Add **exception handling**
* Add **input validation at UI + BLL level**
* Use **DataGridView** for listing
* Add **search & filter features**
* Maintain **transaction handling** for booking & billing

---

# 📌 7. Advanced Features

If you want to make it “next-level”:

* Login System (Admin/User)
* Dashboard (Stock + Sales summary)

---






## Suggested Folder Structure:

```
GasAgencyManagementSystem/
│
├── UI/
│   ├── CustomerForm.vb
│   ├── CylinderForm.vb
│   ├── BookingForm.vb
│   ├── BillingForm.vb
│
├── BLL/
│   ├── CustomerService.vb
│   ├── CylinderService.vb
│   ├── BookingService.vb
│   ├── BillingService.vb
│
├── DAL/
│   ├── DBConnection.vb
│   ├── CustomerDAL.vb
│   ├── CylinderDAL.vb
│   ├── BookingDAL.vb
│   ├── BillingDAL.vb
│
├── Models/
│   ├── Customer.vb
│   ├── Cylinder.vb
│   ├── Booking.vb
│   ├── Billing.vb
│
├── Reports/
│   ├── CustomerReport.rdlc
│   ├── StockReport.rdlc
│   ├── BookingReport.rdlc
│   ├── BillingReport.rdlc
│
└── App.config
```