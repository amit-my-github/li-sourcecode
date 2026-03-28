using System;

namespace LI.Web.Model
{
    /// <summary>
    /// Search Parameter Class
    /// </summary>
    [Serializable]
    public class SearchParameter
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }
        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }
    }
}