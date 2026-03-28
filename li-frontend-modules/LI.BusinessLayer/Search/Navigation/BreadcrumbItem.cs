namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Breadcrumb item class
    /// </summary>
    public class BreadcrumbItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>Gets or sets a value indicating whether this instance is negative.</summary>
        /// <value>
        ///   <c>true</c> if this instance is negative; otherwise, <c>false</c>.
        /// </value>
        public bool IsNegative { get; set; }

        #endregion
    }
}
