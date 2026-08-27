namespace ETIIOnlineInquiry.ViewModels
{
    public abstract class BaseViewModel
    {
        protected string BaseUri = string.Empty;
        public BaseViewModel()
        {
            BaseUri = System.Configuration.ConfigurationManager.AppSettings["BaseUri"].ToString();
        }

        public RequestService.WebRequest.Options OptionToken()
        {
            var option = new RequestService.WebRequest.Options()
            {
                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:88.0) Gecko/20100101 Firefox/88.0",
                ContentType = RequestService.WebRequest.ContentType.ApplicationJson,
                Headers = new System.Net.WebHeaderCollection() { { "key", "value" } }
            };

            return option;
        }
    }
}