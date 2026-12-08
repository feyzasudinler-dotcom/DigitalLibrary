using Library.DataAccess;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Business;

public class BookService
{
    private readonly LibraryDbContext _context;

    public BookService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Kitap>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<Kitap?> GetByIdAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task<Kitap> AddAsync(Kitap book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(int id, Kitap updatedBook)
    {
        var existingBook = await _context.Books.FindAsync(id);
        if (existingBook is null)
            return false;

        existingBook.Title = updatedBook.Title;
        existingBook.PublishYear = updatedBook.PublishYear;
        existingBook.Stock = updatedBook.Stock;
        existingBook.CategoryId = updatedBook.CategoryId;
        existingBook.PublisherId = updatedBook.PublisherId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}