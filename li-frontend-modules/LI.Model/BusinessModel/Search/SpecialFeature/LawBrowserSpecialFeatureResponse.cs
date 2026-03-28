using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Law browser special feature response class.
    /// </summary>
    public class LawBrowserSpecialFeatureResponse
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="LawBrowserSpecialFeatureResponse"/> class.
        /// </summary>
        public LawBrowserSpecialFeatureResponse()
        {
            SpecialFeatureLinks = new List<SpecialFeatureLink>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search number.
        /// </summary>
        /// <value>
        /// The search number.
        /// </value>
        public string SearchNumber { get; set; }

        /// <summary>
        /// Gets or sets the article number.
        /// </summary>
        /// <value>
        /// The article number.
        /// </value>
        public string ArticleNumber { get; set; }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <value>
        /// The special features.
        /// </value>
        public ICollection<SpecialFeatureLink> SpecialFeatureLinks { get; }

        #endregion
    }
}
