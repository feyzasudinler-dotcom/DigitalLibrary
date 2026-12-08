using System.Text.Json.Serialization;

namespace Library.Entities;

public class Yazar
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string? Biyografi { get; set; }

    [JsonIgnore]
    public ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
}