namespace Library.Entities;

public class Rezervasyon
{
    public int Id { get; set; }
    public DateTime RezervasyonTarihi { get; set; } = DateTime.Now;
    public string Durum { get; set; } = "Aktif";

    public int KitapId { get; set; }
    public int UyeId { get; set; }

    public Kitap? Kitap { get; set; }
    public Uye? Uye { get; set; }
}