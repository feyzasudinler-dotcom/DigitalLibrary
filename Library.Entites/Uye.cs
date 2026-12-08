using System;
using System.Text.Json.Serialization;

namespace Library.Entities;

public class Uye
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public DateTime UyelikTarihi { get; set; } = DateTime.Now;

    [JsonIgnore]
    public ICollection<Odunc> Oduncler { get; set; } = new List<Odunc>();
    [JsonIgnore]
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    [JsonIgnore]
    public ICollection<Yorum> Yorumlar { get; set; } = new List<Yorum>();
}