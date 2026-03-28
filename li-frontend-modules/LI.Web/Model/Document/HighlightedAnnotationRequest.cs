using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model.Document
{
    /// <summary>
    /// Highlighted annotation request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class HighlightedAnnotationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [BindAlias("fq")]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the return URL.
        /// </summary>
        /// <value>
        /// The return URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [BindAlias("ru")]
        public string ReturnUrl { get; set; }

        #endregion
    }
}