namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Law conversion detail view model class
    /// </summary>
    public class LawConversionDetailViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets from search number.
        /// </summary>
        /// <value>
        /// From search number.
        /// </value>
        public string FromSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets to search number.
        /// </summary>
        /// <value>
        /// To search number.
        /// </value>
        public string ToSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        public string FromLabel { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        public string ToLabel { get; set; }

        /// <summary>
        /// Gets or sets the name of from law.
        /// </summary>
        /// <value>
        /// The name of from law.
        /// </value>
        public string FromLawName { get; set; }

        /// <summary>
        /// Converts to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        public string ToLawName { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        #endregion
    }
}