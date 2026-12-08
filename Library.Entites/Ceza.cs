namespace Library.Entities;

public class Ceza
{
    public int Id { get; set; }
    public decimal Tutar { get; set; }
    public bool OdendiMi { get; set; } = false;
    public DateTime KesilmeTarihi { get; set; } = DateTime.Now;

    public int OduncId { get; set; }
    public Odunc? Odunc { get; set; }
}