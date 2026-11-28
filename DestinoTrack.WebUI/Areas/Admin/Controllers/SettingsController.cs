using DestinoTrack.Business.Consts;
using DestinoTrack.Business.Options;
using DestinoTrack.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DestinoTrack.WebUI.Areas.Admin.Controllers
{
    // SALT OKUNUR ekran: yazma eylemi hiç tanımlı değil, dolayısıyla /Admin/Settings/Update gibi
    // bir adres 404 alır. Yetki kontrolünden güçlü çünkü atlanacak kontrol yok (D96 · D105 kalıbı)
    public class SettingsController(IOptions<CargoSettings> _cargoSettings,
                                    IOptions<IdentityOptions> _identityOptions,
                                    IOptions<RequestLocalizationOptions> _localizationOptions) : AdminBaseController
    {
        public IActionResult Index()
        {
            var identity = _identityOptions.Value;

            var model = new SettingsIndexViewModel
            {
                Cargo = _cargoSettings.Value,
                Password = identity.Password,
                Lockout = identity.Lockout,
                PageSize = Paging.PageSize,

                // Desteklenen diller Program.cs'te tek yerde tanımlı; burada kopyalanmıyor
                Languages = _localizationOptions.Value.SupportedUICultures?
                    .Select(c => c.Name)
                    .Where(ad => !string.IsNullOrWhiteSpace(ad))
                    .ToList() ?? [],

                // Kaynak RoleNames sabitleri: "kim hangi panele girer" sorusunun cevabı orada duruyor
                RolePanels = RoleNames.All.Select(rol => new RolePanelRow
                {
                    Role = rol,
                    PanelKey = rol switch
                    {
                        RoleNames.Admin => "AdminPanel",
                        RoleNames.Manager => "CountryPanel",
                        RoleNames.Customer => "CustomerPanel",

                        // Personel ve Courier — RoleNames.BranchPanel ikisini birleştiriyor
                        _ => "BranchPanel"
                    }
                }).ToList()
            };

            return View(model);
        }
    }
}
