using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class InvoiceDetailsDTO
    {
        public int InvoiceDetailID { get; set; } = 0;
        public string InvoiceDetailUUID { get; set; } = "";
        public string Description { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string UOM { get; set; } = "";
        public decimal Qty { get; set; } = 0;
        public decimal InvoiceAmount { get; set; } = 0;
        public decimal Tax { get; set; } = 0;
        public EncryptedData QuoteDetailID { get; set; } = new EncryptedData();
        public string QuoteDetailUUID { get; set; } = "";
        public decimal QuoteQty { get; set; } = 0;
        public decimal QuoteAmount { get; set; } = 0;
        public bool IsDeleted { get; set; } = false;
    }
}