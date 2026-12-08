using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class OduncServisi
{
    private readonly LibraryDbContext _context;

    public OduncServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<OduncListeleDto>> TumunuGetirAsync()
    {
        return await _context.Oduncler
            .AsNoTracking()
            .Select(o => new OduncListeleDto
            {
                Id = o.Id,
                KitapId = o.KitapId,
                KitapAd = o.Kitap != null ? o.Kitap.Ad : null,
                UyeId = o.UyeId,
                UyeAdSoyad = o.Uye != null ? $"{o.Uye.Ad} {o.Uye.Soyad}".Trim() : null,
                AlisTarihi = o.AlisTarihi,
                SonTeslimTarihi = o.SonTeslimTarihi,
                IadeTarihi = o.IadeTarihi,
                TeslimEdildiMi = o.IadeTarihi != null
            })
            .ToListAsync();
    }

    public async Task<OduncListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Oduncler
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OduncListeleDto
            {
                Id = o.Id,
                KitapId = o.KitapId,
                KitapAd = o.Kitap != null ? o.Kitap.Ad : null,
                UyeId = o.UyeId,
                UyeAdSoyad = o.Uye != null ? $"{o.Uye.Ad} {o.Uye.Soyad}".Trim() : null,
                AlisTarihi = o.AlisTarihi,
                SonTeslimTarihi = o.SonTeslimTarihi,
                IadeTarihi = o.IadeTarihi,
                TeslimEdildiMi = o.IadeTarihi != null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<OduncListeleDto?> OduncVerAsync(OduncOlusturDto dto)
    {
        var kitap = await _context.Kitaplar.FindAsync(dto.KitapId);
        if (kitap == null || kitap.Stok <= 0)
            return null;

        var uye = await _context.Uyeler.FindAsync(dto.UyeId);
        if (uye == null)
            return null;

        kitap.Stok -= 1;

        var odunc = new Odunc
        {
            KitapId = dto.KitapId,
            UyeId = dto.UyeId,
            AlisTarihi = DateTime.Now,
            SonTeslimTarihi = dto.SonTeslimTarihi ?? DateTime.Now.AddDays(14)
        };

        _context.Oduncler.Add(odunc);
        await _context.SaveChangesAsync();

        return new OduncListeleDto
        {
            Id = odunc.Id,
            KitapId = odunc.KitapId,
            KitapAd = kitap.Ad,
            UyeId = odunc.UyeId,
            UyeAdSoyad = $"{uye.Ad} {uye.Soyad}".Trim(),
            AlisTarihi = odunc.AlisTarihi,
            SonTeslimTarihi = odunc.SonTeslimTarihi,
            IadeTarihi = odunc.IadeTarihi,
            TeslimEdildiMi = false
        };
    }

    public async Task<bool> IadeAlAsync(OduncIadeDto dto)
    {
        var odunc = await _context.Oduncler.FindAsync(dto.Id);
        if (odunc == null)
            return false;

        if (odunc.IadeTarihi == null)
        {
            odunc.IadeTarihi = dto.IadeTarihi;
            var kitap = await _context.Kitaplar.FindAsync(odunc.KitapId);
            if (kitap != null)
                kitap.Stok += 1;

            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var odunc = await _context.Oduncler.FindAsync(id);
        if (odunc == null)
            return false;

        if (odunc.IadeTarihi == null)
        {
            var kitap = await _context.Kitaplar.FindAsync(odunc.KitapId);
            if (kitap != null)
                kitap.Stok += 1;
        }

        _context.Oduncler.Remove(odunc);
        await _context.SaveChangesAsync();
        return true;
    }
}