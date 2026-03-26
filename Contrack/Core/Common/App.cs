using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Contrack
{
    public class App
    {
        public EncryptedData ID { get; set; } = new EncryptedData();
        public string AppName { get; set; } = "";
        public string Icon { get; set; } = "";
    }
}