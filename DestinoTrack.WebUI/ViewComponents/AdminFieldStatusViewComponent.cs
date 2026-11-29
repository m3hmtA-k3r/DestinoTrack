using DestinoTrack.Business.Services.Employees;
using Microsoft.AspNetCore.Mvc;

namespace DestinoTrack.WebUI.ViewComponents
{
    // VC17 · Admin başlığındaki saha rozeti (C5b). Tasarımın başlığında iki canlı pill var;
    // bizde TEK rozet, çünkü ikincisi ("dağıtımdaki kargo") panodaki durum sayısıyla
    // ayrışabilirdi — aynı sayfada iki farklı "dağıtımda" okunmasın.
    //
    // Sayı sayfa yüklendiği anın değeri: otomatik yenileme YOK, bu yüzden nokta da
    // yanıp sönmüyor (tasarımda `animate-pulse` var). Yapmadığımız şeyi ima etmiyoruz
    public class AdminFieldStatusViewComponent(IEmployeeService _employeeService) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sahadaki = await _employeeService.GetCouriersOnFieldAsync();

            return View(sahadaki);
        }
    }
}
