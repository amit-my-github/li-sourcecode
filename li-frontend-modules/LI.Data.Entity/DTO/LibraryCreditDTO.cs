using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Library credit dto class
    /// </summary>
    /// <seealso cref="LibraryCredit" />
    [Serializable]
    public class LibraryCreditDTO : LibraryCredit
    {
        /// <summary>
        /// Gets or sets the balance amount.
        /// </summary>
        /// <value>
        /// The balance amount.
        /// </value>
        public decimal BalanceAmount { get; set; }

        /// <summary>
        /// Gets or sets the total balance.
        /// </summary>
        /// <value>
        /// The total balance.
        /// </value>
        public decimal TotalBalance { get; set; }

    }
}
