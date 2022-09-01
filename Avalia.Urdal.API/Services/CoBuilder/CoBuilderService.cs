using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.CoBuilder;
using Avalia.Urdal.API.Models.CoBuilder.Configurations;
using Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services.CoBuilder
{
    public class CoBuilderService: ICoBuilderService
    {
        //public string APIKey = "C8C142828AD9830F3188C9D0AEE7A7727A83A06D5845A7414C1CA5B68775F7C9EBF1DDC6C1722EFD934D14AAF923AE21";
        //public string token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsImtpZCI6Ilg1ZVhrNHh5b2pORnVtMWtsMll0djhkbE5QNC1jNTdkTzZRR1RWQndhTmsifQ.eyJpc3MiOiJodHRwczovL2NvYnVpbGRlcmFkYjJjcHJvZC5iMmNsb2dpbi5jb20vZDcwNDlkNjMtMTE3NS00ZWE3LWFiMzQtM2VjMDAwNmYyMzY0L3YyLjAvIiwiZXhwIjoxNjQyNjY3Njg1LCJuYmYiOjE2NDI1ODEyODUsImF1ZCI6IjEyZjM5NTQ3LWJiYTYtNDc5MS04MDRlLTUyMWJlMzE3Y2VhYyIsImlkcCI6IkxvY2FsQWNjb3VudCIsIm9pZCI6ImNhYzM4NzI4LWI1NTEtNDY2OS1hOGIwLTAyM2Q0NWQyOWY0YiIsInN1YiI6ImNhYzM4NzI4LWI1NTEtNDY2OS1hOGIwLTAyM2Q0NWQyOWY0YiIsIm5hbWUiOiJGcmVkcmlrIEplbnNlbiIsIm5ld1VzZXIiOmZhbHNlLCJleHRlbnNpb25fQ29udGFjdElkIjoiOTRmNGUzZmYtNmM1NC00ODViLWJhNmEtMjQ2Y2FkYzkxOTBkIiwiZXh0ZW5zaW9uX0dyb3VwTWVtYmVyc2hpcCI6IkNvbCxQeGMsRnJlLEZuZCxQeGNBLEJpbVYsUFJldlAsTmF2UCwiLCJleHRlbnNpb25fUm9sZXMiOiJDb2xDbXBueUFkbSxQbHRmT3JnQWRtIiwiZXh0ZW5zaW9uX1N1YnNjcmlwdGlvbnMiOiJDb2xDaGUsUHhjLEZyZSxTcmNoLFB4Y0EsIiwiZW1haWxzIjpbImZyZWRyaWtAbWFsZXJtZXN0ZXJ1cmRhbC5ubyJdLCJ0ZnAiOiJCMkNfMV9QWENfQVBJX1JPUEMiLCJhenAiOiIxMmYzOTU0Ny1iYmE2LTQ3OTEtODA0ZS01MjFiZTMxN2NlYWMiLCJ2ZXIiOiIxLjAiLCJpYXQiOjE2NDI1ODEyODV9.HUXn5AqWOZ7sGaoXn8V9xl1quhzuWzmfr7mEhih8e_zrCCU1jFA4BCHUon6HwmM9IVWvanNaXcCqoH2SU-LKZ3Aj8tOZuNKFQf8JNFoqGtGhk3ju-uwkJV2nQWzc65B6stfMirfApKX1JL6RbYOmSzPQhjp2hPDuZpTf8XouGvwH13ZCUObopq_fgRDnlIHPlnCxB9jlSLxgkl50pxvsZ3gYTdNae6FYG9REo93mvYlxTYZgYCU2pegXyT65e4KlSFK87TYk22_FjdtR25VnAZ6CFXDqlxwCcfR1hTRD9_9siUiNufbGha4PRah0iPZTSQjF4Zqdp_raXtjqAiA_Ew";
        public string token = string.Empty;
        HttpClient client = new HttpClient();
        private readonly CoBuilderConfiguration _cobuilderAPIConfiguration;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ICoBuilderTokenService _coBuilderTokenService;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<CoBuilderConfiguration> _configurationRepository;
        public CoBuilderService(
           // ICoBuilderAPIConfiguration cobuilderAPIConfiguration, 
            ISharePointGraphServices sharePointGraphServices,
            ICoBuilderTokenService coBuilderTokenService, IDBRepository<Product> productRepository,
            IDBRepository<CoBuilderConfiguration> configurationRepository)
        {
            //_cobuilderAPIConfiguration = cobuilderAPIConfiguration;
            _sharePointGraphServices = sharePointGraphServices;
            _coBuilderTokenService = coBuilderTokenService;
            _productRepository = productRepository;
            _configurationRepository = configurationRepository;

            _cobuilderAPIConfiguration = _configurationRepository.GetSingle(x => x.Id != 0).Result;
            if(_cobuilderAPIConfiguration == null)
            {
                _cobuilderAPIConfiguration = new CoBuilderConfiguration();
            }
        }

        public async Task<CoBuilderProductDocResponse> GetProductDocuments(string productNumber)
        {
            CoBuilderProductDocResponse productDocumentDetails = new CoBuilderProductDocResponse();
            try
            {
            string coBuilder_ProductNumber = string.Empty;
            string CoBuilder_GTIN = _productRepository.GetSingle(x => x.Number == productNumber).Result.CoBuilder_GTIN ?? "";
            if (!string.IsNullOrEmpty(CoBuilder_GTIN))
            {
               token = await _coBuilderTokenService.GetTokenAsync(_cobuilderAPIConfiguration);
                    //get prodcut number from cobilder
                    var _productDetail =await GetProductNumberByGTIN(CoBuilder_GTIN);
                    coBuilder_ProductNumber = _productDetail.Product.Id.ToString();
                    if (!string.IsNullOrEmpty(token))
                    {
                        if (!string.IsNullOrEmpty(coBuilder_ProductNumber))
                        {
                            client = new HttpClient();
                            client.DefaultRequestHeaders.Add("API-Key", _cobuilderAPIConfiguration.APIKey);
                            client.DefaultRequestHeaders.Add("Authentication", token);
                            var uri = _cobuilderAPIConfiguration.ApiUrl + "/ProductDocuments?productId=" + coBuilder_ProductNumber;

                            HttpResponseMessage response = await client.GetAsync(uri);
                            if (response.IsSuccessStatusCode)
                            {
                                productDocumentDetails = await response.Content.ReadAsAsync<CoBuilderProductDocResponse>();
                            }

                        }
                    }
                }
                return productDocumentDetails;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occured in GetProductDocuments : " + Convert.ToString(ex));

                return productDocumentDetails;
            }


        }
        public async Task<ProductbyGTINResponse> GetProductNumberByGTIN(string gtin)
        {
            token = await _coBuilderTokenService.GetTokenAsync(_cobuilderAPIConfiguration);
            ProductbyGTINResponse productbyGTINResponse = new ProductbyGTINResponse();
            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.Add("API-Key", _cobuilderAPIConfiguration.APIKey);
                client.DefaultRequestHeaders.Add("Authentication", token);
                var uri = _cobuilderAPIConfiguration.ApiUrl + "/products/gtin/" + gtin;

                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    productbyGTINResponse = await response.Content.ReadAsAsync<ProductbyGTINResponse>();
                }
                return productbyGTINResponse;
             }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occured in GetProductbyGTINResponse : " + Convert.ToString(ex));

                return productbyGTINResponse;
            }
        }
        public async Task<CoBuilderLoginResponse> GetToken()
        {
            CoBuilderLoginResponse loginResponse = null;
            try
            {
                client = new HttpClient();
                var queryString = HttpUtility.ParseQueryString(string.Empty);
                var uri = _cobuilderAPIConfiguration.ApiUrl + "/login?username=" + _cobuilderAPIConfiguration.UserName + "&password=" + _cobuilderAPIConfiguration.Password;
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    loginResponse = await response.Content.ReadAsAsync<CoBuilderLoginResponse>();
                }
                return loginResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occured GetToken : " + Convert.ToString(ex));
                return loginResponse;
            }

        }

        public async Task<bool> SyncDocumentFromCoBuilder(string productNo, string parentId)
        {
            try
            {
                if(string.IsNullOrEmpty(productNo) || string.IsNullOrEmpty(parentId)  )
                {
                    return false;
                }
                //  productNo = "2053081";
                List<SharePointItem> sharePointItems = new List<SharePointItem>();
                CoBuilderProductDocResponse result = await GetProductDocuments(productNo);
                if (result!=null)
                {
                    if (result.Documents.Count > 0)
                    {
                        SharePointFolder _folder = await _sharePointGraphServices.FindFolder(parentId, productNo);

                        if (_folder == null)
                        {
                            _folder = await _sharePointGraphServices.CreateFolder(parentId, productNo);
                        }
                        else
                        {
                            sharePointItems = await _sharePointGraphServices.GetFolderItems(_folder.Id);

                            //Delete existing files
                            List<string> fileIds = new List<string>();
                            foreach (var existingFiles in sharePointItems)
                            {
                                fileIds.Add(existingFiles.Id);
                            }
                            if (fileIds.Count > 0)
                            {
                                await _sharePointGraphServices.DeleteMultiple(fileIds);
                            }
                        }

                        Dictionary<string, string> documentTypeFolderIds = new Dictionary<string, string>();

                        foreach (var doc in result.Documents)
                        {
                            string docTypeFolderId = string.Empty;
                            //create folder for each doc type to upload doc insider that
                            if (!string.IsNullOrEmpty(doc.TypeName))
                            {
                                if (documentTypeFolderIds.ContainsKey(doc.TypeName))
                                {
                                    docTypeFolderId = documentTypeFolderIds[doc.TypeName];
                                }
                                else
                                {
                                    var docTypeFolder = await _sharePointGraphServices.FindOrCreateFolder(_folder.Id, doc.TypeName);
                                    docTypeFolderId = docTypeFolder.Id;
                                    documentTypeFolderIds.Add(doc.TypeName, docTypeFolderId);
                                }
                            }

                            if (string.IsNullOrEmpty(docTypeFolderId))
                            {
                                docTypeFolderId = _folder.Id;
                            }

                            string _fileName = string.Empty;
                            if (!doc.Name.Contains('.'))
                            {
                                _fileName = doc.Name + doc.Extension;
                            }
                            else
                            {
                                _fileName = doc.Name;
                            }
                            using (WebClient webClient = new WebClient())
                            {
                                byte[] data = webClient.DownloadData(doc.Path);

                                using (MemoryStream mem = new MemoryStream(data))
                                {
                                    await _sharePointGraphServices.UploadFile_FromStream(docTypeFolderId, mem, _fileName);
                                }

                            }

                        }
                    }
                    
                }
                
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        
    }
}
