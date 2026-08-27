using ETIIOnlineInquiry.Models.SiteVisitCalendar.Transactions;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.Transactions
{
    public class SiteVisitCalendarViewModel : BaseViewModel
    {
        public SiteVisitCalendarViewModel() { }

        public async Task<bool> SubmitAsync(SiteVisitCalendarModel model)
        {
            try
            {
                var result = false;
                model.DateCreated = System.DateTime.Now;
                if (model.DateCreated.ToShortDateString() == model.DateScheduled.ToShortDateString())
                    model.DateScheduled = model.DateScheduled.AddDays(2);
                
                var url = $"{base.BaseUri.ToString()}{"api/site-visit-calendar-submit"}";
                var modelJson = JsonConvert.SerializeObject(model);
                var responseTask = await RequestService.WebRequest.PostAsync(url, modelJson, base.OptionToken());

                if (responseTask.Result != null)
                {
                    result = true;
                    responseTask = null;
                }

                return result;
            }
            catch (System.Exception)
            {
                throw;
            }
        }

    }
}