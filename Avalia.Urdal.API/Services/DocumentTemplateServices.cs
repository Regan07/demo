//using Avalia.Urdal.API.Helpers;
//using Avalia.Urdal.API.Services.Interfaces;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Web;

//namespace Avalia.Urdal.API.Services
//{
//    public class DocumentTemplateServices : IDocumentTemplateServices
//    {
//        private readonly IConfiguration _configuration;
//        private readonly ILoggerManager _logger;
//        public DocumentTemplateServices(IConfiguration configuration,
//            ILoggerManager logger)
//        {
//            _configuration = configuration;
//            _logger = logger;
//        }

//        public void ApplyTemplateValues(string filePath, Dictionary<string, object> properties)
//        {
//            string tempPath = CommonHelper.GetTempFolderPath();
//            string propertiesFilePath = Path.Combine(tempPath, Guid.NewGuid().ToString() + ".txt");
//            File.WriteAllText(propertiesFilePath, JsonConvert.SerializeObject(properties));

//            if (File.Exists(filePath) && File.Exists(propertiesFilePath))
//            {
//                using (System.Diagnostics.Process process = new System.Diagnostics.Process())
//                {
//                    process.StartInfo.UseShellExecute = false;
//                    process.StartInfo.FileName = _configuration["DocumentPlaceholderReplacerPath"];
//                    process.StartInfo.CreateNoWindow = false;
//                    process.StartInfo.RedirectStandardOutput = true;
//                    process.StartInfo.RedirectStandardError = true;
//                    process.StartInfo.Arguments = $"{HttpUtility.UrlEncode(filePath)} {HttpUtility.UrlEncode(propertiesFilePath)}";
//                    process.Start();
//                    process.WaitForExit();
//                    string output = process.StandardOutput.ReadToEnd();
//                    output = output.Replace(System.Environment.NewLine, string.Empty);
//                    if (output.Equals("200"))
//                    {
//                        //delete temp dir
//                        if (File.Exists(propertiesFilePath))
//                        {
//                            File.Delete(propertiesFilePath);
//                        }
//                    }
//                    else
//                    {
//                        _logger.LogError("Something went wrong during header/footer generation!");
//                    }
//                }
//            }
//        }
//    }
//}
