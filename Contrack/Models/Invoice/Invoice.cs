using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class Invoice
    {
        public InvoiceDTO Invoicemodel { get; set; } = new InvoiceDTO();
        public ContainerBookingDTO Booking { get; set; } = new ContainerBookingDTO();
        public List<ChatDTO> comments { get; set; } = new List<ChatDTO>();
        public Result Result { get; set; }
    }
}