using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the book credit repository.
    /// </summary>
    public interface ILibraryCreditRepository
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
        /// Adds the specified library credit.
        /// </summary>
        /// <param name="libraryCredit">The library credit.</param>
        void Add(Entity.LibraryCredit libraryCredit);

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isEnabled">if set to <c>true</c> is enabled.</param>
        /// <param name="companyId">The company identifier.</param>
        void ChangeStatus(long id, bool isEnabled, int companyId);

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the library credits.
        /// </returns>
        ICollection<Entity.LibraryCredit> GetLibraryCredits(int companyId, string publisher);

        /// <summary>
        /// Gets the on hand library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns the on hand library credits.
        /// </returns>
        ICollection<Entity.LibraryCredit> GetOnHandLibraryCredits(int companyId, string publisher);

        /// <summary>
        /// Updates the is-used field value.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Update(long id);

        /// <summary>
        /// Determines whether the exist credit on order.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        ///   <c>true</c> if the exist credit on order; otherwise, <c>false</c>.
        /// </returns>
        bool IsExistCreditOnOrder(int companyId, string publisher);

        /// <summary>
        /// Gets the remaining credit amount.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the remaining credit amount data.
        /// </returns>
        DataSet GetRemainingCreditAmount(int companyId);

        /// <summary>
        /// Deletes the library credit by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Gets the used library credits.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetUsedLibraryCredits(int companyId, string publisher);
        
        #endregion
    }
}
