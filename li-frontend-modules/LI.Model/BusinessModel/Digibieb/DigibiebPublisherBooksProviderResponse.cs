using System.Collections.Generic;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;

namespace LI.Model.BusinessModel.Digibieb
{

    /// <summary>
    /// Digibieb publisher books provider response class
    /// </summary>
    public class DigibiebPublisherBooksProviderResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBooklistResponse"/> class.
        /// </summary>
        public DigibiebPublisherBooksProviderResponse()
        {
            Books = new List<DigibiebBook>();
            NavigationGroups = new List<DigibiebNavigationGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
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
        public ICollection<DigibiebNavigationGroup> NavigationGroups { get; private set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the total non buyable book.
        /// </summary>
        /// <value>
        /// The total non buyable book.
        /// </value>
        public int TotalNonBuyableBook { get; set; }

        /// <summary>
        /// Gets or sets the total buyable book.
        /// </summary>
        /// <value>
        /// The total buyable book.
        /// </value>
        public int TotalBuyableBook { get; set; }

        /// <summary>
        /// Gets or sets the total annual package book.
        /// </summary>
        /// <value>
        /// The total annual package book.
        /// </value>
        public int TotalAnnualPackageBook { get; set; }

        /// <summary>
        /// Gets or sets the total all in book.
        /// </summary>
        /// <value>
        /// The total all in book.
        /// </value>
        public int TotalAllInBook { get; set; }

        /// <summary>
        /// Gets or sets the total collection access book.
        /// </summary>
        /// <value>
        /// The total collection access book.
        /// </value>
        public int TotalCollectionAccessBook { get; set; }

        /// <summary>
        /// Gets or sets the total source count.
        /// </summary>
        /// <value>
        /// The total source count.
        /// </value>
        public int TotalSourceCount { get; set; }

        #endregion
    }
}
