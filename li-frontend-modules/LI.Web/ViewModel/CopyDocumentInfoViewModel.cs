using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Used for CopyDocumentInfo lightbox
    /// </summary>
    public class CopyDocumentInfoViewModel
    {
        /// <summary>
        /// Gets or sets the document information.
        /// </summary>
        /// <value>
        /// The document information.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Title))]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the document information.
        /// </summary>
        /// <value>
        /// The document information.
        /// </value>
        
        public string DocumentInfo { get; set; }

        /// <summary>
        /// Gets or sets the source URL.
        /// </summary>
        /// <value>
        /// The source URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Source))]
        public string SourceUrl { get; set; }

        /// <summary>
        /// Gets or sets the reference.
        /// </summary>
        /// <value>
        /// The reference.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CopySourceReference))]
        public string Reference { get; set; }
    }
}