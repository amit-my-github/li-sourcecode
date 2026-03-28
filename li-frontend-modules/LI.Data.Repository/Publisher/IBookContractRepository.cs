using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the book contract repository.
    /// </summary>
    public interface IBookContractRepository
    {
        #region Methods

        /// <summary>
        /// Gets all book contracts.
        /// </summary>
        /// <returns>
        /// Returns all book contracts.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.BookContract> GetAll();

        /// <summary>
        /// Gets the book contracts by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of book contract.
        /// </returns>
        ICollection<Entity.BookContract> GetByCompanyId(int companyId);

        /// <summary>
        /// Removes the book contracts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void Remove(int companyId);

        /// <summary>
        /// Adds the book contracts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookContracts">The book contracts.</param>
        void Add(int companyId, ICollection<Entity.BookContract> bookContracts);

        /// <summary>
        /// Deletes the book contracts by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Determines whether the book contract is exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        ///   <c>true</c> if the book contract is exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsExist(int companyId, string publisher);

        /// <summary>
        /// Determines whether [is access to book contract] [the specified access code ids].
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns i list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<int?> AccessToBookContract(ICollection<int> accessCodeIds, int companyId);

        #endregion
    }
}
