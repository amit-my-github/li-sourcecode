using AutoMapper;
using System.Linq;
using System.Xml.Linq;
using LI.BusinessLayer.Mapping.AlertMapping;

namespace CustomerSegmentUpdaterTool.Mapping
{

    /// <summary>
    /// Customer Segment Mapping Class.
    /// </summary>
    public static class CustomerSegmentMapping
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            DataRowToObjectMapping.Configure();
        }

        #endregion
    }
}
