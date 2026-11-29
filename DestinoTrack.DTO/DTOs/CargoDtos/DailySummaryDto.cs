namespace DestinoTrack.DTO.DTOs.CargoDtos
{
    public class DailySummaryDto
    {
        public int ArrivedToday { get; set; }     // varış hareketi yazılan
        public int DispatchedToday { get; set; }  // gönderici şubesinde hareketi yazılan
        public int DeliveredToday { get; set; }   // teslim edilen

        // Dünün AYNI SAATİNE kadarki sayılar — trend çipi bu farktan çıkıyor (D125 · D126).
        // Tam günle karşılaştırmıyoruz: saat 10'da bugünün 4 saati dünün 24 saatine bakmaz
        public int ArrivedYesterday { get; set; }
        public int DispatchedYesterday { get; set; }
        public int DeliveredYesterday { get; set; }

        // Anlık olanlar kargonun o anki durumundan
        public int OnDelivery { get; set; }       // şu an kuryelerin üzerinde
        public int Delayed { get; set; }          
        public int Issues { get; set; }           // üç sorun kümesinin birleşimi
    }
}
