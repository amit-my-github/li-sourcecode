using LI.Model.BusinessModel.Search.SpecialFeature;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Law conversion table view model class
    /// </summary>
    public class LawConversionTableViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public LawConversionResponse Response { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show navigator link.
        /// </summary>
        /// <value>
        /// True, if show navigator link; otherwise, false.
        /// </value>
        public bool ShowNavigatorLink { get; set; }

        #endregion
    }
}