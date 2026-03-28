using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search;
using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{

    /// <summary>
    /// Digibieb bookshop view model
    /// </summary>
    public class DigibiebBookshopViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBooklistResponse"/> class.
        /// </summary>
        public DigibiebBookshopViewModel()
        {
            Books = new List<DigibiebBook>();
            SubSites = new List<int>();
            NavigationGroup = new List<DigibiebNavigationGroup>();
            NavigationFilter = new List<string>();
            LibraryCredits = new List<Digibieb.LibraryCreditViewModel>();
            SortOptions = new Dictionary<string, string>();
        }

        #endregion

        #region Properties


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
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; } 

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the navigation filter.
        /// </summary>
        /// <value>
        /// The navigation filter.
        /// </value>
        public ICollection<string> NavigationFilter { get; private set; } 

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; } = string.Empty;

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<int> SubSites { get; private set; }


        /// <summary>
        /// Gets the navigations group.
        /// </summary>
        /// <value>
        /// The navigations group.
        /// </value>
        public ICollection<DigibiebNavigationGroup> NavigationGroup { get; private set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        public string IsbnIssn { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; } = new AlertDetail();

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <value>
        /// The library credits.
        /// </value>
        public ICollection<Digibieb.LibraryCreditViewModel> LibraryCredits { get; private set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string ExecutionMode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the sort options.
        /// </summary>
        /// <value>
        /// The sort options.
        /// </value>
        public Dictionary<string, string> SortOptions { get; private set; }

        #endregion

    }
}

