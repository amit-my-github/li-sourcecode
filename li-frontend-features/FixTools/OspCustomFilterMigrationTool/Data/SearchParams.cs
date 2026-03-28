using System;
using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Data
{
    [Serializable]
    public class SearchParams
    {
        public SearchParams()
        {
            FullName = string.Empty;
            FacetType = string.Empty;
            IsSpecialFilterUsed = false;
            SpecialFilter = string.Empty;
            AllSearchParams = new List<SearchParams>();
            IsAdvance = false;
            IsQueryFacet = false;
        }

        public string FullName { get; set; }

        public string SolrFilter { get; set; }

        public string FacetType { get; set; }

        public bool IsSpecialFilterUsed { get; set; }

        public string SpecialFilter { get; set; }

        public List<SearchParams> AllSearchParams { get; set; }

        public bool IsAdvance { get; set; }

        public bool IsQueryFacet { get; set; }
    }
}
