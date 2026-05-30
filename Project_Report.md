# Final Project Report: Student Registration System

**Course:** Visual C# .NET Programming
**Instructor:** [Instructor Name]
**Group Members:**
1. [Student Name 1] - [University ID 1]
2. [Student Name 2] - [University ID 2]
3. [Student Name 3] - [University ID 3]
4. [Student Name 4] - [University ID 4]

**GitHub Repository:** `https://github.com/1NASEM/StudentRegistration`

---

## 1. Project Concept, Problem Statement, and Objectives

**Concept:**
The Student Registration System is a C# Windows Forms application that serves as a centralized hub for university administration to register, update, delete, and view student records. 

**Problem Statement:**
Universities often handle thousands of student records. Manual tracking on paper or disjointed spreadsheets can lead to data loss, errors, and inefficiency. Administrators need a reliable, interactive Graphical User Interface (GUI) connected to a secure database to rapidly process student registration details.

**Objectives:**
- Apply visual programming techniques by creating a user-friendly GUI.
- Connect the application to a local SQL Server database for persistent data storage.
- Demonstrate event-driven programming, input validation, iteration structures, and modular methods.

---

## 2. Project Plan and Schedule

| Phase | Tasks Completed |
| --- | --- |
| **Phase 1: Planning** | Defined system requirements, selected "Student Registration" topic. |
| **Phase 2: Database** | Designed SQL Server database table (`Students`), generated connection string. |
| **Phase 3: GUI Design** | Built `Form1` (Dashboard) and `ManageStudentsForm` (Data Entry). |
| **Phase 4: Logic** | Implemented CRUD operations, data validation, and aggregation algorithms. |
| **Phase 5: Testing** | Executed all features to ensure zero bugs and compiled the final report. |

---

## 3. Application Features

- **Dynamic Dashboard:** A central starting screen providing an aggregate overview of the database, calculating the Total Registered Students and Average GPA.
- **Top-Level Navigation:** A `MenuStrip` that facilitates application navigation and contains standard File, Manage, and Help options.
- **Data Entry Form:** A comprehensive form utilizing `TextBox`, `RadioButton`, `ComboBox`, and `DateTimePicker` controls to capture diverse data types.
- **Data Visualization:** A real-time `DataGridView` that updates instantly when a record is added, modified, or deleted.
- **Input Safety & Validation:** Error-checking that prevents blank names, enforces numeric boundaries on the GPA field, and requires a selected major.
- **Full CRUD Support:** Direct integration with SQL Server to Insert, Select, Update, and Delete rows.

---

## 4. GUI Features and Program Functionality

Our GUI consists of two main Windows Forms:

**1. Form1 (Main Dashboard)**
- **MenuStrip:** For intuitive user navigation (`File -> Exit`, `Manage -> Manage Students`, `Help -> About`).
- **Panels & Labels:** A styled dashboard panel presenting calculated statistics dynamically pulled from the database.
- **Button:** A quick-launch button to open the management portal.

**2. ManageStudentsForm (Data Entry)**
- **Labels:** To guide the user on what data to input.
- **TextBoxes:** Captures the `FullName` and `GPA`.
- **RadioButtons:** Allows mutually exclusive selection of `Gender` (Male/Female).
- **ComboBox:** Provides a dropdown of pre-defined `Major` options.
- **DateTimePicker:** Provides a graphical calendar for `EnrollmentDate`.
- **Buttons:** Trigger specific database operations (`Add`, `Update`, `Delete`, `Clear`).
- **DataGridView:** Displays the `SELECT * FROM Students` dataset and allows row selection via the `CellClick` event.
- **MessageBoxes:** Used extensively to warn the user about invalid inputs and to confirm successful database transactions or deletions.

---

## 5. Loops, Conditions, and Functions

**A. Selection Structures (Conditions)**
- **`if` and `if-else`:** Utilized heavily in the `ValidateInput()` method to check if text boxes are empty, or if the GPA parses successfully.
- **`switch-case`:** Utilized in `ValidateInput()` to verify the `ComboBox` state (`cmbMajor.SelectedIndex`).

**B. Iteration Structures (Loops)**
- **`foreach` loop:** Employed inside the `UpdateDashboard()` method. We loop through every `DataRow` in the returned `DataTable` to sum up the GPAs and calculate the total average of the student body.

**C. Modular Programming (Functions)**
The project uses custom methods to keep code clean and reusable:
1. `InitializeDatabase()`: Creates the local MDF file dynamically.
2. `GetAllStudents()`: Returns a populated `DataTable`.
3. `ValidateInput()`: Centralized Boolean method for data integrity.
4. `ClearFields()`: Resets all UI elements to their default empty states.
5. `LoadData()`: Binds the database result set to the DataGridView.
6. `UpdateDashboard()`: Calculates aggregates based on the latest database state.

---

## 6. Database Design

The application utilizes a **SQL Server LocalDB** instance. We designed a `UniversityDb` database with a primary table named `Students`.

**Table: `Students`**
| Field Name | Data Type | Properties |
| --- | --- | --- |
| `Id` | `INT` | PRIMARY KEY, IDENTITY(1,1) |
| `FullName` | `NVARCHAR(100)` | NOT NULL |
| `Gender` | `NVARCHAR(20)` | NOT NULL |
| `Major` | `NVARCHAR(50)` | NOT NULL |
| `GPA` | `DECIMAL(3,2)` | NOT NULL |
| `EnrollmentDate`| `DATE` | NOT NULL |

We utilized the `System.Data.SqlClient` library and `ADO.NET` objects (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`) to bridge the C# program to the SQL Server database using parameterized queries to prevent SQL injection.

---

## 7. Execution Screenshots

*(Note: Please insert your screenshots here before final submission)*

- **Screenshot 1:** The Dashboard displaying initial empty state.
- **Screenshot 2:** Adding a new student using the Manage Students form.
- **Screenshot 3:** A successful MessageBox confirmation after insertion.
- **Screenshot 4:** The DataGridView populated with multiple records.
- **Screenshot 5:** The Dashboard updated with the new Total Students and Average GPA.
- **Screenshot 6:** Selecting a record to trigger an Update/Delete operation.
- **Screenshot 7:** Input validation catching an invalid GPA format.

---

## 8. Challenges and Learning Outcomes

**Challenges:**
- Dynamically attaching a local `.mdf` database file without hardcoding absolute paths was a challenge, which we solved using `Environment.SpecialFolder.LocalApplicationData`.
- Synchronizing data between the Dashboard and the Data Entry form required understanding event delegates (`FormClosed` events) to trigger a refresh.

**Learning Outcomes:**
- Mastered the layout and management of multiple WinForms controls.
- Acquired hands-on experience utilizing ADO.NET for raw SQL queries (`INSERT`, `UPDATE`, `DELETE`, `SELECT`).
- Gained an understanding of how to separate logic into distinct functions for cleaner, more readable source code.
- Learned the importance of proactive Input Validation to prevent database crashes and maintain data integrity.
