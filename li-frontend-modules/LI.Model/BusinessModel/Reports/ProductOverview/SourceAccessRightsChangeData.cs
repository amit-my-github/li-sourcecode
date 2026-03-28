using System;

namespace LI.Model.BusinessModel.Reports.ProductOverview
{
    /// <summary>
    /// Source access rights change data class
    /// </summary>
    public class SourceAccessRightsChangeData
    {
        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>
        /// The run identifier.
        /// </value>
        public long RunId { get; set; }
    }
}
