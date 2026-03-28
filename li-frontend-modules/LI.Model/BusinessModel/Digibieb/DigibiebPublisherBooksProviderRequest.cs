using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb
{

    /// <summary>
    /// Digibieb publisher books provider request class
    /// </summary>
    public class DigibiebPublisherBooksProviderRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebPublisherBooksProviderRequest"/> class.
        /// </summary>
        public DigibiebPublisherBooksProviderRequest()
        {
            NavigationFilters = new List<DigibiebNavigationRequest>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publisher company admin identifier.
        /// </summary>
        /// <value>
        /// The publisher company admin identifier.
        /// </value>
        public int CompanyAdminId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public ICollection<DigibiebNavigationRequest> NavigationFilters { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the is export.
        /// </summary>
        /// <value>
        /// The is export.
        /// </value>
        public bool IsExport { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company selected.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is company selected; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanySelected { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is search triggered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is search triggered; otherwise, <c>false</c>.
        /// </value>
        public bool IsSearchTriggered { get; set; }

        #endregion
    }
}
