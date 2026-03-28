using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Special feature redirect request class.
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class SpecialFeatureRedirectViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [BindAlias("docid")]
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        [BindAlias("link")]
        public string SpecialFeatureName { get; set; } 

        #endregion

    }
}