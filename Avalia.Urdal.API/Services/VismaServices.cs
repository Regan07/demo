using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services
{
    public class VismaServices : IVismaServices
    {
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;

        public VismaServices(IDBRepository<InvoiceItem> invoiceItemsRepository)
        {
            _invoiceItemsRepository = invoiceItemsRepository;
        }

        public bool Export(Invoice invoice)
        {

            var invoiceItems = _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);
            return true;
        }

    }
}
