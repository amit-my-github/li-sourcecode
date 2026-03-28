using LI.BusinessLayer.AccessCode.Data;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the access code provider.
    /// </summary>
    public interface IAccessCodeProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        AccessCodeDetail GetAccessCodesByUser(int userId, int companyId);

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        AccessCodeDetail GetAccessCodesByCompany(int companyId);

        /// <summary>
        /// Gets all sub site access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        AccessCodeDetail GetAllSubSiteAccessCodesByUser(int userId, int companyId);

        /// <summary>
        /// Gets all sub site access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        AccessCodeDetail GetAllSubSiteAccessCodesByCompany(int companyId);

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        ICollection<string> GetFreeAccessCodes(int companyId);

        /// <summary>
        /// Gets all sub site free access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        ICollection<string> GetAllSubSiteFreeAccessCodes(int companyId);

        /// <summary>
        /// Gets the excluded access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        ICollection<string> GetExcludedAccessCodesByCompany(int companyId);

        /// <summary>
        /// Gets all sub site excluded access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        ICollection<string> GetAllSubSiteExcludedAccessCodesByCompany(int companyId);

        /// <summary>
        /// Gets the excluded sources identifier.
        /// </summary>
        /// <returns>
        /// Returns excluded sources id.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<int> GetExcludedSourcesId();

        /// <summary>
        /// Gets the dossier note public access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns dossier note public access code</returns>
        string GetDossierNotePublicAccessCode(long dossierId);

        /// <summary>
        /// Gets the dossier note private access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier note private access code</returns>
        string GetDossierNotePrivateAccessCode(long dossierId, int userId);

        /// <summary>
        /// Gets the dossier note access codes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns dossier note access codes</returns>
        ICollection<string> GetDossierNoteAccessCodes(long dossierId, int userId);

        /// <summary>
        /// Gets the user deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="enableEnhancedInternalKnowhowAccess">The enable enhanced internal knowhow access.</param>
        /// <returns>
        /// Returns Deviation cache
        /// </returns>
        DeviationCache GetUserDeviation(int userId, int companyId, bool? enableEnhancedInternalKnowhowAccess);

        #endregion
    }
}
