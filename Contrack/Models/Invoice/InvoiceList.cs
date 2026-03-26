using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class InvoiceList
    {
        public MasterMenus menu { get; set; } = new MasterMenus();
        public InvoiceListDTO invoiceList { get; set; } = new InvoiceListDTO();
        public Result result { get; set; }
    }
}