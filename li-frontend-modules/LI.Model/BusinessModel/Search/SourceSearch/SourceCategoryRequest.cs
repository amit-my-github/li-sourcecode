namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source category request class
    /// </summary>
    public class SourceCategoryRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company access requested.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company access requested; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAccessRequested { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent library book.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent library book; otherwise, <c>false</c>.
        /// </value>
        public bool PreventLibraryBook { get; set; }
    }
}
