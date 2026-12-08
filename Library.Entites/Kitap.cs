using System;
using System.Text.Json.Serialization;

namespace Library.Entities;

public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int BasimYili { get; set; }
    public int Stok { get; set; }

    public int KategoriId { get; set; }
    public int YayineviId { get; set; }

    public Kategori? Kategori { get; set; }
    public Yayinevi? Yayinevi { get; set; }

    [JsonIgnore]
    public ICollection<KitapYazar> KitapYazarlar { get; set; } = new List<KitapYazar>();
    [JsonIgnore]
    public ICollection<Odunc> Oduncler { get; set; } = new List<Odunc>();
    [JsonIgnore]
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    [JsonIgnore]
    public ICollection<Yorum> Yorumlar { get; set; } = new List<Yorum>();
}