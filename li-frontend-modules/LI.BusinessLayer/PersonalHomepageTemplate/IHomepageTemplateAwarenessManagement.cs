using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template awareness management
    /// </summary>
    public interface IHomepageTemplateAwarenessManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for awareness.
        /// </summary>
        /// <param name="awarenessItem">The awareness item.</param>
        /// <param name="newlyAddedUserIdList">The newly added user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        void ApplyChangesForAwareness(HomepageTemplateAwarenessDTO awarenessItem, ICollection<int> newlyAddedUserIdList, int sharingType);

        #endregion
    }
}
