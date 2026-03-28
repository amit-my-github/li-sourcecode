using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document Snippets Request Class
    /// </summary>
    public class DocumentSnippetsRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSnippetsRequest"/> class.
        /// </summary>
        public DocumentSnippetsRequest()
        {
            DocumentIds = new List<string>();
            ExcludedFilters = new List<string>();
        }

        /// <summary>
        /// Gets the documents ids.
        /// </summary>
        /// <value>
        /// The documents ids.
        /// </value>
        public ICollection<string> DocumentIds { get; private set; }
        
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

    }
}
