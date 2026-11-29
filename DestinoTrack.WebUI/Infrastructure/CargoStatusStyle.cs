using DestinoTrack.Entity.Entities.Enums;

namespace DestinoTrack.WebUI.Infrastructure
{
    public static class CargoStatusStyle
    {
        public static string ChipClass(this CargoStatus status) => status switch
        {
            CargoStatus.Delivered => "chip-active",
            CargoStatus.DeliveryFailed or CargoStatus.ReturnInProgress or CargoStatus.ReturnedToSender => "chip-error",
            _ => "chip-info"
        };

        // Durum dağılımı grafiğinin çubuk rengi (C5a). İKİNCİ BİR SWITCH AÇILMADI:
        // renk kararı yukarıdaki tek switch'te duruyor, burada yalnız sınıfın ön eki
        // değişiyor. Böylece çip ile çubuk ayrışamaz — aynı durum iki yerde iki renk olamaz.
        // Üç renk üç ANLAM GRUBU: bitti · sorunlu · yolda. Dokuz ayrı renk değil
        // (dokuz dilimli bir palet okunmaz ve zaten çip dili de üç grup kullanıyor)
        public static string BarClass(this CargoStatus status) =>
            "bar " + status.ChipClass().Replace("chip-", "bar-");
    }
}
