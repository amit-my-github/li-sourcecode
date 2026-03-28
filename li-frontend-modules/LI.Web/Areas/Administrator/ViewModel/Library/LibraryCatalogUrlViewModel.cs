using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel.Library
{
    /// <summary>
    /// Library catalog URL view model class
    /// </summary>
    public class LibraryCatalogUrlViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalogUrl.Url)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogUrl))]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [InputValidation]
        [MaximumLength(LibraryCatalogUrl.Title)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LibraryCatalogUrlTitle))]
        public string Title { get; set; }

        #endregion
    }
}