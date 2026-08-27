using ETIIOnlineInquiry.Models;
using ETIIOnlineInquiry.Models.SiteVisitCalendar.References;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.References
{
    public class SiteConfigViewModel : BaseViewModel
    {
        public async Task<List<SiteConfigModel>> GetListByGroupAsync(string group)
        {
            try
            {
                List<SiteConfigModel> siteCongfigList = new List<SiteConfigModel>();

                var url = $"{base.BaseUri.ToString()}{"api/site-config-list-group?group=" + group.ToString()}";
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                    siteCongfigList = JsonService.Json.Deserialize<List<SiteConfigModel>>(responseTask.Body);

                return siteCongfigList;
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public async Task<RouteModel> RouteAsync(string PageCode)
        {
            List<SiteConfigModel> configModel = new List<SiteConfigModel>();
            SiteConfigViewModel handler = new SiteConfigViewModel();
            configModel = new List<SiteConfigModel>(await handler.GetListByGroupAsync("App"));
            var website = configModel.SingleOrDefault(e => e.Code == "WEBSITE").Value.ToString();
           
            RouteModel model = new RouteModel();
            
            model.WebSite = website;
            if (PageCode == null) {
                model.RouteUrl = website;
            }
            else {
                var page = configModel.SingleOrDefault(e => e.Code == PageCode.ToString());
                if (string.IsNullOrEmpty(page?.Value)) {
                    model.RouteUrl = website;
                }
                else {
                    model.Page = page.Value.ToString();
                    model.RouteUrl = page.Value.ToString();
                }
            }

            return model;
        }
    }
}