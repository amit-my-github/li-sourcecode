namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// 
    /// </summary>
    public class BookLicense
    {
        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the extend license.
        /// </summary>
        /// <value>
        /// The extend license.
        /// </value>
        public bool ExtendLicense { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }
    }
}