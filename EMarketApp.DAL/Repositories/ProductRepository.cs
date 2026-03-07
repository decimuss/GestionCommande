using EMarketApp.DAL.Models;
using Microsoft.EntityFrameworkCore;

public class ProductRepository
{
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .Where(p => !p.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Products
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));

        product.CreatedAt = DateTime.UtcNow;
        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));

        var existing = await _db.Products.FirstOrDefaultAsync(p => p.Id == product.Id && !p.IsDeleted, cancellationToken);
        if (existing == null) return false;

        // Map updatable fields
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.Category = product.Category;
        existing.Barcode = product.Barcode;
        existing.IsActive = product.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        _db.Products.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Soft delete
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
        if (existing == null) return false;

        existing.IsDeleted = true;
        existing.UpdatedAt = DateTime.UtcNow;
        _db.Products.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Optional: hard delete
    public async Task<bool> HardDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (existing == null) return false;

        _db.Products.Remove(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}