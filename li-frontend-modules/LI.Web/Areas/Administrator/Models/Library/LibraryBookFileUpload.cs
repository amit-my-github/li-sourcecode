namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// Library book file class
    /// </summary>
    public class LibraryBookFile
    {
        #region Properties

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of the content.
        /// </summary>
        /// <value>
        /// The type of the content.
        /// </value>
        public string ContentType { get; set; }

        #endregion
    }
}