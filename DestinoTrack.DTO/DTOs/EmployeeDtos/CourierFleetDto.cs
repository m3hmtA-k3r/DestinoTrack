namespace DestinoTrack.DTO.DTOs.EmployeeDtos
{
    // Kurye & Dağıtım ekranının yan paneli — FİLONUN TAMAMI, süzgeçten bağımsız (D32 · D129).
    // Üç sayı da listeyi beslemek için zaten çekilen iki sözlükten toplanıyor:
    // yeni sorgu açılmadı. Sözlükler yalnız sıfırdan büyük satır taşıdığı için
    // `CouriersOnField` doğrudan anahtar sayısı
    public class CourierFleetDto
    {
        // Şu an kuryelerin üzerinde olan kargo (OutForDelivery) toplamı
        public int OnDeliveryTotal { get; set; }

        // Bugün teslim edilen kargo toplamı. "Bugün" tanımı D74'ten (UTC gün)
        public int DeliveredTodayTotal { get; set; }

        // Üzerinde en az bir kargo olan kurye sayısı — "kaç kurye sahada"
        public int CouriersOnField { get; set; }
    }
}
