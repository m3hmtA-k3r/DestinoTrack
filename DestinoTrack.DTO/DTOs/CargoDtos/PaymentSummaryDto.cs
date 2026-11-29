namespace DestinoTrack.DTO.DTOs.CargoDtos
{
    // Müşteri panosundaki ödeme özeti (C5c). Faz D'nin "cari hesap" maddesi BUNUNLA karşılandı:
    // gerçek cari hesap bir TAHSİLAT DEFTERİ ister (ödeme kaydı · ekstre · vade) ve projede
    // o defter YOK — `Payments` tablosu duruyor ama onu yazan tek satır kod yok (gerçek veride
    // 0 kayıt). Ödeme gerçeği `Cargo.IsPaid` bayrağında, bu yüzden özet de oradan türüyor.
    // Ekran "Cari Hesap" demiyor, "Ödeme Özeti" diyor: olmayan defteri ima etmemek için
    public class PaymentSummaryDto
    {
        public List<PaymentSummaryRowDto> Rows { get; set; } = [];
    }

    // DÖVİZ BAŞINA bir satır. Toplamak YASAK: veritabanında iki döviz var (TRY ve BRL),
    // farklı para birimlerini toplamak anlamsız bir sayı üretir
    public class PaymentSummaryRowDto
    {
        public string CurrencyCode { get; set; } = string.Empty;

        public int CargoCount { get; set; }
        public int PaidCount { get; set; }

        public decimal Total { get; set; }
        public decimal Paid { get; set; }

        // Bekleyen tutar türetiliyor, ikinci sorgu açılmıyor
        public decimal Outstanding => Total - Paid;
    }
}
