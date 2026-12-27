# Pharmacy Inventory Management System

A C# console application for managing a small pharmacy inventory. The project focuses on fundamental C# programming concepts, including arrays, loops, methods, conditional statements, input validation, and separating application responsibilities across files.

## Features

The application provides the following 10 menu options:

1. **Display All Products** – Show every registered product and its price and stock quantity.
2. **Display Products in Reverse** – Display products in reverse registration order.
3. **Search for a Product** – Find a product by name. The search is case-insensitive.
4. **Display Total Inventory Value** – Calculate the total value of the inventory using `price × stock quantity` for each product.
5. **Display Total Stock Quantity** – Calculate the combined stock quantity of all products.
6. **Find the Highest-Priced Product** – Display the product or products with the highest price.
7. **Find the Lowest-Priced Product** – Display the product or products with the lowest price.
8. **Display Low-Stock Products** – Display products with fewer than 5 units in stock.
9. **Update Product Stock** – Find a product and update its stock quantity.
10. **Exit** – Close the application.

## Project Structure

```text
PharmacyInventorySystem/
├── Core/
│   ├── InputHelper.cs
│   ├── ProductData.cs
│   └── ProductHelper.cs
├── Features/
│   ├── DisplayProducts.cs
│   ├── DisplayProductsReverse.cs
│   ├── InventoryReports.cs
│   ├── RegisterProducts.cs
│   ├── SearchProduct.cs
│   └── UpdateStock.cs
├── Program.cs
├── PharmacyInventorySystem.csproj
├── PharmacyInventorySystem.slnx
├── .gitignore
└── README.md
```

### Code Organization

- **Core** contains shared product data and helper methods for input, validation, searching, and displaying product information.
- **Features** contains the individual inventory operations.
- **Program.cs** initializes the product arrays, registers products, and controls the main menu.

## Requirements

- .NET 11 SDK (the project currently targets `net11.0`).
- A code editor or IDE that supports C# and .NET, such as Visual Studio or Visual Studio Code.

## How to Run

1. Clone or download this repository.
2. Open a terminal in the directory containing `PharmacyInventorySystem.csproj`.
3. Restore dependencies and build the project:

   ```bash
   dotnet restore
   dotnet build
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Enter the number of products, then provide each product's name, price, and stock quantity.
6. Use the numbered menu to access the inventory features.

## Input Validation

The application validates user input to help prevent invalid entries:

- Product count must be at least 1.
- Product names cannot be empty or consist only of whitespace.
- Duplicate product names are rejected (case-insensitive comparison).
- Product prices must be greater than zero.
- Stock quantities cannot be negative.
- Menu selections must be within the displayed range.
- Confirmation prompts accept `Y` or `N`.

## Current Scope

This is a learning project built with arrays and static helper methods. Product data is held in memory while the application is running and is not saved to a database or file. Data is reset when the application closes.

## Author

**El-Shennawy**

GitHub: [@elshenawy-dev](https://github.com/elshenawy-dev)

---

*Built as a C# learning project to practice programming fundamentals through a practical pharmacy inventory scenario.*

## Screenshots

### Project Structure

![Project structure](docs/screenshots/project-structure.webp)

### Application Registration Flow

![Application registration flow](docs/screenshots/registration-flow.webp)

> The screenshots show the current project organization and the initial product-registration flow. Additional screenshots of the main menu, reports, search, and stock updates can be added later for a more complete showcase.
