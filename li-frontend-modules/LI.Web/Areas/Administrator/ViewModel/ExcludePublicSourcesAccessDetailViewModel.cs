namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Exclude public source access detail view model class.
    /// </summary>
    public class ExcludePublicSourcesAccessDetailViewModel
    {
        /// <summary>
        /// Gets or sets the title identifier.
        /// </summary>
        /// <value>
        /// The title identifier.
        /// </value>
        public int TitleId { get; set; }

        /// <summary>
        /// Gets or sets the name of the title.
        /// </summary>
        /// <value>
        /// The name of the title.
        /// </value>
        public string TitleName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is excluded; otherwise, <c>false</c>.
        /// </value>
        public bool IsExcluded { get; set; }
    }
}