Employee Management System
Project Overview

Employee Management System is a desktop-based application developed using C# and .NET Windows Forms to manage employee information efficiently.

The application allows users to add, view, update, delete, and search employee records. It also provides salary management, DataGridView, validation, exception handling, and printing functionality.

The project follows 2-Tier Architecture, where the Presentation Layer directly communicates with the SQL Server database using ADO.NET.

Technologies Used
C#
.NET Framework
Windows Forms
SQL Server
ADO.NET
Visual Studio
Guna UI
Git
GitHub
Architecture
Presentation Layer
        ↓
     ADO.NET
        ↓
SQL Server Database
Presentation Layer

The Presentation Layer contains the Windows Forms UI and handles user interaction.

It includes:

Employee Form
View Employee Form
Salary Form
Database Layer

SQL Server is used to store and manage employee information.

The application communicates with SQL Server using ADO.NET.

Key Features
Add Employee
View Employee
Update Employee
Delete Employee
Search Employee
Clear Employee Form
Salary Management
DataGridView
Input Validation
Exception Handling
Print Employee Information
Print Preview
SQL Server Database
CRUD Operations
CRUD Operations
Create

Adds new employee information to the database.

Read

Retrieves employee information and displays it in DataGridView.

Update

Modifies existing employee information.

Delete

Deletes an employee record from the database.

Database Connectivity

The application uses ADO.NET for SQL Server connectivity.

Main ADO.NET components used:

SqlConnection
SqlCommand
SqlDataAdapter
DataTable

The database connection is configured using App.config.

Printing

The application provides employee information printing using:

PrintDocument
PrintPreviewDialog
Exception Handling

Exception handling is implemented using try-catch blocks to handle database and runtime errors and provide appropriate error messages.

Learning Outcomes

Through this project, I gained practical experience in:

C#
Object-Oriented Programming
.NET Windows Forms
ADO.NET
SQL Server
SQL Queries
CRUD Operations
DataGridView
Exception Handling
Input Validation
2-Tier Architecture
Git and GitHub
Developer

Prajakta Patil
