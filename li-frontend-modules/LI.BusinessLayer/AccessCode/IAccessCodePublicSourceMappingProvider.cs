using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the access code public source mapping provider.
    /// </summary>
    public interface IAccessCodePublicSourceMappingProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns mapping
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        Dictionary<string, List<string>> GetAccessCodePublicSourceMapping(int companyId);

        /// <summary>
        /// Gets all sub site access code public source mapping.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns mapping
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        Dictionary<string, List<string>> GetAllSubSiteAccessCodePublicSourceMapping(int companyId);

        #endregion
    }
}
