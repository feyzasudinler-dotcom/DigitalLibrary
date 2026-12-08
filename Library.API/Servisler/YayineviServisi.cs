using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class YayineviServisi
{
    private readonly LibraryDbContext _context;

    public YayineviServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<YayineviListeleDto>> TumunuGetirAsync()
    {
        return await _context.Yayinevleri
            .AsNoTracking()
            .Select(y => new YayineviListeleDto
            {
                Id = y.Id,
                Ad = y.Ad,
                Adres = y.Ulke
            })
            .ToListAsync();
    }

    public async Task<YayineviListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Yayinevleri
            .AsNoTracking()
            .Where(y => y.Id == id)
            .Select(y => new YayineviListeleDto
            {
                Id = y.Id,
                Ad = y.Ad,
                Adres = y.Ulke
            })
            .FirstOrDefaultAsync();
    }

    public async Task<YayineviListeleDto> EkleAsync(YayineviOlusturDto dto)
    {
        var yayinevi = new Yayinevi
        {
            Ad = dto.Ad,
            Ulke = dto.Adres ?? string.Empty
        };

        _context.Yayinevleri.Add(yayinevi);
        await _context.SaveChangesAsync();

        return new YayineviListeleDto
        {
            Id = yayinevi.Id,
            Ad = yayinevi.Ad,
            Adres = yayinevi.Ulke
        };
    }

    public async Task<bool> GuncelleAsync(YayineviGuncelleDto dto)
    {
        var yayinevi = await _context.Yayinevleri.FindAsync(dto.Id);
        if (yayinevi == null)
            return false;

        yayinevi.Ad = dto.Ad;
        yayinevi.Ulke = dto.Adres ?? string.Empty;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var yayinevi = await _context.Yayinevleri.FindAsync(id);
        if (yayinevi == null)
            return false;

        _context.Yayinevleri.Remove(yayinevi);
        await _context.SaveChangesAsync();
        return true;
    }
}