using Library.DataAccess;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Business;

public class CategoryService
{
    private readonly LibraryDbContext _context;

    public CategoryService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Kategori>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Kategori?> GetByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task<Kategori> AddAsync(Kategori category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> UpdateAsync(int id, Kategori updatedCategory)
    {
        var existingCategory = await _context.Categories.FindAsync(id);
        if (existingCategory is null)
            return false;

        existingCategory.Name = updatedCategory.Name;
        existingCategory.Description = updatedCategory.Description;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
            return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}