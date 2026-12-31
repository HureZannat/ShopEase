# ShopEase - Online Shopping Management System

## Project Overview

ShopEase is an Online Shopping Management System developed using C# Windows Forms and Microsoft SQL Server. The project demonstrates user authentication, role-based access, account registration, and user management.

## Technologies Used

- C#
- .NET Windows Forms
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio
- ADO.NET
- Object-Oriented Programming (OOP)

## Main Features

### 1. User Authentication
- Login using username and password.
- Password hashing using SHA-256.
- Role-based dashboard access.
- Login attempt restriction.

### 2. User Registration
- Customer registration.
- ShopOwner registration.
- Username and email checking.
- Shop information registration.
- Pending approval for ShopOwner accounts.

### 3. SuperAdmin Dashboard
- View registered users.
- Search users.
- Filter users by role and status.
- Approve pending accounts.
- Suspend accounts.

### 4. ShopOwner Dashboard
- ShopOwner login.
- Display welcome information.
- Logout functionality.

### 5. Customer Dashboard
- Customer login.
- Display welcome information.
- Logout functionality.

## Database Information

Database Name: ShopEaseDB

Main Tables:

- Users
- Shops
- Categories
- Products
- Orders
- OrderItems
- Reviews

The SQL database schema is included in this repository.

## Project Structure

- Data: Database connection and repository classes.
- Forms: Login, registration, and dashboard forms.
- Models: User and role-related classes.
- Utils: Password hashing and session management.

## How to Run the Project

1. Open the ShopEase solution in Visual Studio.
2. Execute the ShopEaseDB.sql script in SQL Server Management Studio.
3. Check the database connection string in App.config.
4. Build the solution.
5. Run the project.

## ## Screenshots

All project screenshots are available here:

## Screenshots

All project screenshots are available here:
https://github.com/HureZannat/ShopEase/tree/main/screenshots

## Demonstration Video

Video link: https://drive.google.com/file/d/1NIa-g-Dan2dD_ZfU1vfPKu4JjU1Z-yjZ/view?usp=sharing

## Developed For

OOP2 Lab 09

## Developer

Hure Jannat
