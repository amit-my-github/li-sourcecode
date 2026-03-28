using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Copy library document information view model class
    /// </summary>
    public class CopyLibraryDocumentInfoViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the reference.
        /// </summary>
        /// <value>
        /// The reference.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CopySourceReference))]
        public string Reference { get; set; }

        /// <summary>
        /// Gets or sets the selected text.
        /// </summary>
        /// <value>
        /// The selected text.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SelectedText))]
        public string SelectedText { get; set; }

        #endregion
    }
}