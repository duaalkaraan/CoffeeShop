namespace Ders_II.ViewModels
{
    public class SiparisAdminViewModel
    {
        public int Id { get; set; }
        public string MusteriAdi { get; set; } = "Misafir";
        public DateTime SiparisTarihi { get; set; }
        public string Durum { get; set; } = string.Empty;
        public decimal ToplamTutar { get; set; }
        public bool HediyeMi { get; set; }
        public string? HediyeMesaji { get; set; }
        public string? Adres { get; set; }
        public string? TeslimatKisi { get; set; }
        public string? TeslimatTelefonu { get; set; }
        public int ToplamKalem { get; set; }
        public List<SiparisDetayAdminViewModel> Detaylar { get; set; } = new();
    }

    public class SiparisDetayAdminViewModel
    {
        public string UrunAdi { get; set; } = string.Empty;
        public string UrunTipi { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal Fiyat { get; set; }
        public decimal SatirToplam => Adet * Fiyat;
    }
}
