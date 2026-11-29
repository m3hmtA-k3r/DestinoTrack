namespace DestinoTrack.DTO.DTOs.CargoDtos
{
    public class EmployeeDeliveryDto
    {
        public string EmployeeName { get; set; } = string.Empty;

        // Teslim ettiği kargo sayısı: `Deliveries` kargo başına tek satır, bu yüzden satır = kargo
        public int DeliveredCount { get; set; }

        // Başarısız DENEME sayısı, kargo sayısı DEĞİL: aynı kargoya üç kez gidip
        // bulamayan kurye 3 alır. `DeliveryExceptions` kargo başına birden çok satır tutuyor
        public int FailedAttemptCount { get; set; }

        // BUGÜN yazdığı hareket sayısı — teslim değil HER TÜRLÜ işlem (kabul · sevk · varış ·
        // dağıtıma çıkış · teslim · iade). Soldaki iki sayı kapsamın TAMAMINI sayarken bu
        // yalnız bugünü sayar; ikisi birbirinin alt kümesi değil. "Bugün" tanımı D74'ten (UTC gün).
        // Personelin kullanıcı hesabı yoksa (Employee.AppUserId null) hiç hareket yazamaz → 0
        public int TodayMovementCount { get; set; }
    }
}
