using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KitapControllers : ControllerBase
{
    private readonly KitapServisi _kitapServisi;

    public KitapControllers(KitapServisi kitapServisi)
    {
        _kitapServisi = kitapServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _kitapServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _kitapServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(KitapOlusturDto dto)
    {
        var olusan = await _kitapServisi.EkleAsync(dto);
        return Ok(olusan);
    }

    [HttpPut]
    public async Task<IActionResult> Update(KitapGuncelleDto dto)
    {
        var guncellendi = await _kitapServisi.GuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _kitapServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}