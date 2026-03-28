using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the access rights detail repository.
    /// </summary>
    public interface IAccessRightsDetailRepository
    {
        #region Methods

        /// <summary>
        /// Gets the invoice report data as per page size.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns invoices as per given page size.
        /// </returns>
        ICollection<AccessRightDetailDTO> GetInvoiceReportData(int? startOffset, int? pageSize);

        /// <summary>
        /// Gets the invoice report count.
        /// </summary>
        /// <returns>
        /// Returns total number of invoice report item.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetInvoiceReportCount();

        /// <summary>
        /// Gets the invoice by publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publisher invoice deatils
        /// </returns>
        ICollection<AccessRightDetailDTO> GetPublishersInvoiceByCompany(int companyId, ICollection<int> publishers);

        /// <summary>
        /// Gets the publishers invoice by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publisher invoice deatils
        /// </returns>
        ICollection<AccessRightDetailDTO> GetPublishersInvoiceByUser(int id, int companyId, ICollection<int> publishers);

        /// <summary>
        /// Removes the invoice.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="selectedPublisherIds">The selected publisher ids.</param>
        void RemoveInvoice(int? userId, int companyId, ICollection<int> publisherIds, ICollection<int> selectedPublisherIds);

        /// <summary>
        /// Adds the specified access right detail.
        /// </summary>
        /// <param name="accessRightDetail">The access right detail.</param>
        void Add(AccessRightsDetail accessRightDetail);

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="publisherInvoice">The publisher invoice.</param>
        void UpdateInvoice(int? userId, int companyId, int publisherId, AccessRightsDetail publisherInvoice);

        /// <summary>
        /// Checks the access rights details by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns row count
        /// </returns>
        int CheckAccessRightsDetailsByUser(int id, int publisherId, int companyId);

        /// <summary>
        /// Checks the access rights details by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns row count
        /// </returns>
        int CheckAccessRightsDetailsByCompany(int id, int publisherId);

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        string GetContactEmailAddress(int companyId);

        #endregion
    }
}
