using ETIIOnlineInquiry.Models.AgentForm.References;
using ETIIOnlineInquiry.Models.AgentForm.Transactions;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace ETIIOnlineInquiry.ViewModels.AgentForm.Transactions
{
    public class AgentFormViewModel : BaseViewModel
    {
        public AgentFormViewModel(){ }

        public async Task<bool> SubmitAsync(AgentFormModel model)
        {
            try
            {
                var result = false;
                var url = $"{base.BaseUri.ToString()}{"api/agent-form-submit"}";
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

        public async Task<AgentReferencesModel> GetAgentReferencesAsync()
        {
            try
            {
                string eDMSUri = System.Configuration.ConfigurationManager.AppSettings["EDMSUri"].ToString();
                string eDMSTokenId = System.Configuration.ConfigurationManager.AppSettings["EDMSTokenId"].ToString();

                var ResultList = new AgentReferencesModel();

                var url = string.Format(eDMSUri + "api/agent-get-references?tokenid=" + eDMSTokenId);
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                    ResultList = JsonConvert.DeserializeObject<AgentReferencesModel>(responseTask.Body);

                return ResultList;
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
    }
}