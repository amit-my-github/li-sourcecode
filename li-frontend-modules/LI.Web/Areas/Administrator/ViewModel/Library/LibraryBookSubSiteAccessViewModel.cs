namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library Book Collection Sub Site Access Class
    /// </summary>
    public class LibraryBookSubSiteAccessViewModel
    {

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access.
        /// </summary>
        /// <value>
        /// true if this instance is access; otherwise, false.
        /// </value>
        public bool IsAccess { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }
    }
}