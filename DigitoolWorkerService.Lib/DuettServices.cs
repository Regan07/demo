using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class DuettServices
    {
        private readonly IConfiguration _configuration;
        public DuettServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SyncSupplierInvoices(Tenant tenant)
        {
            DBRepository<DuettConfiguration> duettConfigRepo = new DBRepository<DuettConfiguration>(_configuration, tenant);
            var duettConfigObj = duettConfigRepo.GetSingle(x => x.Id > 0);
            // FOR TESTING PURPOSE ALONE
            if (duettConfigObj == null)
            {
                return;
                //powerofficeConfigObj = new PowerOfficeConfiguration()
                //{
                //    ApplicationKey = "3cc55ae4-4449-45ba-9471-de4c1c22b5c6", //"6f30da37-836c-49a4-b890-40e3fbdc0c67",//   //
                //    ClientKey = "74172c19-559d-4c87-839e-2afad541cdb4", //"49ebea66-67c2-4a90-a76a-c8e9f6308cf8", // //"fb9643cc-1bb2-46a4-ab29-7b187099a524"; //
                //    Environment = 3
                //};
            }
            //if (duettConfigObj != null
            //    && (duettConfigObj.SupplierInvoicesSyncedAt == null || (duettConfigObj.SupplierInvoicesSyncedAt != null && duettConfigObj.SupplierInvoicesSyncedAt.Value.Date != DateTime.Now.Date)))
            //{

            //}
        }
    }
}
