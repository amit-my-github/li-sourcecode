using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    ///Source usage report criteria class. 
    /// </summary>
    public class SourceUsageReportCriteria
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportCriteria"/> class.
        /// </summary>
        public SourceUsageReportCriteria()
        {
            Applications = new List<Application>();
            SubSites = new List<SubSiteInformation>();
            SourceTypes = new List<SourceTypeData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the application data.
        /// </summary>
        /// <value>
        /// The application data.
        /// </value>
        public ICollection<Application> Applications { get; private set; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        public ICollection<SubSiteInformation> SubSites { get; private set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<SourceTypeData> SourceTypes { get; private set; }

        #endregion
    }
}