using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Models.Library
{
    #region Properties

    /// <summary>
    /// LibraryCatalogPresentationRequest
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class LibraryCatalogPresentationRequest
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [BindAlias("docId")]
        public string DocumentId { get; set; }


        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        [BindAlias("srcfrm")]
        public string OpenFrom { get; set; }

        #endregion
    }
}