using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Nps
{
    /// <summary>
    /// NPS user meta data class
    /// </summary>
    public class NpsUserMetadata
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsUserMetadata"/> class.
        /// </summary>
        public NpsUserMetadata()
        {
            PreviousNpsScores = new List<NpsReportChartData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the first log on date.
        /// </summary>
        /// <value>
        /// The first log on date.
        /// </value>
        public DateTime? FirstLogOnDate { get;set;}

        /// <summary>
        /// Gets or sets the total log on count.
        /// </summary>
        /// <value>
        /// The total log on count.
        /// </value>
        public string TotalLogOnCount { get; set; }

        /// <summary>
        /// Gets or sets the total searches.
        /// </summary>
        /// <value>
        /// The total searches.
        /// </value>
        public string TotalSearches { get; set; }

        /// <summary>
        /// Gets or sets the total document clicks.
        /// </summary>
        /// <value>
        /// The total document clicks.
        /// </value>
        public string TotalDocumentClicks { get; set; }

        /// <summary>
        /// Gets or sets the total dossiers created.
        /// </summary>
        /// <value>
        /// The total dossiers created.
        /// </value>
        public string TotalDossiersCreated { get; set; }

        /// <summary>
        /// Gets or sets the total alerts created.
        /// </summary>
        /// <value>
        /// The total alerts created.
        /// </value>
        public string TotalAlertsCreated { get; set; }

        /// <summary>
        /// Gets the previous NPS scores.
        /// </summary>
        /// <value>
        /// The previous NPS scores.
        /// </value>
        public ICollection<NpsReportChartData> PreviousNpsScores { get; private set; }

        #endregion
    }
}
