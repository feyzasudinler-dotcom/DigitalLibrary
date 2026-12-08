using System.Text.Json.Serialization;

namespace Library.Entities;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }

    [JsonIgnore]
    public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
}