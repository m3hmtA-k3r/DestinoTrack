using DestinoTrack.DataAccess.Context;
using DestinoTrack.DataAccess.Repositories.GenericRepositories;
using DestinoTrack.Entity.Entities;
using DestinoTrack.Entity.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace DestinoTrack.DataAccess.Repositories.CargoMovements
{
    public class CargoMovementRepository(AppDbContext context) : GenericRepository<CargoMovement>(context), ICargoMovementRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<Dictionary<CargoStatus, int>> CountDayByNewStatusAsync(Guid branchId, int daysAgo = 0)
        {
            // Gün sınırı UTC'den: hareket kaydı UtcNow ile yazılıyor, gecikme kuralı da UTC okuyor.
            // Yerel saate çevirmek iki yerde iki farklı "bugün" çıkarırdı.
            // ÜST SINIR ŞU ANKİ SAAT (D126): bugün yarım, dün tam olsaydı her sabah sahte düşüş çıkardı
            var simdi = DateTime.UtcNow;
            var baslangic = simdi.Date.AddDays(-daysAgo);
            var bitis = simdi.AddDays(-daysAgo);

            return await _context.CargoMovements
                .Where(m => m.BranchId == branchId
                            && m.MovementDate >= baslangic
                            && m.MovementDate < bitis)
                .GroupBy(m => m.CargoStatus)
                .Select(g => new { Durum = g.Key, Adet = g.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Adet);
        }

        public async Task<List<CargoMovement>> GetRecentByBranchAsync(Guid branchId, int count)
        {
            // Kargo ve kullanıcı tekil bağlantı — tek sorgu yeter, AsSplitQuery gerekmiyor
            return await _context.CargoMovements
                .Where(m => m.BranchId == branchId)
                .Include(m => m.Cargo)
                .Include(m => m.PerformedByUser)
                .OrderByDescending(m => m.MovementDate)
                .Take(count)
                .ToListAsync();
        }


        public async Task<Dictionary<CargoStatus, int>> CountDayByCountryAsync(Guid countryId, int daysAgo = 0)
        {
            // Gün sınırı ve saat kuralı şube sürümüyle AYNI (D126): iki panel aynı günü görsün
            var simdi = DateTime.UtcNow;
            var baslangic = simdi.Date.AddDays(-daysAgo);
            var bitis = simdi.AddDays(-daysAgo);

            return await _context.CargoMovements
                .Where(m => m.Branch.City.CountryId == countryId
                            && m.MovementDate >= baslangic
                            && m.MovementDate < bitis)
                .GroupBy(m => m.CargoStatus)
                .Select(g => new { Durum = g.Key, Adet = g.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Adet);
        }


        public async Task<List<CargoMovement>> GetRecentByCountryAsync(Guid countryId, int count)
        {
            return await _context.CargoMovements
                .Where(m => m.Branch.City.CountryId == countryId)
                .Include(m => m.Cargo)
                .Include(m => m.PerformedByUser)
                .Include(m => m.Branch)
                .OrderByDescending(m => m.MovementDate)
                .Take(count)
                .ToListAsync();
        }


        public async Task<Dictionary<Guid, int>> CountTodayByEmployeeAsync(IReadOnlyCollection<Guid> employeeIds)
        {
            // Boş liste gelirse veritabanına hiç gitmiyoruz: `Contains([])` SQL'de 1=0 üretir,
            // yani boşa dönen bir sorgu olurdu
            if (employeeIds.Count == 0)
            {
                return [];
            }

            // "Bugün" D74'ün tanımı: UTC gün başından gün sonuna. D126'nın yarım gün sınırı
            // burada GEREKMİYOR — dünle karşılaştırılmıyor, bugünün tamamı soruluyor
            var bugun = DateTime.UtcNow.Date;
            var yarin = bugun.AddDays(1);

            // Hareket AppUser'a, personel Employee'ye bağlı; köprü `Employee.AppUserId`.
            // Tek GROUP BY: personel başına ikinci sorgu açılmıyor (N+1 olurdu)
            return await _context.CargoMovements
                .Where(m => m.MovementDate >= bugun && m.MovementDate < yarin)
                .Join(_context.Employees.Where(e => employeeIds.Contains(e.Id)),
                      // `AppUserId` nullable, `PerformedByUserId` değil: birleştirme anahtarları
                      // AYNI türde olmak zorunda, bu yüzden sol taraf nullable'a çevriliyor
                      m => (Guid?)m.PerformedByUserId,
                      e => e.AppUserId,
                      (m, e) => e.Id)
                .GroupBy(id => id)
                .Select(g => new { Id = g.Key, Adet = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Adet);
        }

    }
}
