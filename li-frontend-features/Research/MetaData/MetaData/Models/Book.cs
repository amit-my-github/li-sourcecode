using MetaData.Models.Google;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MetaData.Models
{
    public class Book
    {

        public string isbn { get; set; }

        public List<Metadata> BookDetails { get; set; }


        public Application Application { get; set; }
}
}