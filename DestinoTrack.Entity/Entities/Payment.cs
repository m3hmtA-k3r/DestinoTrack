using DestinoTrack.Entity.Entities.Common;
using DestinoTrack.Entity.Entities.Enums;

namespace DestinoTrack.Entity.Entities
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; set; }

        // Tutarın para birimi — tahsilat anında kargodan kopyalanır (K1).
        // Tutar tek başına anlamsız: veritabanında iki döviz var (TRY · BRL)
        public string CurrencyCode { get; set; }

        public DateTime PaymentDate { get; set; }

        // BİLİNMİYORSA NULL. Ne gişe formu ne teslim formu ödeme yöntemi soruyor;
        // "Nakit" yazmak uydurma olurdu. Form sorduğunda dolar
        public PaymentMethod? PaymentMethod { get; set; }

        // Dış ödeme sağlayıcısı (PSP) yok, bu yüzden referans da çoğu zaman yok
        public string? ReferenceNo { get; set; }

        // Foreign Keys
        public Guid CargoId { get; set; }
        public Guid? CollectedByCourierId { get; set; }
        public Guid? CollectedByBranchId { get; set; }

        // Navigation Properties
        public virtual Cargo Cargo { get; set; }
        public virtual Employee CollectedByCourier { get; set; }
        public virtual Branch CollectedByBranch { get; set; }
    }
}
