using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class InvoiceListDTO
    {
        public int RowIndex { get; set; }
        public int TotalCount { get; set; }
        public EncryptedData InvoiceId { get; set; } = new EncryptedData();
        public string InvoiceUuid { get; set; } = "";
        public string InvoiceNo { get; set; } = "";
        public int QuotationId { get; set; } = 0;
        public bool IsDirectInvoice { get; set; } = false;
        public FormattedValue<DateTime> InvoiceDate { get; set; } = new FormattedValue<DateTime>();
        public FormattedValue<DateTime> DueDate { get; set; } = new FormattedValue<DateTime>();
        public int AgencyDetailId { get; set; } = 0;
        public int ClientDetailId { get; set; } = 0;
        public int CreatedBy { get; set; } = 0;
        public string CreatedByUsername { get; set; } = "";
        public FormattedValue<DateTime> CreatedAt { get; set; } = new FormattedValue<DateTime>();
        public string CreatedAtFormat { get; set; } = "";
        public string Currency { get; set; } = "";
        public decimal SubTotalAmount { get; set; } = 0;
        public decimal TaxTotal { get; set; } = 0;
        public decimal GrandTotal { get; set; } = 0;
        public string AgencyName { get; set; } = "";
        public string ClientName { get; set; } = "";
        public FormattedValue<int> Status { get; set; } = new FormattedValue<int>();
        public string Remarks { get; set; } = "";
        public int TotalNoOfRows { get; set; } = 0;
    }
}