using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UyeControllers : ControllerBase
{
    private readonly UyeServisi _uyeServisi;

    public UyeControllers(UyeServisi uyeServisi)
    {
        _uyeServisi = uyeServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _uyeServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _uyeServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(UyeOlusturDto dto)
    {
        var olusan = await _uyeServisi.EkleAsync(dto);
        return Ok(olusan);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UyeGuncelleDto dto)
    {
        var guncellendi = await _uyeServisi.GuncelleAsync(dto);
        if (!guncellendi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _uyeServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}