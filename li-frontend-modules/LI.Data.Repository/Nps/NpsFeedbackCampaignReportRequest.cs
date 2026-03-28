using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// NPS feedback campaign report request class
    /// </summary>
    public class NpsFeedbackCampaignReportRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignReportRequest"/> class.
        /// </summary>
        public NpsFeedbackCampaignReportRequest()
        {
            CompanyIds = new List<int>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; private set; }

        /// <summary>
        /// Gets or sets the type of the usage.
        /// </summary>
        /// <value>
        /// The type of the usage.
        /// </value>
        public string UsageType { get; set; }

        /// <summary>
        /// Gets or sets the type of the user.
        /// </summary>
        /// <value>
        /// The type of the user.
        /// </value>
        public string UserType { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        #endregion
    }
}
