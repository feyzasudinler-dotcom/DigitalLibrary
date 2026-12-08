using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class KategoriServisi
{
    private readonly LibraryDbContext _context;

    public KategoriServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<KategoriListeleDto>> TumunuGetirAsync()
    {
        return await _context.Kategoriler
            .AsNoTracking()
            .Select(k => new KategoriListeleDto
            {
                Id = k.Id,
                Ad = k.Ad
            })
            .ToListAsync();
    }

    public async Task<KategoriListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Kategoriler
            .AsNoTracking()
            .Where(k => k.Id == id)
            .Select(k => new KategoriListeleDto
            {
                Id = k.Id,
                Ad = k.Ad
            })
            .FirstOrDefaultAsync();
    }

    public async Task<KategoriListeleDto> EkleAsync(KategoriOlusturDto dto)
    {
        var kategori = new Kategori
        {
            Ad = dto.Ad
        };

        _context.Kategoriler.Add(kategori);
        await _context.SaveChangesAsync();

        return new KategoriListeleDto
        {
            Id = kategori.Id,
            Ad = kategori.Ad
        };
    }

    public async Task<bool> GuncelleAsync(KategoriGuncelleDto dto)
    {
        var kategori = await _context.Kategoriler.FindAsync(dto.Id);
        if (kategori == null)
            return false;

        kategori.Ad = dto.Ad;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null)
            return false;

        _context.Kategoriler.Remove(kategori);
        await _context.SaveChangesAsync();
        return true;
    }
}