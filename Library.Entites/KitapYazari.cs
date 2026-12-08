namespace Library.Entities;

public class KitapYazar
{
    public int KitapId { get; set; }
    public Kitap? Kitap { get; set; }

    public int YazarId { get; set; }
    public Yazar? Yazar { get; set; }
}