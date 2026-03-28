using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Library credit view model class
    /// </summary>
    public class LibraryCreditViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageReportViewModel"/> class.
        /// </summary>
        public LibraryCreditViewModel()
        {
            LibraryCredits = new List<LibraryCreditDetailViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the library credits.
        /// </summary>
        /// <value>
        /// The library credits.
        /// </value>
        public ICollection<LibraryCreditDetailViewModel> LibraryCredits { get; private set; }

        /// <summary>
        /// Gets or sets the total balance.
        /// </summary>
        /// <value>
        /// The total balance.
        /// </value>
        public decimal TotalBalance { get; set; }

        #endregion
    }
}