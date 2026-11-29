using DestinoTrack.Business.Services.Cargos;
using Microsoft.AspNetCore.Mvc;

namespace DestinoTrack.WebUI.ViewComponents
{
    // VC18 · Müşteri panosu — ödeme özeti (C5c). Faz D'nin "cari hesap" maddesi.
    // Servis müşteri kapsamı dışında `null` döner (D84 kuralı), bileşen de sessiz kalır:
    // şube ya da ülke panelinde boş kutu basmıyoruz
    public class CustomerPaymentSummaryViewComponent(ICargoService _cargoService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var ozet = await _cargoService.GetPaymentSummaryAsync();

            if (ozet is null || ozet.Rows.Count == 0)
            {
                return Content(string.Empty);
            }

            return View(ozet);
        }
    }
}
