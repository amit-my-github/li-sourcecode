namespace LI.Web.Areas.Administrator.Models
{
    /// <summary>
    /// Library book edit price request class
    /// </summary>
    public class LibraryBookEditPriceRequest
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }
    }
}