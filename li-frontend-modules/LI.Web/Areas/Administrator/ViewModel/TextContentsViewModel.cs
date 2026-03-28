using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Text contents view model class for website-text and iPad text list page
    /// </summary>
    public class TextContentsViewModel
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="TextContentsViewModel"/> class.
        /// </summary>
        public TextContentsViewModel()
        {
            Languages = new List<LanguageDetail>();
        }

        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the site.
        /// </summary>
        /// <value>
        /// The site.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Website))]
        public string Site { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public ICollection<LanguageDetail>  Languages { get; }

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public List<SubSiteInformation> SubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode { get; set; }

        #endregion
    }
}