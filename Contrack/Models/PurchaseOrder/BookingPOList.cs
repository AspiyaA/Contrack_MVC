using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class BookingPOList
    {
        public string bookinguuid { get; set; }
        public List<PurchaseOrderListDTO> polist { get; set; } = new List<PurchaseOrderListDTO>();
        public Result result { get; set; } = new Result();
    }
}