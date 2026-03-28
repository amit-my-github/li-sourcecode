using LI.Data.Entity;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the knowhow registration code management.
    /// </summary>
    public interface IKnowhowRegistrationCodeManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the available registration codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of registration details
        /// </returns>
        ICollection<SyncProgramRegistrationData> GetAvailableRegistrationCodes(int companyId);

        /// <summary>
        /// Assigns the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="syncRegistrationCodeId">The synchronize registration code identifier.</param>
        void AssignRegistrationCode(int companyId, int syncRegistrationCodeId);

        /// <summary>
        /// Deallocates the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeallocateRegistrationCode(int companyId);

        /// <summary>
        /// Gets the available registration code count.
        /// </summary>
        /// <returns>
        /// Returns number of available registration code
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is a method")]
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