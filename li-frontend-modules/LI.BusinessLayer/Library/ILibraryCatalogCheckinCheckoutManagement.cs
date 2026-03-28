using LI.Model.BusinessModel.Library;
using System.Collections.Generic;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Interface for the Library catalog checking checkout Management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ILibraryCatalogCheckInCheckoutManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the and updated borrow status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of check in and check out of update status</returns>
        LibraryCatalogBorrowResponse UpdateBorrowStatus(LibraryCatalogBorrowRequest request);

        /// <summary>
        /// Updates the borrow status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void UpdateBorrowStatus(long id, int userId);

        /// <summary>
        /// Gets the check in document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkin document ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetCheckInDocumentIds(int companyId, bool excludeDepotCatalogMaterial);

        /// <summary>
        /// Gets the checkout document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludeDepotCatalogMaterial">if set to True when exclude depot catalog material.</param>
        /// <returns>
        /// Return the checkout document ids
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetCheckoutDocumentIds(int companyId, bool excludeDepotCatalogMaterial);

        /// <summary>
        /// Checks the in checkout.
        /// </summary>
        /// <param name="request">The request.</param>
        void CheckInCheckout(LibraryCatalogCheckInCheckoutRequest request);

        /// <summary>
        /// Determines whether the specified identifier is checkout.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   Get checkout id.
        /// </returns>
        int GetCheckoutId(long id);

        #endregion
    }
}