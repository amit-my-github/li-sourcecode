using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template awareness widget processor
    /// </summary>
    public interface IHomepageTemplateAwarenessWidgetProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the changes for awareness widget.
        /// </summary>
        /// <param name="awarenessItems">The awareness items.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        void ApplyChangesForAwarenessWidget(ICollection<HomepageTemplateAwarenessDTO> awarenessItems, ICollection<int> userIdList, int sharingType);

        #endregion
    }
}
