using System;

namespace OspCustomFilterMigrationTool.Data
{
    [Serializable]
    public class CSFillterData
    {
        public enum CSFilterType
        {
            None,
            Bron,
            Navigation
        }

        public CSFillterData()
        {
            FilterType = CSFilterType.None;
            NavData = null;
            BronData = null;
        }

        public CSFilterType FilterType { get; set; }

        public SearchParams NavData { get; set; }

        public BronData BronData { get; set; }
    }
}
