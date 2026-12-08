namespace Library.Entities;

public class Yorum
{
    public int Id { get; set; }
    public int Puan { get; set; }
    public string YorumMetni { get; set; } = string.Empty;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    public int KitapId { get; set; }
    public int UyeId { get; set; }

    public Kitap? Kitap { get; set; }
    public Uye? Uye { get; set; }
}