namespace LI.Web.Areas.Administrator.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Open access book view model class
    /// </summary>
    public class OpenAccessBookViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }

        /// <summary>
        /// Gets or sets the access type text.
        /// </summary>
        /// <value>
        /// The access type text.
        /// </value>
        public string AccessTypeText { get; set; }
    }
}