using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the book license repository.
    /// </summary>
    public interface IBookLicenseRepository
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
        /// Gets the book license by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns a list of digibieb book license details 
        /// </returns>
        ICollection<BookLicenseDTO> GetBookLicenseByCompany(int id);

        /// <summary>
        /// Adds the book license.
        /// </summary>
        /// <param name="addedBy">The added by.</param>
        /// <param name="bookLicenses">The book licenses.</param>
        void AddBookLicense(int? addedBy, ICollection<BookLicenseDTO> bookLicenses);

        /// <summary>
        /// Updates the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="addedBy">The added by.</param>
        /// <param name="bookLicenses">The book licenses.</param>
        void UpdateBookLicense(int companyId, int addedBy, ICollection<BookLicenseDTO> bookLicenses);

        /// <summary>
        /// Remove the book license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="bookIds">The book ids.</param>
        void RemoveBookLicense(int companyId, ICollection<long> bookIds);

        /// <summary>
        /// Remove the license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceIds">The sources ids.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        void RemoveLicense(int companyId, ICollection<int?> sourceIds);
        
        /// <summary>
        /// Gets the book license by source.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns license value based on source
        /// </returns>
        int GetBookLicenseBySource(int? sourceId, int companyId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the book reading lock.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteBookReadingLockByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes user book reading lock.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteBookReadingLockByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the invalid book license.
        /// </summary>
        /// <returns>
        /// Return Invalid books license
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<BookLicenseDTO> GetInvalidBookLicense();
        
        /// <summary>
        /// Gets all book title by company clone.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns all book titles ids for specific company</returns>
        ICollection<int> GetBookLicensesSourceIds(int id);

        /// <summary>
        /// Gets the book title by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns purchased books titles
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<int?> GetPurchasedBookTitlesIds(int userId, DateTime? lastCheckDate);

        #endregion
    }
}
