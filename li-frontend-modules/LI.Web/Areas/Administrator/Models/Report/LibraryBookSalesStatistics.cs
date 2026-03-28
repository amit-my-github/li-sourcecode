namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Library book sales statistics class
    /// </summary>
    public class LibraryBookSalesStatistics
    {
        #region Properties

        /// <summary>
        /// Gets or sets the total library converter books.
        /// </summary>
        /// <value>
        /// The total library converter books.
        /// </value>
        public int TotalLibraryConverterBooks { get; set; }

        /// <summary>
        /// Gets or sets the total books purchased from shop.
        /// </summary>
        /// <value>
        /// The total books purchased from shop.
        /// </value>
        public int TotalBooksPurchasedFromShop { get; set; }

        /// <summary>
        /// Gets or sets the total annual package books.
        /// </summary>
        /// <value>
        /// The total annual package books.
        /// </value>
        public int TotalAnnualPackageBooks { get; set; }

        /// <summary>
        /// Gets or sets the total all in books.
        /// </summary>
        /// <value>
        /// The total all in books.
        /// </value>
        public int TotalAllInBooks { get; set; }

        /// <summary>
        /// Gets or sets the total collection access books.
        /// </summary>
        /// <value>
        /// The total collection access books.
        /// </value>
        public int TotalCollectionAccessBooks { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        #endregion
    }
}