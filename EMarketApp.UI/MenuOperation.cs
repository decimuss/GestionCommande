using EMarketApp.DAL.Models;
using System.Globalization;

internal static class MenuOperation
{
    public static async Task RunAsync(ProductRepository repo)
    {
        if (repo == null) throw new ArgumentNullException(nameof(repo));

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Product Menu ===");
            Console.WriteLine("1) List products");
            Console.WriteLine("2) Add product");
            Console.WriteLine("3) Update product");
            Console.WriteLine("4) Delete product (soft)");
            Console.WriteLine("5) Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    await ListProductsAsync(repo);
                    break;
                case "2":
                    await AddProductAsync(repo);
                    break;
                case "3":
                    await UpdateProductAsync(repo);
                    break;
                case "4":
                    await DeleteProductAsync(repo);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private static async Task ListProductsAsync(ProductRepository repo)
    {
        var products = await repo.GetAllAsync();
        if (products.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }

        Console.WriteLine("Id | Name | Price | Stock | Category | IsActive");
        foreach (var p in products)
        {
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price:C} | {p.StockQuantity} | {p.Category} | {p.IsActive}");
        }
    }

    private static async Task AddProductAsync(ProductRepository repo)
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? string.Empty;

        Console.Write("Description: ");
        var desc = Console.ReadLine();

        Console.Write("Price: ");
        var priceText = Console.ReadLine() ?? "0";
        decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price);

        Console.Write("Stock quantity: ");
        var stockText = Console.ReadLine() ?? "0";
        int.TryParse(stockText, out var stock);

        Console.Write("Category: ");
        var category = Console.ReadLine() ?? string.Empty;

        Console.Write("Barcode (optional): ");
        var barcode = Console.ReadLine();

        var product = new Product
        {
            Name = name,
            Description = desc,
            Price = price,
            StockQuantity = stock,
            Category = category,
            Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode,
            IsActive = true
        };

        var added = await repo.AddAsync(product);
        Console.WriteLine($"Product added with Id {added.Id}.");
    }

    private static async Task UpdateProductAsync(ProductRepository repo)
    {
        Console.Write("Product Id to update: ");
        var idText = Console.ReadLine() ?? "";
        if (!int.TryParse(idText, out var id))
        {
            Console.WriteLine("Invalid id.");
            return;
        }

        var existing = await repo.GetByIdAsync(id);
        if (existing == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.WriteLine($"Updating product {existing.Id} - {existing.Name}");
        Console.Write("New name (leave blank to keep): ");
        var name = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(name)) existing.Name = name;

        Console.Write("New description (leave blank to keep): ");
        var desc = Console.ReadLine();
        if (!string.IsNullOrEmpty(desc)) existing.Description = desc;

        Console.Write($"New price (current {existing.Price}): ");
        var priceText = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(priceText) && decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            existing.Price = price;

        Console.Write($"New stock (current {existing.StockQuantity}): ");
        var stockText = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(stockText) && int.TryParse(stockText, out var stock))
            existing.StockQuantity = stock;

        Console.Write($"New category (current {existing.Category}): ");
        var category = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(category)) existing.Category = category;

        Console.Write($"New barcode (current {existing.Barcode ?? "(none)"}): ");
        var barcode = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(barcode)) existing.Barcode = barcode;

        Console.Write($"Is active? (y/n, current {(existing.IsActive ? "y" : "n")}): ");
        var active = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(active)) existing.IsActive = active.Trim().ToLowerInvariant().StartsWith("y");

        var ok = await repo.UpdateAsync(existing);
        Console.WriteLine(ok ? "Product updated." : "Update failed.");
    }

    private static async Task DeleteProductAsync(ProductRepository repo)
    {
        Console.Write("Product Id to delete: ");
        var idText = Console.ReadLine() ?? "";
        if (!int.TryParse(idText, out var id))
        {
            Console.WriteLine("Invalid id.");
            return;
        }

        var ok = await repo.DeleteAsync(id);
        Console.WriteLine(ok ? "Product soft-deleted." : "Product not found or already deleted.");
    }
}
