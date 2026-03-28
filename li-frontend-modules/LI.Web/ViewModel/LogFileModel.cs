namespace LI.Web.ViewModel
{
    /// <summary>
    /// Log file model class
    /// </summary>
    public class LogFileModel
    {
        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the size of the file.
        /// </summary>
        /// <value>
        /// The size of the file.
        /// </value>
        public long FileSize { get; set; }

        /// <summary>
        /// Gets or sets the date of last write to the file.
        /// </summary>
        /// <value>
        /// The date of last write to the file
        /// </value>
        public string DateLastWrite { get; set; }
    }
}