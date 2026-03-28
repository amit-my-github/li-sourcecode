using System.IO;

namespace LI.Core.IO.Data
{
    /// <summary>
    /// Web dav request data class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
    public class WebDavRequestData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the file data.
        /// </summary>
        /// <value>
        /// The file data.
        /// </value>
        public MemoryStream FileData { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the name of the directory.
        /// </summary>
        /// <value>
        /// The name of the directory.
        /// </value>
        public string Directory { get; set; }

        #endregion
    }
}
