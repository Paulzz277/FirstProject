using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

// =======================================================================================================================
// json filesS
// =======================================================================================================================
List<Product> Products = File.Exists("products.json")
    ? JsonSerializer.Deserialize<List<Product>>(File.ReadAllText("products.json"))
    : new List<Product>();

List<Employee> Employees = File.Exists("employees.json")
    ? JsonSerializer.Deserialize<List<Employee>>(File.ReadAllText("employees.json"))
    : new List<Employee>();

List<MovementHistory> Movements = File.Exists("movements.json")
    ? JsonSerializer.Deserialize<List<MovementHistory>>(File.ReadAllText("movements.json"))
    : new List<MovementHistory>();

// =======================================================================================================================
// use for saving data
// =======================================================================================================================
void SaveProducts() => File.WriteAllText("products.json", JsonSerializer.Serialize(Products, new JsonSerializerOptions { WriteIndented = true }));
void SaveEmployees() => File.WriteAllText("employees.json", JsonSerializer.Serialize(Employees, new JsonSerializerOptions { WriteIndented = true }));
void SaveMovements() => File.WriteAllText("movements.json", JsonSerializer.Serialize(Movements, new JsonSerializerOptions { WriteIndented = true }));

void AddMovement(int code, string name, int qty, string type, string performedBy)
{
    Movements.Add(new MovementHistory
    {
        ProductCode = code,
        ProductName = name,
        QuantityChanged = qty,
        MovementType = type,
        Timestamp = DateTime.Now,
        PerformedBy = performedBy
    });
    SaveMovements();
}

// =======================================================================================================================
// Design 
// =======================================================================================================================
void PrintHeader(string title)
{
    Console.WriteLine("===============================================");
    Console.WriteLine($"          {title}");
    Console.WriteLine("===============================================");
}

void PrintProductList()
{
    PrintHeader("Products");
    Console.WriteLine($"{"Code",-10}  {"Name",-25} {"Qty",5}");
    Console.WriteLine("===============================================");
    foreach (var p in Products)
    {
        Console.WriteLine($"{p.Code,-10}    {p.Name,-25}    {p.Qty,5}");
    }
    Console.WriteLine("===============================================");
}

void PrintEmployeeList()
{
    PrintHeader("Employees");
    Console.WriteLine($"{"ID",-10}  {"Name",-25} {"Position",15}");
    Console.WriteLine("===============================================");
    foreach (var e in Employees)
    {
        Console.WriteLine($"{e.Id,-10}    {e.Name,-25}    {e.Position,15}");
    }
    Console.WriteLine("===============================================");
}

void PrintMovementLog()
{
    PrintHeader("Movement History Log");
    Console.WriteLine($"{"Timestamp",-25} {"Type",-15} {"Code",-10} {"Name",-25} {"Qty",-5} {"By",-15}");
    Console.WriteLine("==========================================================================================");
    foreach (var m in Movements.OrderByDescending(x => x.Timestamp))
    {
        Console.WriteLine($"{m.Timestamp,-25:yyyy-MM-dd HH:mm:ss} {m.MovementType,-15} {m.ProductCode,-10} {m.ProductName,-25} {m.QuantityChanged,5} {m.PerformedBy,-15}");
    }
    Console.WriteLine("==========================================================================================");
}

// =======================================================================================================================
// Ask for Employee ID before main menu
// =======================================================================================================================
Employee currentEmployee = null;
while (currentEmployee == null)
{
    Console.Write("Enter your Employee ID: ");
    if (int.TryParse(Console.ReadLine(), out int empId))
    {
        currentEmployee = Employees.FirstOrDefault(e => e.Id == empId);
        if (currentEmployee == null)
            Console.WriteLine("Employee ID not found. Try again.");
    }
    else
    {
        Console.WriteLine("Invalid input. Must be a number.");
    }
}

Console.WriteLine($"Welcome, {currentEmployee.Name} ({currentEmployee.Position})!");
Console.WriteLine("Press Enter to continue...");
Console.ReadLine();
Console.Clear();

// =======================================================================================================================
// Use for loop to keep the application running until user decides to exit
// =======================================================================================================================
while (true)
{
    PrintHeader("Warehouse Inventory Tracker - Est.2026");
    Console.WriteLine("1. Add/Update Products");
    Console.WriteLine("2. Track Stock In/Out");
    Console.WriteLine("3. Employee Management");
    Console.WriteLine("4. Search Product");
    Console.WriteLine("5. Movement History Log");
    Console.WriteLine("0. Exit");
    Console.WriteLine("================================================");
    Console.Write("Choose your preferred option: ");

    if (!int.TryParse(Console.ReadLine(), out int option))
    {
        Console.WriteLine("Invalid input. Must be a number.");
        continue;
    }

    Console.Clear();

    // =======================================================================================================================
    //  Add and Update Products
    // =======================================================================================================================
    if (option == 1)
    {
        PrintProductList();
        Console.WriteLine("1. Add New Product");
        Console.WriteLine("2. Update Product");
        Console.WriteLine("0. Back");
        Console.Write("Choice: ");
        if (!int.TryParse(Console.ReadLine(), out int pOpt)) continue;

        if (pOpt == 1)
        {
            Console.Write("Enter Product Code: ");
            if (!int.TryParse(Console.ReadLine(), out int code))
            {
                Console.WriteLine("Invalid Code. Must be a number.");
                continue;
            }
            if (Products.Any(p => p.Code == code))
            {
                Console.WriteLine("Duplicate Code detected. Product not added.");
                continue;
            }

            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();
            if (Products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Duplicate Name detected. Product not added.");
                continue;
            }

            Console.Write("Enter Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty))
            {
                Console.WriteLine("Invalid Quantity. Must be a number.");
                continue;
            }

            Products.Add(new Product { Code = code, Name = name, Qty = qty });
            SaveProducts();
            AddMovement(code, name, qty, "Added", currentEmployee.Name);

            Console.WriteLine("Product added successfully!");
        }
        else if (pOpt == 2)
        {
            Console.Write("Enter Product Code to update: ");
            if (!int.TryParse(Console.ReadLine(), out int code)) continue;
            var product = Products.FirstOrDefault(p => p.Code == code);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                continue;
            }

            Console.Write($"Current Name ({product.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName) && !Products.Any(p => p.Name.Equals(newName, StringComparison.OrdinalIgnoreCase) && p.Code != code))
            {
                product.Name = newName;
            }

            Console.Write($"Current Qty ({product.Qty}): ");
            string qtyInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(qtyInput) && int.TryParse(qtyInput, out int newQty))
            {
                int change = newQty - product.Qty;
                product.Qty = newQty;
                AddMovement(product.Code, product.Name, change, "Updated", currentEmployee.Name);
            }

            SaveProducts();
            Console.WriteLine("Product updated successfully!");
        }
    }
    // =======================================================================================================================
    // Stock In/Out
    // =======================================================================================================================
    else if (option == 2)
    {
        Console.WriteLine("1. Stock In");
        Console.WriteLine("2. Stock Out");
        Console.WriteLine("0. Back");
        Console.Write("Choice: ");
        if (!int.TryParse(Console.ReadLine(), out int sOpt)) continue;

        Console.Write("Enter Product Code: ");
        if (!int.TryParse(Console.ReadLine(), out int code)) continue;
        var product = Products.FirstOrDefault(p => p.Code == code);
        if (product == null)
        {
            Console.WriteLine("Product not found.");
            continue;
        }

        Console.Write("Enter Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int qty))
        {
            Console.WriteLine("Invalid Quantity. Must be a number.");
            continue;
        }

        if (sOpt == 1)
        {
            product.Qty += qty;
            AddMovement(product.Code, product.Name, qty, "Stock In", currentEmployee.Name);
            Console.WriteLine("Stock In Successful!");
        }
        else if (sOpt == 2)
        {
            if (qty > product.Qty)
            {
                Console.WriteLine("Insufficient stock.");
                continue;
            }
            product.Qty -= qty;
            AddMovement(product.Code, product.Name, qty, "Stock Out", currentEmployee.Name);
            Console.WriteLine("Stock Out Successful!");
        }

        SaveProducts();
    }
    // =======================================================================================================================
    // Employee Management
    // =======================================================================================================================
    else if (option == 3)
    {
        Console.WriteLine("1. Add Employee");
        Console.WriteLine("2. Remove Employee");
        Console.WriteLine("3. Show Employees");
        Console.WriteLine("0. Back");
        Console.Write("Choice: ");
        if (!int.TryParse(Console.ReadLine(), out int eOpt)) continue;

        if (eOpt == 1)
        {
            Console.Write("Enter Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) continue;
            if (Employees.Any(e => e.Id == id))
            {
                Console.WriteLine("Duplicate ID found. Cannot add.");
                continue;
            }

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Position: ");
            string pos = Console.ReadLine();

            Employees.Add(new Employee { Id = id, Name = name, Position = pos });
            SaveEmployees();
            AddMovement(id, name, 0, "Employee Added", currentEmployee.Name);

            Console.WriteLine("Employee added successfully!");
        }
        else if (eOpt == 2)
        {
            Console.Write("Enter Employee ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) continue;
            var emp = Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) { Console.WriteLine("Employee not found."); continue; }

            Employees.Remove(emp);
            SaveEmployees();
            AddMovement(emp.Id, emp.Name, 0, "Employee Removed", currentEmployee.Name);

            Console.WriteLine("Employee removed successfully!");
        }
        else if (eOpt == 3)
        {
            PrintEmployeeList();
        }
    }
    // =======================================================================================================================
    //  Search Product
    // =======================================================================================================================
    else if (option == 4)
    {
        Console.Write("Enter Product Code to search: ");
        if (!int.TryParse(Console.ReadLine(), out int code)) continue;
        var product = Products.FirstOrDefault(p => p.Code == code);
        if (product != null)
        {
            PrintHeader("Product Found");
            Console.WriteLine($"Code: {product.Code}");
            Console.WriteLine($"Name: {product.Name}");
            Console.WriteLine($"Quantity: {product.Qty}");
        }
        else Console.WriteLine("Product not found.");
    }
    // =======================================================================================================================
    //   Movement History
    // =======================================================================================================================
    else if (option == 5)
    {
        PrintMovementLog();
    }
    // =======================================================================================================================
    //  Exit
    // =======================================================================================================================
    else if (option == 0)
    {
        Console.WriteLine("Exiting...");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option. Try again.");
    }

    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
    Console.Clear();
}

// =======================================================================================================================
// CLASSES
// =======================================================================================================================
class Product
{
    public int Code { get; set; }
    public string Name { get; set; }
    public int Qty { get; set; }
}
class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }
}
class MovementHistory
{
    public int ProductCode { get; set; }
    public string ProductName { get; set; }
    public int QuantityChanged { get; set; }
    public string MovementType { get; set; }
    public DateTime Timestamp { get; set; }
    public string PerformedBy { get; set; }
}
