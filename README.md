# C# CRUD Application with MySQL

This is a simple console application that demonstrates CRUD operations using Entity Framework Core with MySQL.

## Prerequisites

- .NET 10.0 SDK
- MySQL Server running
- A database named `c#_crud` with a table `user` containing columns: `user_id` (int, primary key), `name` (varchar), `email` (varchar)

## Setup

1. Ensure MySQL is running on localhost:3306 with user root and no password. Update the connection string in `AppDbContext.cs` if different.
2. Create the database and table in MySQL:
   ```sql
   CREATE DATABASE `c#_crud`;
   USE `c#_crud`;
   CREATE TABLE `user` (
       `user_id` INT AUTO_INCREMENT PRIMARY KEY,
       `name` VARCHAR(100),
       `email` VARCHAR(100)
   );
   ```
3. Build and run the application: `dotnet run`

## Usage

The application provides a menu-driven interface to perform CRUD operations on the `user` table.

- **Create**: Add a new user (enter name and email)
- **Read**: List all users
- **Update**: Modify an existing user by user_id (update name and email)
- **Delete**: Remove a user by user_id
- **Exit**: Quit the application

## Notes

- The application connects to the existing `user` table in your database.
- Handle null inputs carefully in a production app.