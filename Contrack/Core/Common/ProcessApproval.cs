using NPOI.OpenXmlFormats.Dml.Chart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class ProcessApproval
    {
        public int Status { get; set; } = 0;
        public decimal Amount { get; set; } = 0;
        public decimal TemplatePrice { get; set; } = 0;
        public string Uuid { get; set; } = "";
        public EncryptedData Id { get; set; } = new EncryptedData();
        public EncryptedData AgencyDetailId { get; set; } = new EncryptedData();

    }
}