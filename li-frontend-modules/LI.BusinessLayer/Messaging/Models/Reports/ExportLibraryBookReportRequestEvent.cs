using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export library book report event class
    /// </summary>
    public class ExportLibraryBookReportRequestEvent
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportLibraryBookReportRequestEvent"/> class.
        /// </summary>
        public ExportLibraryBookReportRequestEvent()
        {
            CompanyIds = new List<int>();
            Publishers = new List<string>();
            PublicationTitles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; private set; }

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
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public ICollection<string> PublicationTitles { get; private set; }

        #endregion
    }
}
