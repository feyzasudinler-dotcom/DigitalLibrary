using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class YazarServisi
{
    private readonly LibraryDbContext _context;

    public YazarServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<YazarListeleDto>> TumunuGetirAsync()
    {
        return await _context.Yazarlar
            .AsNoTracking()
            .Select(y => new YazarListeleDto
            {
                Id = y.Id,
                AdSoyad = $"{y.Ad} {y.Soyad}".Trim(),
                Biyografi = y.Biyografi
            })
            .ToListAsync();
    }

    public async Task<YazarListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Yazarlar
            .AsNoTracking()
            .Where(y => y.Id == id)
            .Select(y => new YazarListeleDto
            {
                Id = y.Id,
                AdSoyad = $"{y.Ad} {y.Soyad}".Trim(),
                Biyografi = y.Biyografi
            })
            .FirstOrDefaultAsync();
    }

    public async Task<YazarListeleDto> EkleAsync(YazarOlusturDto dto)
    {
        var parcalar = dto.AdSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var ad = parcalar.Length > 0 ? parcalar[0] : string.Empty;
        var soyad = parcalar.Length > 1 ? parcalar[1] : string.Empty;

        var yazar = new Yazar
        {
            Ad = ad,
            Soyad = soyad,
            Biyografi = dto.Biyografi
        };

        _context.Yazarlar.Add(yazar);
        await _context.SaveChangesAsync();

        return new YazarListeleDto
        {
            Id = yazar.Id,
            AdSoyad = $"{yazar.Ad} {yazar.Soyad}".Trim(),
            Biyografi = yazar.Biyografi
        };
    }

    public async Task<bool> GuncelleAsync(YazarGuncelleDto dto)
    {
        var yazar = await _context.Yazarlar.FindAsync(dto.Id);
        if (yazar == null)
            return false;

        var parcalar = dto.AdSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        yazar.Ad = parcalar.Length > 0 ? parcalar[0] : string.Empty;
        yazar.Soyad = parcalar.Length > 1 ? parcalar[1] : string.Empty;
        yazar.Biyografi = dto.Biyografi;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var yazar = await _context.Yazarlar.FindAsync(id);
        if (yazar == null)
            return false;

        _context.Yazarlar.Remove(yazar);
        await _context.SaveChangesAsync();
        return true;
    }
}