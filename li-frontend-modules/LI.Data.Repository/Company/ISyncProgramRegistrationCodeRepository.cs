using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the synchronize program registration code repository.
    /// </summary>
    public interface ISyncProgramRegistrationCodeRepository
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
        /// Gets the registration codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of registration codes
        /// </returns>
        ICollection<SyncProgramRegistrationCodeDTO> GetRegistrationCodes(int companyId);

        /// <summary>
        /// Assigns the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="syncRegistrationCodeId">The synchronize registration code identifier.</param>
        void AssignRegistrationCode(int companyId, int syncRegistrationCodeId);

        /// <summary>
        /// Deallocates the registration code.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeallocateRegistrationCode(ICollection<int> companyIds);

        /// <summary>
        /// Gets the available registration code count.
        /// </summary>
        /// <returns>
        /// Returns get the available registration code count
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate",Justification = "This is a method")]
        int GetAvailableRegistrationCodeCount();

        /// <summary>
        /// Gets the synchronize program registration code by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns synchronize program registration code details
        /// </returns>
        SyncProgramRegistrationCode GetSyncProgramRegistrationCodeByCompanyId(int companyId);

        #endregion
    }
}