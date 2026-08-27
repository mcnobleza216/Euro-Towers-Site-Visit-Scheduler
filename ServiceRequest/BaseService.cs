using System;
using System.Configuration;
using System.IO;

namespace ETIIOnlineInquiry.ServiceRequest
{
    public abstract class BaseService
    {
        private readonly Configuration _configuration;
       
        public BaseService(Configuration configuration)
        {
            _configuration = configuration;
        }

        public string ServiceUri { get; set; }
        public string TokenId { get; set; }

        public BaseService()
        {
            ServiceUri = ConfigurationManager.AppSettings["apiUri"].ToString();
            TokenId = ConfigurationManager.AppSettings["tokenId"].ToString();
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

        public string WirteByteAttachment(byte[] content, string filename)
        {
            var result = string.Empty;
            try
            {
                var filepathfolder = System.Configuration.ConfigurationManager.AppSettings["FilePathUpload"].ToString();
                var filePathLocation = $"{filepathfolder}{filename}";

                if (System.IO.File.Exists(filePathLocation))
                    System.IO.File.Delete(filePathLocation);

                if (content != null)
                {
                    FileStream fs = new FileStream(filePathLocation, FileMode.Create, FileAccess.ReadWrite);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(content);
                    bw.Close();
                    bw.Dispose();

                    fs = null;
                    bw = null;

                    result = filePathLocation;
                }
                else
                {
                    result = "Error Attachment";
                }

                return result;
            }
            catch (Exception ex)
            {
                return ("Error WirteByteAttachment Method: " + ex.Message);
                throw;
            }
        }

        public void LogException(Exception exc, string source)
        {
            // Include logic for logging exceptions
            // Get the absolute path to the log file
            string dateNow = string.Format("{0:yyyy-MM-dd}", DateTime.Now);
            string logFile = "\\ErrorLog\\ErrorLog_" + dateNow.ToString() + ".txt";
            //logFile = HttpContext.Current.Server.MapPath(logFile);
            logFile = (System.IO.Directory.GetCurrentDirectory().ToString() + logFile);

            // Open the log file for append and write the log
            StreamWriter sw = new StreamWriter(logFile, true);
            sw.WriteLine("********** {0} **********", DateTime.Now);
            if (exc.InnerException != null)
            {
                sw.Write("Inner Exception Type: ");
                sw.WriteLine(exc.InnerException.GetType().ToString());
                sw.Write("Inner Exception: ");
                sw.WriteLine(exc.InnerException.Message);
                sw.Write("Inner Source: ");
                sw.WriteLine(exc.InnerException.Source);
                if (exc.InnerException.StackTrace != null)
                {
                    sw.WriteLine("Inner Stack Trace: ");
                    sw.WriteLine(exc.InnerException.StackTrace);
                }
            }
            sw.Write("Exception Type: ");
            sw.WriteLine(exc.GetType().ToString());
            sw.WriteLine("Exception: " + exc.Message);
            sw.WriteLine("Source: " + source);
            sw.WriteLine("Stack Trace: ");
            if (exc.StackTrace != null)
            {
                sw.WriteLine(exc.StackTrace);
                sw.WriteLine();
            }
            sw.Close();
        }
    }
}
