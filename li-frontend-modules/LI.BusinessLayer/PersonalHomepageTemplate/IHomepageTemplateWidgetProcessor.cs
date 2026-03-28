using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template widget processor
    /// </summary>
    public interface IHomepageTemplateWidgetProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Apply the homepage template widget changes.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        void ApplyHomepageTemplateWidgetChanges(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId);

        /// <summary>
        /// Applies the homepage template layout changes.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        void ApplyHomepageTemplateLayoutChanges(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId);

        #endregion
    }
}
