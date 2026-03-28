using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Library catalog information dto class
    /// </summary>
    /// <seealso cref="LibraryCatalogInformation" />
    [Serializable]
    public class LibraryCatalogInformationDTO : LibraryCatalogInformation
    {
        /// <summary>
        /// Gets or sets the name of the library system.
        /// </summary>
        /// <value>
        /// The name of the library system.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

    }
}
