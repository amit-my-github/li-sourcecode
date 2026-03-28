using System;
using System.Collections.Generic;

namespace OspCustomFilterMigrationTool.Data
{
    [Serializable]
    public class CSBreadcrumbData
    {
        public CSBreadcrumbData()
        {
            CSFillterDataList = new Dictionary<int, CSFillterData>();
        }

        public Dictionary<int, CSFillterData> CSFillterDataList { get; set; }
    }
}
