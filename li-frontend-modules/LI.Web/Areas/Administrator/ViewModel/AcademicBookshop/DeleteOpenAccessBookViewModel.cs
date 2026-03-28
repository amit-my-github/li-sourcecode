using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Delete open access book view model class
    /// </summary>
    public class DeleteOpenAccessBookViewModel
    {
        /// <summary>
        /// Gets or sets the open access book identifier.
        /// </summary>
        /// <value>
        /// The open access book identifier.
        /// </value>
        public long OpenAccessBookId { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
    }
}