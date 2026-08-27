using ETIIOnlineInquiry.Models.LoanCalculator.Transactions;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace ETIIOnlineInquiry.ViewModels.LoanCalculator.Transactions
{
    public class LoanCalculatorViewModel : BaseViewModel
    { 
        public LoanCalculatorViewModel() { }

        public async Task<bool> SubmitAsync(LoanCalculatorModel model)
        {
            try
            {
                var result = false;
                var url = $"{base.BaseUri.ToString()}{"api/loan-calculator-submit"}";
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


        public async Task<LoanCalculatorModel> GetDataAsync()
        {
            try
            {
                LoanCalculatorModel model = new LoanCalculatorModel();
                var url = $"{base.BaseUri.ToString()}{"api/loan-calculator-get-data"}";
                var responseTask = await RequestService.WebRequest.GetAsync(url, OptionToken());
                if (responseTask.Result != null)
                {
                    var dataObject =  JsonConvert.DeserializeObject<string>(responseTask.Body);
                    if (!string.IsNullOrEmpty(dataObject))
                        model = JsonConvert.DeserializeObject<LoanCalculatorModel>(dataObject);
                }

                return model;
            }
            catch (System.Exception ex)
            {
                throw;
            }
        }
    }
}