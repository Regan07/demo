//using Avalia.Urdal.BLL.Interfaces;
//using Avalia.Urdal.Cache.Interfaces;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Avalia.Urdal.DTO;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.BLL
//{
//    public class ProductGroupServices : IProductGroupServices
//    {
//        private readonly IDBRepository<ProductGroup> _dBRepository;
//        private readonly ICacheServices<ProductGroup> _cacheServices;
//        public ProductGroupServices(IDBRepository<ProductGroup> dBRepository,
//            ICacheServices<ProductGroup> cacheServices)
//        {
//            _dBRepository = dBRepository;
//            _cacheServices = cacheServices;
//        }

//        public async Task<IEnumerable<ProductGroup>> GetAll()
//        {
//            //read from cache
//            var cacheResult = await _cacheServices.GetListAsync();
//            if (cacheResult != null && cacheResult.Count > 0)
//            {
//                return cacheResult;
//            }
//            //if nothing from found from cache, then read from DB
//            var dbResults = await _dBRepository.GetAll();
//            dbResults = dbResults.OrderBy(x => x.Name);
//            //store on cache before return to client
//            await _cacheServices.SetListAsync(dbResults);
//            return dbResults;
//        }

//        public async Task<IEnumerable<ProductGroup>> GetActive(MultipleIntIds ids)
//        {
//            //read from cache
//            var cacheResult = await _cacheServices.GetListAsync();
//            if (cacheResult != null && cacheResult.Count > 0)
//            {
//                cacheResult = cacheResult.Where(x => x.IsActive == true).ToList();
//                if (ids != null && ids.ids != null && ids.ids.Count > 0)
//                {
//                    cacheResult = cacheResult.Where(x => ids.ids.Contains(x.Id)).ToList();
//                }
//                return cacheResult;
//            }
//            //if nothing from found from cache, then read from DB
//            var dbResults = await _dBRepository.GetAll();
//            dbResults = dbResults.OrderBy(x => x.Name);
//            //store on cache before return to client
//            await _cacheServices.SetListAsync(dbResults);

//            //MUST DO THIS CONDITION AFTER SAVING TO CACHE
//            dbResults = dbResults.Where(x => x.IsActive == true);
//            if (ids != null && ids.ids != null && ids.ids.Count > 0)
//            {
//                dbResults = dbResults.Where(x => ids.ids.Contains(x.Id));
//            }

//            return dbResults;
//        }

//        public async Task<ProductGroup> GetById(int id)
//        {
//            return await _dBRepository.GetById(id);
//        }

//        [HttpPost]
//        public async Task<ProductGroup> Add(ProductGroup obj)
//        {
//            //validate number
//            var existingWithSameNumber = await _dBRepository.GetSingle(x => !string.IsNullOrEmpty(x.Number) && x.Number == obj.Number);
//            if (existingWithSameNumber != null)
//            {
//                throw new Exception("A group with same number already!");
//            }

//            var newObj = await _dBRepository.Add(obj);
//            // sync to integrations
//            newObj = await _syncForIntegrations.On_ProductGroupCreate(newObj);

//            await UpdateDefaultListItem(newObj);

//            //delete cache
//            await ClearCache();

//            return newObj;
//        }

//        public async Task<ProductGroup> Update(int id, [FromBody] Dictionary<string, object> parameters)
//        {
//            var obj = await _dBRepository.GetById(id);
//            if (obj != null)
//            {
//                var newObj = await _dBRepository.Update(obj, parameters);
//                await UpdateDefaultListItem(newObj);

//                //delete cache
//                await ClearCache();

//                return newObj;
//            }
//            else
//            {
//                return null;
//            }
//        }

//        public async Task<ProductGroup> Update(ProductGroup obj)
//        {
//            var newObj = await _dBRepository.Update(obj);
//            await UpdateDefaultListItem(newObj);

//            //delete cache
//            await ClearCache();

//            return newObj;
//        }

//        public async Task<ProductGroup> Update(ProductGroup obj, [FromBody] Dictionary<string, object> parameters)
//        {
//            var newObj = await _dBRepository.Update(obj, parameters);
//            await UpdateDefaultListItem(newObj);

//            //delete cache
//            await ClearCache();

//            return newObj;
//        }

//        public async Task<ActionResult<bool>> Delete(int id)
//        {
//            var obj = await _dBRepository.GetById(id);
//            if (obj != null)
//            {
//                var response = await _dBRepository.Delete(obj);

//                //delete cache
//                await ClearCache();

//                return response;
//            }
//            else
//            {
//                return false;
//            }
//        }

//        public async Task<ActionResult<bool>> Delete(ProductGroup obj)
//        {
//            if (obj != null)
//            {
//                var response = await _dBRepository.Delete(obj);
//                //delete cache
//                await ClearCache();

//                return response;
//            }
//            else
//            {
//                return false;
//            }
//        }

//        public async Task<bool> DeleteMultiple(MultipleIntIds ids)
//        {
//            if (ids != null && ids.ids != null)
//            {
//                bool response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

//                //delete cache
//                await ClearCache();

//                return response;
//            }
//            else
//            {
//                return false;
//            }
//        }

//        private async Task ClearCache()
//        {
//            await _cacheServices.DeleteKey();
//        }

//        private async Task UpdateDefaultListItem(ProductGroup obj)
//        {
//            if (obj.IsDefault != null && (bool)obj.IsDefault)
//            {
//                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
//                foreach (var item in allRecords)
//                {
//                    if (item.Id != obj.Id)
//                    {
//                        var param = new Dictionary<string, object>();
//                        param.Add(nameof(item.IsDefault).ToLower(), false);
//                        await _dBRepository.Update(item, param);
//                    }
//                }
//            }
//        }
//    }
//}
