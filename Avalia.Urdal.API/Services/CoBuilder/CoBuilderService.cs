using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.CoBuilder;
using Avalia.Urdal.API.Services.CoBuilder.CoBuilderToken;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services.CoBuilder
{
    public class CoBuilderService : ICoBuilderService
    {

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

        }

        private async Task<CoBuilderConfiguration> getConfiguration()
        {
            var _cobuilderAPIConfiguration = await _configurationRepository.GetSingle(x => x.Id != 0);
            if (_cobuilderAPIConfiguration == null)
            {
                _cobuilderAPIConfiguration = new CoBuilderConfiguration();
            }
            return _cobuilderAPIConfiguration;
        }

        public async Task<CoBuilderProductDocResponse> GetProductDocuments(string productNumber)
        {
            var _cobuilderAPIConfiguration = await getConfiguration();
            CoBuilderProductDocResponse productDocumentDetails = new CoBuilderProductDocResponse();
            try
            {
                string coBuilder_ProductNumber = string.Empty;
                var productObj = await _productRepository.GetSingle(x => x.Number == productNumber);
                if (productObj != null)
                {
                    string CoBuilder_GTIN = productObj.CoBuilder_GTIN ?? productObj.Number;
                    if (!string.IsNullOrEmpty(CoBuilder_GTIN))
                    {
                        string token = await _coBuilderTokenService.GetTokenAsync(_cobuilderAPIConfiguration);
                        //get prodcut number from cobilder
                        var _productDetail = await GetProductNumberByGTIN(CoBuilder_GTIN);
                        coBuilder_ProductNumber = _productDetail.Product.Id.ToString();
                        if (!string.IsNullOrEmpty(token))
                        {
                            if (!string.IsNullOrEmpty(coBuilder_ProductNumber))
                            {
                                var client = new HttpClient();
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
            var _cobuilderAPIConfiguration = await getConfiguration();
            string token = await _coBuilderTokenService.GetTokenAsync(_cobuilderAPIConfiguration);
            ProductbyGTINResponse productbyGTINResponse = new ProductbyGTINResponse();
            try
            {
                var client = new HttpClient();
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
            var _cobuilderAPIConfiguration = await getConfiguration();
            CoBuilderLoginResponse loginResponse = null;
            try
            {
                var client = new HttpClient();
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
                if (string.IsNullOrEmpty(productNo) || string.IsNullOrEmpty(parentId))
                {
                    return false;
                }
                //  productNo = "2053081";
                List<SharePointItem> sharePointItems = new List<SharePointItem>();
                CoBuilderProductDocResponse result = await GetProductDocuments(productNo);
                if (result != null)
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
                                    if (docTypeFolder != null)
                                    {
                                        docTypeFolderId = docTypeFolder.Id;
                                        documentTypeFolderIds.Add(doc.TypeName, docTypeFolderId);
                                    }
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
