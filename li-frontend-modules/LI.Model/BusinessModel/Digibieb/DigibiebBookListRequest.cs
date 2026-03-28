using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Digibieb booklist request class
    /// </summary>
    public class DigibiebBookListRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookListRequest"/> class.
        /// </summary>
        public DigibiebBookListRequest()
        {
            NavigationRequest = new List<DigibiebNavigationRequest>();
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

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
        public ICollection<DigibiebNavigationRequest> NavigationRequest { get; private set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string IsbnIssn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is li admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is li admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsLiAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is hide data.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is hide data; otherwise, <c>false</c>.
        /// </value>
        public bool IsHideData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is search triggered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is search triggered; otherwise, <c>false</c>.
        /// </value>
        public bool IsSearchTriggered { get; set; }
    }

}