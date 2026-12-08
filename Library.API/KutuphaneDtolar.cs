namespace Kutuphane.DTOlar;

// --- KİTAP ---
public class KitapOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public int KategoriId { get; set; }
    public int YayineviId { get; set; }
    public int StokAdedi { get; set; }
    public List<int> YazarIdler { get; set; } = new();
}

public class KitapGuncelleDto : KitapOlusturDto
{
    public int Id { get; set; }
}

public class KitapListeleDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int KategoriId { get; set; }
    public string? KategoriAd { get; set; }
    public int YayineviId { get; set; }
    public string? YayineviAd { get; set; }
    public int StokAdedi { get; set; }
}

// --- YAZAR ---
public class YazarOlusturDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string? Biyografi { get; set; }
}

public class YazarGuncelleDto : YazarOlusturDto
{
    public int Id { get; set; }
}

public class YazarListeleDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Biyografi { get; set; }
}

// --- KATEGORİ ---
public class KategoriOlusturDto
{
    public string Ad { get; set; } = string.Empty;
}

public class KategoriGuncelleDto : KategoriOlusturDto
{
    public int Id { get; set; }
}

public class KategoriListeleDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

// --- YAYINEVİ ---
public class YayineviOlusturDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Adres { get; set; }
}

public class YayineviGuncelleDto : YayineviOlusturDto
{
    public int Id { get; set; }
}

public class YayineviListeleDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? Adres { get; set; }
}

// --- ÜYE ---
public class UyeOlusturDto
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string? Telefon { get; set; }
}

public class UyeGuncelleDto : UyeOlusturDto
{
    public int Id { get; set; }
}

public class UyeListeleDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string? Telefon { get; set; }
}

// --- ÖDÜNÇ ---
public class OduncOlusturDto
{
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public DateTime? SonTeslimTarihi { get; set; }
}

public class OduncIadeDto
{
    public int Id { get; set; }
    public DateTime IadeTarihi { get; set; } = DateTime.Now;
}

public class OduncListeleDto
{
    public int Id { get; set; }
    public int KitapId { get; set; }
    public string? KitapAd { get; set; }
    public int UyeId { get; set; }
    public string? UyeAdSoyad { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime? SonTeslimTarihi { get; set; }
    public DateTime? IadeTarihi { get; set; }
    public bool TeslimEdildiMi { get; set; }
}

// --- REZERVASYON ---
public class RezervasyonOlusturDto
{
    public int KitapId { get; set; }
    public int UyeId { get; set; }
}

public class RezervasyonDurumGuncelleDto
{
    public int Id { get; set; }
    public string Durum { get; set; } = "Aktif";
}

public class RezervasyonListeleDto
{
    public int Id { get; set; }
    public int KitapId { get; set; }
    public string? KitapAd { get; set; }
    public int UyeId { get; set; }
    public string? UyeAdSoyad { get; set; }
    public DateTime RezervasyonTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
}

// --- YORUM ---
public class YorumOlusturDto
{
    public int KitapId { get; set; }
    public int UyeId { get; set; }
    public string Icerik { get; set; } = string.Empty;
    public int Puan { get; set; }
}

public class YorumListeleDto
{
    public int Id { get; set; }
    public int KitapId { get; set; }
    public string? KitapAd { get; set; }
    public int UyeId { get; set; }
    public string? UyeAdSoyad { get; set; }
    public string Icerik { get; set; } = string.Empty;
    public int Puan { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
}

// --- CEZA ---
public class CezaOlusturDto
{
    public int UyeId { get; set; }
    public int? OduncId { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
}

public class CezaOdemeDto
{
    public int Id { get; set; }
    public bool OdendiMi { get; set; } = true;
}

public class CezaListeleDto
{
    public int Id { get; set; }
    public int UyeId { get; set; }
    public string? UyeAdSoyad { get; set; }
    public int? OduncId { get; set; }
    public decimal Tutar { get; set; }
    public string? Aciklama { get; set; }
    public bool OdendiMi { get; set; }
}

// --- KİTAP YAZARI ---
public class KitapYazariOlusturDto
{
    public int KitapId { get; set; }
    public int YazarId { get; set; }
}

public class KitapYazariListeleDto
{
    public int KitapId { get; set; }
    public string? KitapAd { get; set; }
    public int YazarId { get; set; }
    public string? YazarAdSoyad { get; set; }
}