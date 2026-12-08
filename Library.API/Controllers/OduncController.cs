using Kutuphane.DTOlar;
using Library.API.Servisler;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OduncControllers : ControllerBase
{
    private readonly OduncServisi _oduncServisi;

    public OduncControllers(OduncServisi oduncServisi)
    {
        _oduncServisi = oduncServisi;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var liste = await _oduncServisi.TumunuGetirAsync();
        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kayit = await _oduncServisi.IdIleGetirAsync(id);
        if (kayit == null)
            return NotFound();

        return Ok(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Create(OduncOlusturDto dto)
    {
        var olusan = await _oduncServisi.OduncVerAsync(dto);
        if (olusan == null)
            return BadRequest("Kitap bulunamadi, stok yetersiz veya uye gecersiz.");

        return Ok(olusan);
    }

    [HttpPut("iade")]
    public async Task<IActionResult> ReturnBook(OduncIadeDto dto)
    {
        var iadeAlindi = await _oduncServisi.IadeAlAsync(dto);
        if (!iadeAlindi)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _oduncServisi.SilAsync(id);
        if (!silindi)
            return NotFound();

        return NoContent();
    }
}