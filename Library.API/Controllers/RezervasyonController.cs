using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RezervasyonControllers : ControllerBase
{
    private readonly RezervasyonServisi _rezervasyonServisi;

    public RezervasyonControllers(RezervasyonServisi rezervasyonServisi)
    {
        _rezervasyonServisi = rezervasyonServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _rezervasyonServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _rezervasyonServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RezervasyonOlusturDto dto)
    {
        var olusan = await _rezervasyonServisi.EkleAsync(dto);
        if (olusan == null)
            return BadRequest("Kitap veya uye bulunamadi.");

        return Ok(olusan);
    }

    [HttpPut("durum")]
    public async Task<IActionResult> UpdateStatus(RezervasyonDurumGuncelleDto dto)
    {
        var guncellendi = await _rezervasyonServisi.DurumGuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _rezervasyonServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}