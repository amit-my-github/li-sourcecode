using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter authorization interface.
    /// </summary>
    public interface ICustomFilterAuthorization : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authorizes the custom filter access.
        /// </summary>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="alertAuthorizationMode">The alert authorization mode.</param>
        /// <returns>
        /// Returns authorization status
        /// </returns>
        bool AuthorizeCustomFilter(PreSelectionProfileDTO preSelectionProfileData, CustomFilterAuthorizationMode alertAuthorizationMode);

        /// <summary>
        /// Authorizes the multiple custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns true if when all given custom filters are accessible otherwise false
        /// </returns>
        bool AuthorizeMultipleCustomFilters(int userId, int companyId, ICollection<int> customFilterIds);

        /// <summary>
        /// Authenticate custom filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The custom filter profileId.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterAuthorizationMode">The customFilterAuthorizationMode identifier.</param>
        /// <returns>Return true if valid otherwise false</returns>
        bool Authenticate(int userId, int profileId, int companyId, CustomFilterAuthorizationMode customFilterAuthorizationMode);

        #endregion
    }
}
