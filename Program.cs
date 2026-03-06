using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UtmMarket.Application.DependencyInjection;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using UtmMarket.Infrastructure.DependencyInjection;

// 1. Configuración moderna con HostApplicationBuilder de .NET 10
var builder = Host.CreateApplicationBuilder(args);

// 2. Integrar secretos de usuario explícitamente en modo desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// 3. Registro de Capas Arquitectónicas
builder.Services.AddInfrastructureData(builder.Configuration);
builder.Services.AddApplicationUseCases();

// 4. Construcción del Host
using IHost host = builder.Build();

// 5. Orquestador de Menú y UX
await RunMenuAsync(host.Services);

async Task RunMenuAsync(IServiceProvider services)
{
    bool exit = false;
    
    while (!exit)
    {
        Console.Clear();
        Console.WriteLine("""
            =========================================
               UTM MARKET - MANAGEMENT SYSTEM (v1.0)
            =========================================
            1. List all products
            2. Find product by ID
            3. Register new product
            4. Consult sales by date
            5. Find customer by Email
            6. Register new customer
            7. Check low stock alerts
            8. Register new sale
            9. Exit
            =========================================
            """);
        Console.Write("Select an option: ");

        var choice = Console.ReadLine();

        using var scope = services.CreateScope();
        var scopedProvider = scope.ServiceProvider;

        try
        {
            switch (choice)
            {
                case "1":
                    await ListAllProducts(scopedProvider.GetRequiredService<IGetAllProductsUseCase>());
                    break;
                case "2":
                    await FindProductById(scopedProvider.GetRequiredService<IGetProductByIdUseCase>());
                    break;
                case "3":
                    await RegisterProduct(scopedProvider.GetRequiredService<ICreateProductUseCase>());
                    break;
                case "4":
                    await ConsultSalesByDate(scopedProvider.GetRequiredService<IFetchSalesByFilterUseCase>());
                    break;
                case "5":
                    await FindCustomerByEmail(scopedProvider.GetRequiredService<IFetchCustomerByEmailUseCase>());
                    break;
                case "6":
                    await RegisterCustomer(scopedProvider.GetRequiredService<ICreateCustomerUseCase>());
                    break;
                case "7":
                    await CheckLowStockAlerts(scopedProvider.GetRequiredService<ILowStockAlertUseCase>());
                    break;
                case "8":
                    await RegisterSale(scopedProvider);
                    break;
                case "9":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Press any key to try again.");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR]: {ex.Message}");
            Console.ResetColor();
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }
    }
}

#region Product Operations

async Task ListAllProducts(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- PRODUCT CATALOG ---");
    bool found = false;
    await foreach (var product in useCase.ExecuteAsync())
    {
        found = true;
        Console.WriteLine($"ID: {product.ProductID} | SKU: {product.SKU} | {product.Name} | {product.Brand} | {product.Price:C} | Stock: {product.Stock}");
    }

    if (!found) Console.WriteLine("No products found in the database.");
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task FindProductById(IGetProductByIdUseCase useCase)
{
    Console.Write("\nEnter Product ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID. Only integers are allowed.");
    }
    else
    {
        var product = await useCase.ExecuteAsync(id);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {id} not found.");
        }
        else
        {
            Console.WriteLine($"\n[FOUND]: {product.Name} ({product.Brand}) - SKU: {product.SKU}");
            Console.WriteLine($"Price: {product.Price:C} | Stock: {product.Stock}");
        }
    }
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task RegisterProduct(ICreateProductUseCase useCase)
{
    Console.WriteLine("\n--- NEW PRODUCT REGISTRATION ---");
    
    string name = ReadString("Name: ");
    string sku = ReadString("SKU: ");
    string brand = ReadString("Brand: ");
    decimal price = ReadDecimal("Price: ");
    int stock = ReadInt("Initial Stock: ");

    var product = new Product(0, name, sku, brand, price, stock);
    await useCase.ExecuteAsync(product);

    Console.WriteLine("\nProduct registered successfully!");
    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

async Task CheckLowStockAlerts(ILowStockAlertUseCase useCase)
{
    Console.WriteLine("\n--- LOW STOCK ALERTS ---");
    int threshold = ReadInt("Enter stock threshold: ");

    bool found = false;
    Console.WriteLine("\n{0,-30} | {1,-10} | {2,-5}", "Product Name", "SKU", "Stock");
    Console.WriteLine(new string('-', 50));

    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        found = true;
        Console.WriteLine("{0,-30} | {1,-10} | {2,-5}", product.Name, product.SKU, product.Stock);
    }

    if (!found) Console.WriteLine("All products are above the threshold.");
    
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

#endregion

#region Sale Operations

async Task RegisterSale(IServiceProvider sp)
{
    Console.WriteLine("\n--- REGISTER NEW SALE ---");

    string customerEmail = ReadString("Enter customer's email: ");
    int productId = ReadInt("Enter Product ID: ");
    int quantity = ReadInt("Enter quantity: ");
    
    // Resolve all necessary use cases from the provided service provider
    var createSaleUseCase = sp.GetRequiredService<ICreateSaleUseCase>();
    var fetchCustomerUseCase = sp.GetRequiredService<IFetchCustomerByEmailUseCase>();
    var getProductUseCase = sp.GetRequiredService<IGetProductByIdUseCase>();

    // 1. Fetch related entities
    var customer = await fetchCustomerUseCase.ExecuteAsync(customerEmail);
    if (customer is null)
    {
        throw new InvalidOperationException($"Customer with email '{customerEmail}' not found.");
    }

    var product = await getProductUseCase.ExecuteAsync(productId);
    if (product is null)
    {
        throw new InvalidOperationException($"Product with ID '{productId}' not found.");
    }

    // 2. Create Sale and SaleDetail objects
    var sale = new Sale(0, $"SALE-{DateTime.Now:yyyyMMddHHmmss}");
    var saleDetail = new SaleDetail(product, quantity);
    sale.Details.Add(saleDetail);
    
    // 3. Execute the use case
    var createdSale = await createSaleUseCase.ExecuteAsync(sale);
    
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nSale registered successfully! Folio: {createdSale.Folio}, Total: {createdSale.TotalSale:C}");
    Console.ResetColor();

    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}


async Task ConsultSalesByDate(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- CONSULT SALES BY DATE ---");
    DateTime startDate = ReadDate("Start Date (yyyy-mm-dd): ");
    DateTime endDate = ReadDate("End Date (yyyy-mm-dd): ");

    var filter = new SaleFilter(startDate: startDate, endDate: endDate);
    
    Console.WriteLine("\n{0,-15} | {1,-12} | {2,10}", "Folio", "Date", "Total");
    Console.WriteLine(new string('-', 45));

    bool found = false;
    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        found = true;
        Console.WriteLine("{0,-15} | {1,-12:yyyy-MM-dd} | {2,10:C}", sale.Folio, sale.SaleDate, sale.TotalSale);
    }

    if (!found) Console.WriteLine("No sales found for the selected period.");
    
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

#endregion

#region Customer Operations

async Task FindCustomerByEmail(IFetchCustomerByEmailUseCase useCase)
{
    string email = ReadString("\nEnter Customer Email: ");
    var customer = await useCase.ExecuteAsync(email);

    if (customer == null)
    {
        Console.WriteLine($"\nNo customer found with email: {email}");
    }
    else
    {
        Console.WriteLine("\n--- CUSTOMER DATA ---");
        Console.WriteLine(customer.ToString());
    }
    Console.WriteLine("\nPress any key to return...");
    Console.ReadKey();
}

async Task RegisterCustomer(ICreateCustomerUseCase useCase)
{
    Console.WriteLine("\n--- NEW CUSTOMER REGISTRATION ---");
    string fullName = ReadString("Full Name: ");
    string email = ReadString("Email: ");

    try
    {
        // El dominio valida el formato del email mediante 'field' en el setter
        var customer = new Customer(Guid.Empty, fullName, email, true);
        await useCase.ExecuteAsync(customer);
        Console.WriteLine("\nCustomer registered successfully!");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"\n[VALIDATION ERROR]: {ex.Message}");
    }

    Console.WriteLine("Press any key to return...");
    Console.ReadKey();
}

#endregion

#region Helper Methods

string ReadString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
        Console.WriteLine("Input cannot be empty.");
    }
}

decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out decimal val) && val >= 0) return val;
        Console.WriteLine("Invalid price. Must be a non-negative number.");
    }
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int val) && val >= 0) return val;
        Console.WriteLine("Invalid number. Must be a non-negative integer.");
    }
}

DateTime ReadDate(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (DateTime.TryParse(Console.ReadLine(), out DateTime val)) return val;
        Console.WriteLine("Invalid date format. Please try again (yyyy-mm-dd).");
    }
}

#endregion
