using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class StatusTabModal
    {
        public bool ActiveTab { get; set; } = false;
        public string Title { get; set; } = "";
        public long Count { get; set; } = 0;
        public string Url { get; set; } = "";
        public string TooltipId { get; set; } = "";
    }
}