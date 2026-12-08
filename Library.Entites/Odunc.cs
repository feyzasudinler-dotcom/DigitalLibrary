using System.Text.Json.Serialization;

namespace Library.Entities;

public class Odunc
{
    public int Id { get; set; }
    public DateTime AlisTarihi { get; set; } = DateTime.Now;
    public DateTime SonTeslimTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }

    public int KitapId { get; set; }
    public int UyeId { get; set; }

    public Kitap? Kitap { get; set; }
    public Uye? Uye { get; set; }

    [JsonIgnore]
    public Ceza? Ceza { get; set; }
}