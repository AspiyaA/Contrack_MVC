using System;

namespace Contrack
{
    public class PurchaseOrderListDTO
    {
        public TableCounts rowcount { get; set; } = new TableCounts();
        public EncryptedData poid { get; set; } = new EncryptedData();
        public string pouuid { get; set; } = "";
        public string pocode { get; set; } = "";
        public string vendor_name { get; set; } = "";
        public string agencyname { get; set; } = "";
        public long no_of_items { get; set; } = 0;
        public FormattedValue<decimal> total_amount { get; set; } = new FormattedValue<decimal>();
        public string currency { get; set; } = "USD";
        public FormattedValue<DateTime> issuedate { get; set; } = FormatConvertor.ToDateTimeFormat(DateTime.MinValue);
        public string createdby_fullname { get; set; } = "";
        public FormattedValue<int> status { get; set; } = new FormattedValue<int>();
        public bool isdirectpo { get; set; } = true;
        public string jobid { get; set; } = "";
        public FormattedValue<int> AppID { get; set; } = new FormattedValue<int>();
    }
}