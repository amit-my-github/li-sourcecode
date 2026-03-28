using System.Web.Mvc;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Document annotation view model class
    /// </summary>
    public class DocumentAnnotationViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationViewModel"/> class.
        /// </summary>
        public DocumentAnnotationViewModel() { }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the XFDF.
        /// </summary>
        /// <value>
        /// The XFDF.
        /// </value>
        [AllowHtml]
        public string Xfdf { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string Version { get; set; }

        #endregion
    }
}