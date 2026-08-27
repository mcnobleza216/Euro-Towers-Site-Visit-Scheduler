using ETIIOnlineInquiry.Models.SiteVisitCalendar.References;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.References
{
    public class SiteProjectViewModel : BaseViewModel
    {
        public async Task<List<SiteProjectModel>> GetList()
        {
            try
            {
                List<SiteProjectModel> preferredTimeList = new List<SiteProjectModel>();

                var url = $"{base.BaseUri.ToString()}{"api/site-project-list"}";
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                    preferredTimeList = JsonService.Json.Deserialize<List<SiteProjectModel>>(responseTask.Body);

                return preferredTimeList;
            }
            catch (System.Exception)
            {
                throw;
            }
        }

       
    }
}