using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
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
            WoltersKluwerCollectionsReportDetails = new List<WoltersKluwerCollectionsReportDetails>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the wolters kluwer collections report data.
        /// </summary>
        /// <value>
        /// The wolters kluwer collections report data.
        /// </value>
        public ICollection<WoltersKluwerCollectionsReportDetails> WoltersKluwerCollectionsReportDetails { get; private set; }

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