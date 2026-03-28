using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Law browser highlight term response class
    /// </summary>
    public class LawBrowserHighlightTermResponse
    {
        /// <summary>
        /// Gets or sets the normal.
        /// </summary>
        /// <value>
        /// The normal list of string.
        /// </value>
        public List<string> Normal { get; set; }

        /// <summary>
        /// Gets or sets the Nts.
        /// </summary>
        /// <value>
        /// The NTs list of string.
        /// </value>
        public List<string> NTs { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

    }

}