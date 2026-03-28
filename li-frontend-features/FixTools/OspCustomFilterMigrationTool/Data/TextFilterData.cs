using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OspCustomFilterMigrationTool.Data
{
    [Serializable]
    public class TextFilterData
    {
        public TextFilterData()
        {
            SearchText = string.Empty;
            IsExtendedSearch = false;
        }

        public string SearchText { get; set; }

        public string NotText { get; set; }

        public string ThesaurusOption { get; set; }

        public bool IsExtendedSearch { get; set; }
    }
}
