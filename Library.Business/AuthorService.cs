using Library.DataAccess;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Business;

public class AuthorService
{
    private readonly LibraryDbContext _context;

    public AuthorService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Yazar>> GetAllAsync()
    {
        return await _context.Authors.ToListAsync();
    }

    public async Task<Yazar?> GetByIdAsync(int id)
    {
        return await _context.Authors.FindAsync(id);
    }

    public async Task<Yazar> AddAsync(Yazar author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

    public async Task<bool> UpdateAsync(int id, Yazar updatedAuthor)
    {
        var existingAuthor = await _context.Authors.FindAsync(id);
        if (existingAuthor is null)
            return false;

        existingAuthor.FirstName = updatedAuthor.FirstName;
        existingAuthor.LastName = updatedAuthor.LastName;
        existingAuthor.Biography = updatedAuthor.Biography;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return false;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }
}