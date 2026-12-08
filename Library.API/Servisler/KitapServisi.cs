using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class KitapServisi
{
    private readonly LibraryDbContext _context;

    public KitapServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<KitapListeleDto>> TumunuGetirAsync()
    {
        return await _context.Kitaplar
            .AsNoTracking()
            .Select(k => new KitapListeleDto
            {
                Id = k.Id,
                Ad = k.Ad,
                KategoriId = k.KategoriId,
                KategoriAd = k.Kategori != null ? k.Kategori.Ad : null,
                YayineviId = k.YayineviId,
                YayineviAd = k.Yayinevi != null ? k.Yayinevi.Ad : null,
                StokAdedi = k.Stok
            })
            .ToListAsync();
    }

    public async Task<KitapListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Kitaplar
            .AsNoTracking()
            .Where(k => k.Id == id)
            .Select(k => new KitapListeleDto
            {
                Id = k.Id,
                Ad = k.Ad,
                KategoriId = k.KategoriId,
                KategoriAd = k.Kategori != null ? k.Kategori.Ad : null,
                YayineviId = k.YayineviId,
                YayineviAd = k.Yayinevi != null ? k.Yayinevi.Ad : null,
                StokAdedi = k.Stok
            })
            .FirstOrDefaultAsync();
    }

    public async Task<KitapListeleDto> EkleAsync(KitapOlusturDto dto)
    {
        var kitap = new Kitap
        {
            Ad = dto.Ad,
            KategoriId = dto.KategoriId,
            YayineviId = dto.YayineviId,
            Stok = dto.StokAdedi
        };

        if (dto.YazarIdler != null && dto.YazarIdler.Count > 0)
        {
            foreach (var yazarId in dto.YazarIdler.Distinct())
            {
                kitap.KitapYazarlar.Add(new KitapYazar
                {
                    YazarId = yazarId
                });
            }
        }

        _context.Kitaplar.Add(kitap);
        await _context.SaveChangesAsync();

        var kategoriAd = await _context.Kategoriler
            .Where(x => x.Id == kitap.KategoriId)
            .Select(x => x.Ad)
            .FirstOrDefaultAsync();

        var yayineviAd = await _context.Yayinevleri
            .Where(x => x.Id == kitap.YayineviId)
            .Select(x => x.Ad)
            .FirstOrDefaultAsync();

        return new KitapListeleDto
        {
            Id = kitap.Id,
            Ad = kitap.Ad,
            KategoriId = kitap.KategoriId,
            KategoriAd = kategoriAd,
            YayineviId = kitap.YayineviId,
            YayineviAd = yayineviAd,
            StokAdedi = kitap.Stok
        };
    }

    public async Task<bool> GuncelleAsync(KitapGuncelleDto dto)
    {
        var kitap = await _context.Kitaplar
            .Include(k => k.KitapYazarlar)
            .FirstOrDefaultAsync(k => k.Id == dto.Id);

        if (kitap == null)
            return false;

        kitap.Ad = dto.Ad;
        kitap.KategoriId = dto.KategoriId;
        kitap.YayineviId = dto.YayineviId;
        kitap.Stok = dto.StokAdedi;

        if (dto.YazarIdler != null)
        {
            kitap.KitapYazarlar.Clear();
            foreach (var yazarId in dto.YazarIdler.Distinct())
            {
                kitap.KitapYazarlar.Add(new KitapYazar
                {
                    KitapId = kitap.Id,
                    YazarId = yazarId
                });
            }
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var kitap = await _context.Kitaplar.FindAsync(id);
        if (kitap == null)
            return false;

        _context.Kitaplar.Remove(kitap);
        await _context.SaveChangesAsync();
        return true;
    }
}