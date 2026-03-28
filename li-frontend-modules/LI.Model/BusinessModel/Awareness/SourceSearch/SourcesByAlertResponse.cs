using System.Collections.Generic;
using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.Model.BusinessModel.Awareness.SourceSearch
{
    /// <summary>
    /// Sources by alert response class
    /// </summary>
    public class SourcesByAlertResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public List<SourceItem> Sources { get; set; }
    }
}
