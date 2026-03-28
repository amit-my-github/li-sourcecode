using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the book purchase credit transaction mapping repository.
    /// </summary>
    public interface IBookPurchaseCreditTransactionMappingRepository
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
        /// Adds the specified book purchase credit transaction mapping.
        /// </summary>
        /// <param name="bookPurchaseCreditTransactionMapping">The book purchase credit transaction mapping.</param>
        void Add(Entity.BookPurchaseCreditTransactionMapping bookPurchaseCreditTransactionMapping);

        /// <summary>
        /// Deletes the book purchase credit transaction mapping by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        #endregion
    }
}
