using Library.API.Servisler;
using Library.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class YorumController : ControllerBase
{
    private readonly YorumServisi _yorumServisi;

    public YorumController(YorumServisi yorumServisi)
    {
        _yorumServisi = yorumServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<Yorum>>> TumunuGetir()
    {
        var yorumlar = await _yorumServisi.TumunuGetirAsync();
        return Ok(yorumlar);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Yorum>> IdIleGetir(int id)
    {
        var yorum = await _yorumServisi.IdIleGetirAsync(id);
        if (yorum is null)
            return NotFound();

        return Ok(yorum);
    }

    [HttpPost]
    public async Task<ActionResult<Yorum>> Ekle(Yorum yorum)
    {
        var eklenen = await _yorumServisi.EkleAsync(yorum);
        return CreatedAtAction(nameof(IdIleGetir), new { id = eklenen.Id }, eklenen);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, Yorum guncelYorum)
    {
        var guncellendi = await _yorumServisi.GuncelleAsync(id, guncelYorum);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var silindi = await _yorumServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}