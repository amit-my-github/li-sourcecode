using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageTemplate Layout Processor interface
    /// </summary>
    public interface IHomepageTemplateLayoutProcessor
    {
        /// <summary>
        /// Applies the changes for layout.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        void ApplyChangesForLayout(ICollection<int> userIdList, int homepageTemplateId, int sharingType, int companyId);
    }
}
