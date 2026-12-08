using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KategoriController : ControllerBase
{
    private readonly KategoriServisi _kategoriServisi;

    public KategoriController(KategoriServisi kategoriServisi)
    {
        _kategoriServisi = kategoriServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _kategoriServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _kategoriServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(KategoriOlusturDto dto)
    {
        var eklenen = await _kategoriServisi.EkleAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = eklenen.Id }, eklenen);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, KategoriGuncelleDto dto)
    {
        dto.Id = id;
        var guncellendi = await _kategoriServisi.GuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _kategoriServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}