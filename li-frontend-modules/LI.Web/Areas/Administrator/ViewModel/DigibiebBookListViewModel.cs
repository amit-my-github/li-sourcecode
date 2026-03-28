using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Digibieb booklist view model class
    /// </summary>
    public class DigibiebBooklistViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBooklistViewModel"/> class.
        /// </summary>
        public DigibiebBooklistViewModel()
        {
            Publishers = new  List<DigibiebBookPublisher>( );
            NavigationGroup = new List<DigibiebNavigationGroup>();
            Books = new List<DigibiebBook>();
        }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public ICollection<DigibiebBook> Books { get; private set; }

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
        /// Gets or sets the is book shop admin.
        /// </summary>
        /// <value>
        /// The is book shop admin.
        /// </value>
        public bool IsBookshopAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is li admin.
        /// </summary>
        /// <value>
        ///   true indicate li admin otherwise false.
        /// </value>
        public bool IsLiAdmin { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher admin.
        /// </summary>
        /// <value>
        /// true indicate publisher admin otherwise false.
        /// </value>
        public bool IsPublisherAdmin { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<DigibiebBookPublisher> Publishers { get; private set; }

        /// <summary>
        /// Gets or sets the total locked book.
        /// </summary>
        /// <value>
        /// The total locked book.
        /// </value>
        public int TotalLockedBook { get; set; }

        /// <summary>
        /// Gets or sets the total search count.
        /// </summary>
        /// <value>
        /// The total search count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the navigations group.
        /// </summary>
        /// <value>
        /// The navigations group.
        /// </value>
        public ICollection<DigibiebNavigationGroup> NavigationGroup { get; private set; }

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
        /// Gets or sets a value indicating whether this instance is hide data.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is hide data; otherwise, <c>false</c>.
        /// </value>
        public bool IsHideData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is direct search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is direct search; otherwise, <c>false</c>.
        /// </value>
        public bool IsSearchTriggered { get; set; }

        /// <summary>
        /// Gets or sets the total source count.
        /// </summary>
        /// <value>
        /// The total source count.
        /// </value>
        public int TotalSourceCount { get; set; }
    }
}

