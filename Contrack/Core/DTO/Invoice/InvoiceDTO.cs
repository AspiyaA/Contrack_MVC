using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Web;
using System.Web.UI.WebControls;

namespace Contrack
{
    public class InvoiceDTO
    {
        public EncryptedData AgencyDetailID { get; set; } = new EncryptedData();
        public EncryptedData ClientDetailID { get; set; } = new EncryptedData();
        public FormattedValue<DateTime> InvoiceDate { get; set; } = new FormattedValue<DateTime>();
        public FormattedValue<DateTime> DueDate { get; set; } = new FormattedValue<DateTime>();
        public EncryptedData InvoiceID { get; set; } = new EncryptedData();
        public string InvoiceUUID { get; set; } = "";
        public string InvoiceNo { get; set; } = "";
        public string Currency { get; set; } = "USD";
        public string BillTo { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string AgencyName { get; set; } = "";
        public string ClientName { get; set; } = "";
        public string StatusName { get; set; } = "";
        public string CreatedUser { get; set; } = "";
        public bool IsDirectInvoice { get; set; } = false;
        public List<InvoiceDetailsDTO> InvoiceDetails { get; set; } = new List<InvoiceDetailsDTO>();
        public EncryptedData QuoteId { get; set; } = new EncryptedData();
        public string QuoteUUIDID { get; set; } = "";
        public string QuoteNo { get; set; } = "";
        public List<DocumentDTO> Documents { get; set; } = new List<DocumentDTO>();
        public FormattedValue<int> Status { get; set; } = new FormattedValue<int>();
        public Result Result = new Result();
    }

    public class InvoiceHeader
    {
        public int invoiceid { get; set; } = 0;
        public string invoiceuuid { get; set; } = "";
        public int purchaseintentid { get; set; } = 0;
        public int quotationid { get; set; } = 0;
        public DateTime invoicedate { get; set; }
        public DateTime duedate { get; set; }
        public int agencydetailid { get; set; } = 0;
        public int clientdetailid { get; set; } = 0;
        public string currency { get; set; } = "";
        public string billto { get; set; } = "";
        public string comments { get; set; } = "";
        public int appid { get; set; } = 0;
        public bool isdirectinvoice { get; set; } = false;
        public decimal subtotalamount { get; set; } = 0;
        public decimal taxtotal { get; set; } = 0;
        public decimal grandtotal { get; set; } = 0;
    }

    public class InvoiceDetails
    {
        public int invoicedetailid { get; set; } = 0;
        public string invoicedetailuuid { get; set; } = "";
        public int invoiceid { get; set; } = 0;
        public string itemname { get; set; } = "";
        public string remarks { get; set; } = "";
        public string uom { get; set; } = "";
        public decimal quantity { get; set; } = 0;
        public decimal amount { get; set; } = 0;
        public decimal tax { get; set; } = 0;
        public bool isdeleted { get; set; } = false;
    }
}