using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Library
{
    /// <summary>
    /// library book list request class
    /// </summary>
    public class LibraryBooklistRequest
    {
        /// <summary>
        /// Library book list request 
        /// </summary>
        public LibraryBooklistRequest()
        {
            NavigationRequest = new List<LibraryNavigationRequest>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the admin user identifier.
        /// </summary>
        /// <value>
        /// The admin user identifier.
        /// </value>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the is export.
        /// </summary>
        /// <value>
        /// The is export.
        /// </value>
        public bool IsExport { get; set; }

        /// <summary>
        /// Gets or sets the navigation request.
        /// </summary>
        /// <value>
        /// The navigation request.
        /// </value>
        public ICollection<LibraryNavigationRequest> NavigationRequest { get; private set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string IsbnIssn { get; set; }
    }
}