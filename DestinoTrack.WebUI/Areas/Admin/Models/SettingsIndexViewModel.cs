using DestinoTrack.Business.Options;
using Microsoft.AspNetCore.Identity;

namespace DestinoTrack.WebUI.Areas.Admin.Models
{
    // Sistem Ayarları ekranı SALT OKUNUR. Değerler yapılandırmadan (appsettings / ortam değişkeni)
    // okunuyor, veritabanından değil — bu yüzden servis ve repository yok: ortada iş kuralı yok,
    // yalnız IOptions'tan okunan değerler görünüme taşınıyor.
    // Kaydet düğmesi de YOK: basılınca hiçbir şey yapmayacak düğme koymuyoruz
    public class SettingsIndexViewModel
    {
        public CargoSettings Cargo { get; set; } = new();

        // Identity'nin kendi seçenekleri: ekranda yazan kural, girişte uygulanan kuralın TA KENDİSİ.
        // Metne gömülmüyor — yapılandırma değişince ekran da değişir
        public PasswordOptions Password { get; set; } = new();
        public LockoutOptions Lockout { get; set; } = new();

        public int PageSize { get; set; }

        // Program.cs'teki RequestLocalizationOptions'tan okunuyor, burada ikinci kez yazılmıyor
        public List<string> Languages { get; set; } = new();

        public List<RolePanelRow> RolePanels { get; set; } = new();
    }

    // Ekran satırı — DTO değil: kaynağı veritabanı değil RoleNames sabitleri.
    // Aynı dosyada çünkü tek başına bir anlamı yok (PagedResultBase / PagedResult<T> kalıbı)
    public class RolePanelRow
    {
        public string Role { get; set; } = string.Empty;

        // Panel adının resx anahtarı: AdminPanel · CountryPanel · BranchPanel · CustomerPanel
        public string PanelKey { get; set; } = string.Empty;
    }
}
