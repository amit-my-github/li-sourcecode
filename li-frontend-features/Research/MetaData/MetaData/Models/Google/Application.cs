using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MetaData.Models.Google
{
    public class Application
    {
        public string kind { get; set; }
        public int totalItems { get; set; }
        public IList<Items> items { get; set; }
    }
}