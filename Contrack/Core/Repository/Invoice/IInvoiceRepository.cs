using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contrack
{ 
    public interface IInvoiceRepository
    {
        Result SaveInvoice(string headerdata, string detailsdata);
        InvoiceDTO GetInvoiceByUUID(string invoiceUuid, bool fetchdocuments);
        Result DeleteInvoiceByUUID(string invoiceUuid);
        List<InvoiceListDTO> GetInvoiceList(InvoiceListFilter filter);
        List<InvoiceStatusCountDTO> GetInvoiceStatusCount(InvoiceListFilter filter);
    }
}
