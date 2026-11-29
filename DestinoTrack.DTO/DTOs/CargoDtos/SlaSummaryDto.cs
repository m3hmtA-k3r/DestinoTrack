namespace DestinoTrack.DTO.DTOs.CargoDtos
{
    public class SlaSummaryDto
    {
        // Payda: YALNIZ teslim edilenler. İade edilen hiç teslim edilmedi, ona
        // "zamanında mıydı" sorusu sorulmaz — panodaki teslimat oranından farklı sayı
        public int Delivered { get; set; }

        public int OnTime { get; set; }
        public int Late { get; set; }

        // Hiç teslim edilmiş kargo yoksa oran YOK — ekranda tire
        public double? OnTimeRate { get; set; }

        // Ortalama teslimat süresi GÜN cinsinden: kargonun kabulünden (ShipmentDate)
        // TESLİM HAREKETİNİN tarihine. `Delivery.DeliveredAt` kullanılmıyor — zamanında
        // teslim oranı da hareketten okuyor (D95); iki rapor aynı kargoya iki süre veremez.
        // Teslim edilmiş kargo yoksa null
        public double? AverageDays { get; set; }

        // İade edilen kargo sayısı. Zamanında teslim oranının paydasına GİRMİYOR
        // (iade edilen hiç teslim edilmedi), iade oranının paydasına giriyor
        public int Returned { get; set; }

        // İade oranı = İade ÷ (Teslim + İade). Panodaki teslimat oranının (D91) TAM
        // TÜMLEYENİ — aynı iki sayımdan türüyor, ikinci bir kural yazılmadı (D128).
        // Hiç sonuçlanmış kargo yoksa null
        public double? ReturnRate { get; set; }
    }
}
