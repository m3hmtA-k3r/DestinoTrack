namespace DestinoTrack.WebUI.Models
{
    // Panolardaki sayı kartı. ALTI görünüm aynı işaretlemeyi kopyalamıştı (BranchSummary tek
    // dosyada dört kez): kart artık `_StatCard` partial'ında, çağıranlar yalnız veriyi veriyor.
    // D89'un kalıbı — bir görsel kural altı yerde yaşamaz
    public class StatCardViewModel
    {
        // Üstteki küçük büyük harfli etiket
        public string Label { get; set; } = string.Empty;

        // BİÇİMLENMİŞ değer: sayı mı yüzde mi tire mi, çağıran karar verir.
        // Kart biçimlendirme yapmaz — "—" basmak da bir karardır ve veriyi bilen taraf verir
        public string Value { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        // Dikkat isteyen sayı (geciken · sorunlu · onay bekleyen): rozet kırmızıya döner
        public bool IsWarning { get; set; }

        // İsteğe bağlı alt satır — oranın payı/paydası, tarih, açıklama. Boşsa hiç basılmaz
        public string? Caption { get; set; }

        // Düne göre MUTLAK fark. null = karşılaştırma yok (kümülatif kart), çip hiç basılmaz.
        // Yüzde DEĞİL (D125): küçük sayılarda yüzde gürültü üretir (4→5 = %25), dün 0 ise tanımsız
        public int? Trend { get; set; }
    }
}
