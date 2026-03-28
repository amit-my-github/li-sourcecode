using System;
using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Data
{
    [Serializable]
    public class BronData
    {
        public BronData()
        {
            SolrFilter = string.Empty;
            DisplayCode = string.Empty;
            IsInternalBron = false;
            IsAdvanceSelection = false;
            AllBronData = new List<BronData>();
        }

        public string FullName { get; set; }

        public string DisplayCode { get; set; }

        public string SolrFilter { get; set; }

        public bool IsInternalBron { get; set; }

        public bool IsAdvanceSelection { get; set; }

        public List<BronData> AllBronData { get; set; }
    }
}
