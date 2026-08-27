using ETIIOnlineInquiry.Models.SiteVisitCalendar.References;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ETIIOnlineInquiry.ViewModels.SiteVisitCalendar.References
{
    public class PreferredTimeViewModel : BaseViewModel
    {
        public async Task<List<PreferredTimeModel>> GetList()
        {
            try
            {
                List<PreferredTimeModel> preferredTimeList = new List<PreferredTimeModel>();

                var url = $"{base.BaseUri.ToString()}{"api/preferred-time-list"}";
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                    preferredTimeList = JsonService.Json.Deserialize<List<PreferredTimeModel>>(responseTask.Body);

                return preferredTimeList;
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public async Task<List<PreferredTimeModel>> GetListByScheduledDate(string selectedDate)
        {
            try
            {
                List<PreferredTimeModel> preferredTimeList = new List<PreferredTimeModel>();

                var url = $"{base.BaseUri.ToString()}{"api/preferred-time-selected-date-list?selectedDate=" + DateTime.Parse(selectedDate)}";
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                    preferredTimeList = JsonService.Json.Deserialize<List<PreferredTimeModel>>(responseTask.Body);

                return preferredTimeList;
            }
            catch (System.Exception)
            {
                throw;
            }
        }
    }
}