using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template widget limit validation
    /// </summary>
    public interface IHomepageTemplateWidgetLimitValidation : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether [is maximum limit reached] [the specified user identifier list].
        /// </summary>
        /// <param name="users">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is maximum limit reached] [the specified user identifier list]; otherwise, <c>false</c>.
        /// </returns>
        bool IsMaximumLimitReached(ICollection<int> users, int homepageTemplateId, int sharingType, int companyId);

        #endregion
    }
}
