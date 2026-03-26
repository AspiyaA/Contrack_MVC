using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class InvoiceListFilter
    {
        public InvoiceFilter filters { get; set; } = new InvoiceFilter();
        public string sortby { get; set; } = "";
        public string sortdirection { get; set; } = "DESC";
        public string searchstr { get; set; } = "";
        public int startindex { get; set; } = 0;
        public int noofrows { get; set; } = 10;
        public List<InvoiceStatusCountDTO> StatusCount { get; set; } = new List<InvoiceStatusCountDTO>();

        public int GetFilterCount()
        {
            int count = 0;

            if (!string.IsNullOrEmpty(filters.startdate) && !string.IsNullOrEmpty(filters.enddate))
                count++;
            if (filters.agencyuuids.Count > 0)
                count++;
            if (filters.clientuuids.Count > 0)
                count++;
            if (filters.createdby.Count > 0)
                count++;
            if (filters.statuslist.Count > 0)
                count++;
            if (!string.IsNullOrEmpty(filters.invoiceno))
                count++;
            if (!string.IsNullOrEmpty(filters.quotationno))
                count++;
            if (!string.IsNullOrEmpty(filters.jobid))
                count++;
            if (!string.IsNullOrEmpty(filters.currency))
                count++;
            if (filters.amountrangefrom > 0 || filters.amountrangeto > 0)
                count++;

            return count;
        }
    }

    public class InvoiceFilter
    {
        public string startdate { get; set; } = "";
        public string enddate { get; set; } = "";
        public List<string> agencyuuids { get; set; } = new List<string>();
        public List<string> clientuuids { get; set; } = new List<string>();
        public List<int> statuslist { get; set; } = new List<int>();
        public List<int> createdby { get; set; } = new List<int>();
        public string invoiceno { get; set; } = "";
        public string quotationno { get; set; } = "";
        public string jobid { get; set; } = "";
        public string currency { get; set; } = "";
        public decimal amountrangefrom { get; set; } = 0;
        public decimal amountrangeto { get; set; } = 0;
    }

    public class InvoiceStatusCountDTO
    {
        public int StatusId { get; set; }
        public long StatusCount { get; set; }
    }
}