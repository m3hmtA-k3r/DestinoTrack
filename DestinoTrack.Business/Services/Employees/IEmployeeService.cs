using DestinoTrack.DTO.DTOs.Common;
using DestinoTrack.DTO.DTOs.EmployeeDtos;
using DestinoTrack.Entity.Entities.Enums;
using Microsoft.AspNetCore.Identity;

namespace DestinoTrack.Business.Services.Employees
{
    public interface IEmployeeService
    {
        Task<PagedResult<ResultEmployeeDto>> GetPagedAsync(EmployeeJobType? jobType = null, string? search = null, int page = 1);

        // Görev çipleri: dört görev + her birinin sayısı (0 olanlar dahil)
        Task<List<EmployeeJobTypeFilterDto>> GetJobTypeFiltersAsync();

        // Dağıtıma çıkarma formundaki kurye seçimi: o şubenin yalnız AKTİF kuryeleri.
        // Pasif kuryeyi listelemek anlamsız — DispatchAsync onu zaten reddediyor
        Task<List<EmployeeLookupDto>> GetCourierLookupAsync(Guid branchId);

        // Admin → Kurye & Dağıtım: salt okunur genel bakış, araç sütunuyla.
        // Liste SÜZGEÇLİ, filo özeti süzgeçten BAĞIMSIZ (D129 · D32) — ikisi tek çağrıda
        // dönüyor çünkü özetin üç sayısı listeyi besleyen iki sözlükten toplanıyor
        Task<(PagedResult<CourierOverviewDto> Couriers, CourierFleetDto Fleet)> GetCourierOverviewAsync(
                                                                      Guid? branchId = null, VehicleType? vehicleType = null,
                                                                      bool? isActive = null, string? search = null, int page = 1);


        // Admin başlığındaki saha rozeti (C5b · VC17). TEK sorgu: kurye başına
        // "üzerindeki kargo" sözlüğü — filo panelinin (D129) de kullandığı aynı kaynak,
        // yani iki yer aynı sayıyı veriyor, ayrışamaz.
        // ⚠️ Panodaki "Dağıtıma Çıktı" durum sayısıyla AYNI ŞEY DEĞİL: bu sözlük
        // `CourierId != null` süzüyor, yani kuryeye atanmamış kargoyu saymaz.
        // Bu yüzden rozet "sahadaki KURYE" diyor, "dağıtımdaki kargo" demiyor
        Task<int> GetCouriersOnFieldAsync();

        Task<UpdateEmployeeDto> GetByIdAsync(Guid id);

        // Hesap da açılıyorsa Identity hataları (aynı e-posta, şifre kuralı) forma dönmek üzere döner
        Task<IdentityResult> CreateAsync(CreateEmployeeDto createEmployeeDto);
        Task UpdateAsync(UpdateEmployeeDto updateEmployeeDto);

        // pasifleştirme bağlı hesabı da kilitler, aktifleştirme açar
        Task SetActiveAsync(Guid id, bool isActive);

        // bağlı kargo/ödeme yoksa silinir; bağlı hesap kilitlenir
        Task DeleteAsync(Guid id);
    }
}
