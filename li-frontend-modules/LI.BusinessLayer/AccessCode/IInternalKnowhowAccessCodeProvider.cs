using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the internal knowhow access code provider.
    /// </summary>
    public interface IInternalKnowhowAccessCodeProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        ICollection<string> GetAccessCodes(int companyId, int? userId, bool fetchAllSubSiteCode);

        /// <summary>
        /// Gets the access codes with sub site.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IDictionary<int, ICollection<string>> GetAccessCodesWithSubSite(int companyId, int? userId);

        #endregion
    }
}
