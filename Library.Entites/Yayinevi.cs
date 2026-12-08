using System.Text.Json.Serialization;

namespace Library.Entities;

public class Yayinevi
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Ulke { get; set; } = string.Empty;
    public int KurulusYili { get; set; }

    [JsonIgnore]
    public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
}