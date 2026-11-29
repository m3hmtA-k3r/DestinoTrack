using DestinoTrack.DataAccess.Repositories.GenericRepositories;
using DestinoTrack.Entity.Entities;


namespace DestinoTrack.DataAccess.Repositories.Payments
{
    public interface IPaymentsRepository : IRepository<Payment>
    {
        // Kargo başına TEK tahsilat (K4 · idempotency). Servis bunu önce sorar;
        // veritabanındaki filtreli tekil indeks arkada son kapı olarak duruyor —
        // tekillik hem serviste hem veritabanında (D9 kalıbı)
        Task<bool> ExistsForCargoAsync(Guid cargoId);

        // Tahsilat kaydı ve kargonun ödendi bayrağı TEK `SaveChanges` ile yazılır (K5):
        // ikisi ayrı çağrı olsaydı biri yazılıp diğeri yazılmadan hata alabilirdi ve
        // "para alındı ama kargo ödenmemiş görünüyor" durumu doğardı
        Task CreateWithCargoFlagAsync(Payment payment, Cargo cargo);
    }
}
