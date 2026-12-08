using Kutuphane.DTOlar;
using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class RezervasyonServisi
{
    private readonly LibraryDbContext _context;

    public RezervasyonServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<RezervasyonListeleDto>> TumunuGetirAsync()
    {
        return await _context.Rezervasyonlar
            .AsNoTracking()
            .Select(r => new RezervasyonListeleDto
            {
                Id = r.Id,
                KitapId = r.KitapId,
                KitapAd = r.Kitap != null ? r.Kitap.Ad : null,
                UyeId = r.UyeId,
                UyeAdSoyad = r.Uye != null ? $"{r.Uye.Ad} {r.Uye.Soyad}".Trim() : null,
                RezervasyonTarihi = r.RezervasyonTarihi,
                Durum = r.Durum
            })
            .ToListAsync();
    }

    public async Task<RezervasyonListeleDto?> IdIleGetirAsync(int id)
    {
        return await _context.Rezervasyonlar
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RezervasyonListeleDto
            {
                Id = r.Id,
                KitapId = r.KitapId,
                KitapAd = r.Kitap != null ? r.Kitap.Ad : null,
                UyeId = r.UyeId,
                UyeAdSoyad = r.Uye != null ? $"{r.Uye.Ad} {r.Uye.Soyad}".Trim() : null,
                RezervasyonTarihi = r.RezervasyonTarihi,
                Durum = r.Durum
            })
            .FirstOrDefaultAsync();
    }

    public async Task<RezervasyonListeleDto?> EkleAsync(RezervasyonOlusturDto dto)
    {
        var kitap = await _context.Kitaplar.FindAsync(dto.KitapId);
        var uye = await _context.Uyeler.FindAsync(dto.UyeId);
        if (kitap == null || uye == null)
            return null;

        var rezervasyon = new Rezervasyon
        {
            KitapId = dto.KitapId,
            UyeId = dto.UyeId,
            RezervasyonTarihi = DateTime.Now,
            Durum = "Aktif"
        };

        _context.Rezervasyonlar.Add(rezervasyon);
        await _context.SaveChangesAsync();

        return new RezervasyonListeleDto
        {
            Id = rezervasyon.Id,
            KitapId = rezervasyon.KitapId,
            KitapAd = kitap.Ad,
            UyeId = rezervasyon.UyeId,
            UyeAdSoyad = $"{uye.Ad} {uye.Soyad}".Trim(),
            RezervasyonTarihi = rezervasyon.RezervasyonTarihi,
            Durum = rezervasyon.Durum
        };
    }

    public async Task<bool> DurumGuncelleAsync(RezervasyonDurumGuncelleDto dto)
    {
        var rezervasyon = await _context.Rezervasyonlar.FindAsync(dto.Id);
        if (rezervasyon == null)
            return false;

        rezervasyon.Durum = dto.Durum;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var rezervasyon = await _context.Rezervasyonlar.FindAsync(id);
        if (rezervasyon == null)
            return false;

        _context.Rezervasyonlar.Remove(rezervasyon);
        await _context.SaveChangesAsync();
        return true;
    }
}