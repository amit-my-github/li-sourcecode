using LI.Web.Model;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// SiteSelectionViewModel
    /// </summary>
    public class SiteSelectionViewModel : BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the site selection.
        /// </summary>
        /// <value>
        /// The site selection.
        /// </value>
        public SiteSelection SubSiteSelection { get; set; }

        /// <summary>
        /// Gets or sets the selected sub site.
        /// </summary>
        /// <value>
        /// The selected sub site.
        /// </value>
        public string SelectedSubSite { get; set; }

        /// <summary>
        /// Gets or sets the sub site selection json.
        /// </summary>
        /// <value>
        /// The sub site selection json.
        /// </value>
        public string SubSiteSelectionJson { get; set; }

        #endregion
    }
}