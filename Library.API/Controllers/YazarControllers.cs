using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class YazarControllers : ControllerBase
{
    private readonly YazarServisi _yazarServisi;

    public YazarControllers(YazarServisi yazarServisi)
    {
        _yazarServisi = yazarServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _yazarServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _yazarServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(YazarOlusturDto dto)
    {
        var olusan = await _yazarServisi.EkleAsync(dto);
        return Ok(olusan);
    }

    [HttpPut]
    public async Task<IActionResult> Update(YazarGuncelleDto dto)
    {
        var guncellendi = await _yazarServisi.GuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _yazarServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}