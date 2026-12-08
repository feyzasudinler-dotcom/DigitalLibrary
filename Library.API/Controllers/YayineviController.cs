using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class YayineviControllers : ControllerBase
{
    private readonly YayineviServisi _yayineviServisi;

    public YayineviControllers(YayineviServisi yayineviServisi)
    {
        _yayineviServisi = yayineviServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _yayineviServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _yayineviServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YayineviOlusturDto dto)
    {
        var olusan = await _yayineviServisi.EkleAsync(dto);
        return Ok(olusan);
    }

    [HttpPut]
    public async Task<IActionResult> Update(YayineviGuncelleDto dto)
    {
        var guncellendi = await _yayineviServisi.GuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _yayineviServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}