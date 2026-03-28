using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Library credit detail view model class
    /// </summary>
    public class LibraryCreditDetailViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCreditDetailViewModel"/> class.
        /// </summary>
        public LibraryCreditDetailViewModel()
        {
            IsEnabled = true;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets or sets the book amount.
        /// </summary>
        /// <value>
        /// The book amount.
        /// </value>
        public string BookAmount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the added by.
        /// </summary>
        /// <value>
        /// The added by.
        /// </value>
        public int AddedBy { get; set; }

        /// <summary>
        /// Gets or sets the credit start date.
        /// </summary>
        /// <value>
        /// The credit start date.
        /// </value>
        public string CreditStartDate { get; set; }

        /// <summary>
        /// Gets or sets the credit end date.
        /// </summary>
        /// <value>
        /// The credit end date.
        /// </value>
        public string CreditEndDate { get; set; }

        /// <summary>
        /// Gets or sets the boolean value for credit is used or not.
        /// </summary>
        /// <value>
        /// The boolean value for credit is used or not.
        /// </value>
        public bool? IsUsed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the credit is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the credit is active; otherwise, <c>false</c>.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the balance amount.
        /// </summary>
        /// <value>
        /// The balance amount.
        /// </value>
        public decimal BalanceAmount { get; set; }

        #endregion
    }
}