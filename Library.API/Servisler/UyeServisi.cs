using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class UyeServisi
{
    private readonly LibraryDbContext _context;

    public UyeServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<UyeListeleDto>> TumunuGetirAsync()
    {
        return await _context.Uyeler
            .AsNoTracking()
            .Select(u => new UyeListeleDto
            {
                Id = u.Id,
                AdSoyad = $"{u.Ad} {u.Soyad}".Trim(),
                Eposta = u.Eposta,
                Telefon = u.Telefon
            })
            .ToListAsync();
    }

    public async Task<UyeListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Uyeler
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UyeListeleDto
            {
                Id = u.Id,
                AdSoyad = $"{u.Ad} {u.Soyad}".Trim(),
                Eposta = u.Eposta,
                Telefon = u.Telefon
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UyeListeleDto> EkleAsync(UyeOlusturDto dto)
    {
        var parcalar = dto.AdSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var ad = parcalar.Length > 0 ? parcalar[0] : string.Empty;
        var soyad = parcalar.Length > 1 ? parcalar[1] : string.Empty;

        var uye = new Uye
        {
            Ad = ad,
            Soyad = soyad,
            Eposta = dto.Eposta,
            Telefon = dto.Telefon ?? string.Empty
        };

        _context.Uyeler.Add(uye);
        await _context.SaveChangesAsync();

        return new UyeListeleDto
        {
            Id = uye.Id,
            AdSoyad = $"{uye.Ad} {uye.Soyad}".Trim(),
            Eposta = uye.Eposta,
            Telefon = uye.Telefon
        };
    }

    public async Task<bool> GuncelleAsync(UyeGuncelleDto dto)
    {
        var uye = await _context.Uyeler.FindAsync(dto.Id);
        if (uye == null)
            return false;

        var parcalar = dto.AdSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        uye.Ad = parcalar.Length > 0 ? parcalar[0] : string.Empty;
        uye.Soyad = parcalar.Length > 1 ? parcalar[1] : string.Empty;
        uye.Eposta = dto.Eposta;
        uye.Telefon = dto.Telefon ?? string.Empty;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var uye = await _context.Uyeler.FindAsync(id);
        if (uye == null)
            return false;

        _context.Uyeler.Remove(uye);
        await _context.SaveChangesAsync();
        return true;
    }
}