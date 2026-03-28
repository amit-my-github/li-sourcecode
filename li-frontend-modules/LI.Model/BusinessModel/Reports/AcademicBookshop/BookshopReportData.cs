using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AcademicBookshop
{
    /// <summary>
    /// Bookshop report data class.
    /// </summary>
    public class BookshopReportData
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportData"/> class.
        /// </summary>
        public BookshopReportData()
        {
            Publishers = new List<string>();
            Companies = new List<CompanyData>();
            BookshopTransactionDetails = new List<BookshopTransactionDetails>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the shop transaction details.
        /// </summary>
        /// <value>
        /// The shop transaction details.
        /// </value>
        public ICollection<BookshopTransactionDetails> BookshopTransactionDetails { get; private set; }
        
        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }
        
        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<CompanyData> Companies { get; private set; }
        
        #endregion

    }
}