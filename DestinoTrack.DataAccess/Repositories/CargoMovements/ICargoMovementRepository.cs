using DestinoTrack.DataAccess.Repositories.GenericRepositories;
using DestinoTrack.Entity.Entities;
using DestinoTrack.Entity.Entities.Enums;

namespace DestinoTrack.DataAccess.Repositories.CargoMovements
{
    public interface ICargoMovementRepository: IRepository<CargoMovement>
    {
        // daysAgo: 0 bugün, 1 dün. İkinci metot açılmıyor — gün sınırı kuralı TEK yerde kalsın.
        // Dün sayılırken üst sınır ŞU ANKİ SAAT (D126): yarım günü tam günle karşılaştırmak
        // her sabah sahte bir düşüş gösterirdi
        Task<Dictionary<CargoStatus, int>> CountDayByNewStatusAsync(Guid branchId, int daysAgo = 0);
        Task<List<CargoMovement>> GetRecentByBranchAsync(Guid branchId, int count);


        // Ülke kapsamı (Manager paneli): hareketin yazıldığı şube bu ülkede mi.
        // Transfer merkezleri de dahil — onlar da şube türünde ve ülkenin hareketini taşıyor
        Task<Dictionary<CargoStatus, int>> CountDayByCountryAsync(Guid countryId, int daysAgo = 0);

        // Ülkedeki en son hareketler. Şube sürümünden farkı: satırda HANGİ ŞUBE
        // olduğu da gerekiyor, Manager birden çok şubeye bakabiir
        Task<List<CargoMovement>> GetRecentByCountryAsync(Guid countryId, int count);


        // Rapor · verilen personellerin BUGÜN yazdığı hareket sayısı (case §7 "günlük işlem sayısı").
        // Hareket AppUser'a, personel kaydı Employee'ye bağlı: ikisi `Employee.AppUserId` ile
        // birleşiyor. Sözlük yalnız hareket yazanları taşır — yazmayan personel hiç anahtar almaz,
        // sıfırı çağıran yerleştirir (var olmayan satır ile sıfır aynı şey değil, ikisini
        // karıştırmamak için sorgu sıfır üretmiyor)
        Task<Dictionary<Guid, int>> CountTodayByEmployeeAsync(IReadOnlyCollection<Guid> employeeIds);

    }
}
