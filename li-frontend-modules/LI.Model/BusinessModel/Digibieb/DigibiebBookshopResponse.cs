using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;


namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Digibieb bookshop response class
    /// </summary>
    public class DigibiebBookshopResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBooklistResponse"/> class.
        /// </summary>
        public DigibiebBookshopResponse()
        {
            Books = new List<DigibiebBook>();
            NavigationGroup = new List<DigibiebNavigationGroup>();
            SubSites = new List<int>();
            LibraryCredits = new List<LibraryCredit>();
        }

        #endregion

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <value>
        /// The books.
        /// </value>
        public ICollection<DigibiebBook> Books { get; private set; }

        /// <summary>
        /// Gets or sets the total search count.
        /// </summary>
        /// <value>
        /// The total search count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets the navigations group.
        /// </summary>
        /// <value>
        /// The navigations group.
        /// </value>
        public ICollection<DigibiebNavigationGroup> NavigationGroup { get; private set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<int> SubSites { get; private set; }

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <value>
        /// The library credits.
        /// </value>
        public ICollection<LibraryCredit> LibraryCredits { get; private set; }

    }
}

