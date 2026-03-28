namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Library book cache response class
    /// </summary>
    public class LibraryBookCacheResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the length of the file.
        /// </summary>
        /// <value>
        /// The length of the file.
        /// </value>
        public long? FileLength { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] Data { get; set; }

        #endregion  
    }
}
