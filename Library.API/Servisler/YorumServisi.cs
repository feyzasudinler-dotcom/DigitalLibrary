using Kutuphane.VeriErisimi;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.API.Servisler;

public class YorumServisi
{
    private readonly LibraryDbContext _context;

    public YorumServisi(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Yorum>> TumunuGetirAsync()
    {
        return await _context.Yorumlar.ToListAsync();
    }

    public async Task<Yorum?> IdIleGetirAsync(int id)
    {
        return await _context.Yorumlar.FindAsync(id);
    }

    public async Task<Yorum> EkleAsync(Yorum yorum)
    {
        _context.Yorumlar.Add(yorum);
        await _context.SaveChangesAsync();
        return yorum;
    }

    public async Task<bool> GuncelleAsync(int id, Yorum guncelYorum)
    {
        var mevcutYorum = await _context.Yorumlar.FindAsync(id);
        if (mevcutYorum is null)
            return false;

        mevcutYorum.KitapId = guncelYorum.KitapId;
        mevcutYorum.UyeId = guncelYorum.UyeId;
        mevcutYorum.YorumMetni = guncelYorum.YorumMetni;
        mevcutYorum.Puan = guncelYorum.Puan;
        mevcutYorum.OlusturulmaTarihi = guncelYorum.OlusturulmaTarihi;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var yorum = await _context.Yorumlar.FindAsync(id);
        if (yorum is null)
            return false;

        _context.Yorumlar.Remove(yorum);
        await _context.SaveChangesAsync();
        return true;
    }
}