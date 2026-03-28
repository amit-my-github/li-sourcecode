namespace LI.Web.ViewModel
{
    /// <summary>
    /// Home view model class
    /// </summary>
    public class HomeViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the log on.
        /// </summary>
        /// <value>
        /// The log on.
        /// </value>
        public LogOnViewModel LogOn { get; set; }

        /// <summary>
        /// Gets or sets the site selection.
        /// </summary>
        /// <value>
        /// The site selection.
        /// </value>
        public SiteSelectionViewModel SiteSelection { get; set; }

        /// <summary>
        /// Gets or sets the return URL.
        /// </summary>
        /// <value>
        /// The return URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ReturnUrl { get; set; }


        #endregion
    }
}