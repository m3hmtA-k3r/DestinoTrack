using DestinoTrack.DataAccess.Context;
using DestinoTrack.DataAccess.Repositories.GenericRepositories;
using DestinoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace DestinoTrack.DataAccess.Repositories.Payments
{
    public class PaymentsRepository(AppDbContext context) : GenericRepository<Payment>(context), IPaymentsRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> ExistsForCargoAsync(Guid cargoId)
        {
            return await _context.Payments.AnyAsync(p => p.CargoId == cargoId);
        }

        public async Task CreateWithCargoFlagAsync(Payment payment, Cargo cargo)
        {
            // İki yazma, TEK `SaveChanges` (K5): EF tek kaydetmeyi kendi işlemine sarar,
            // yani ya ikisi birden yazılır ya hiçbiri. Generic `CreateAsync` + `UpdateAsync`
            // kullanılsaydı iki ayrı kaydetme olurdu ve arada hata "para alındı ama
            // kargo ödenmemiş" durumunu bırakabilirdi.
            //
            // Ayrı bir işlem (transaction) nesnesi açmıyoruz: Business katmanı
            // `AppDbContext`i görmüyor ve tek kaydetme aynı güvenceyi veriyor
            await _context.Payments.AddAsync(payment);

            cargo.IsPaid = true;
            _context.Cargos.Update(cargo);

            await _context.SaveChangesAsync();
        }
    }
}
