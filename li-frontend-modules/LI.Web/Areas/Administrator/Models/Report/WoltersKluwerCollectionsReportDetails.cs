using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Wolters kluwer collections report details class
    /// </summary>
    public class WoltersKluwerCollectionsReportDetails
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportDetails"/> class.
        /// </summary>
        public WoltersKluwerCollectionsReportDetails()
        {
            Collections = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publication.
        /// </summary>
        /// <value>
        /// The publication.
        /// </value>
        public string Publication { get; set; }

        /// <summary>
        /// Gets or sets the collections.
        /// </summary>
        /// <value>
        /// The collections.
        /// </value>
        public ICollection<string> Collections { get; private set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public string LawArea { get; set; }

        #endregion
    }
}