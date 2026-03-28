using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report response class
    /// </summary>
    public class WoltersKluwerCollectionsReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportResponse"/> class.
        /// </summary>
        public WoltersKluwerCollectionsReportResponse()
        {
            WoltersKluwerCollectionsReportData = new List<WoltersKluwerCollectionsReportData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the product overview report data.
        /// </summary>
        /// <value>
        /// The product overview report data.
        /// </value>
        public ICollection<WoltersKluwerCollectionsReportData> WoltersKluwerCollectionsReportData { get; private set; }

        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        #endregion
    }
}
