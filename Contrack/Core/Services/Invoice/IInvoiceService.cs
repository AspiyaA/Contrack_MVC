using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contrack
{
    public interface IInvoiceService
    {
        void SaveInvoice(Invoice invoice);
        Invoice GetInvoiceByUUID(string invoiceUuid);
        void DeleteInvoiceByUUID(string invoiceUuid);
        Invoice SaveInvoiceLineItem(InvoiceDetailsDTO invoiceDetails);
        InvoiceDetailsDTO InvoiceModal(InvoiceDetailsDTO invoicedetail, string detailuuid);
        List<InvoiceList> GetInvoiceList(InvoiceListFilter filter);
        List<InvoiceStatusCountDTO> GetInvoiceStatusCount(InvoiceListFilter filter);
    }
}
