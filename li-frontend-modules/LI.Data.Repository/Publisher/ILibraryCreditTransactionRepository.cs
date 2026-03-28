using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the library credit transaction repository.
    /// </summary>
    public interface ILibraryCreditTransactionRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified library credit transaction.
        /// </summary>
        /// <param name="libraryCreditTransaction">The library credit transaction.</param>
        /// <returns>
        /// Returns library credit transaction id.
        /// </returns>
        long Add(Entity.LibraryCreditTransaction libraryCreditTransaction);

        /// <summary>
        /// Gets the transaction amounts.
        /// </summary>
        /// <param name="libraryCreditId">The library credit identifier.</param>
        /// <returns>
        /// Returns the transaction amounts.
        /// </returns>
        ICollection<decimal> GetTransactionAmounts(long libraryCreditId);

        /// <summary>
        /// Deletes the library credit transaction by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        #endregion
    }
}
