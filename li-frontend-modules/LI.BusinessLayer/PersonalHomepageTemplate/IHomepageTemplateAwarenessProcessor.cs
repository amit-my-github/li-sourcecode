using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template awareness processor
    /// </summary>
    public interface IHomepageTemplateAwarenessProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for awareness.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        void ApplyChangesForAwareness(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId);

        #endregion
    }
}
