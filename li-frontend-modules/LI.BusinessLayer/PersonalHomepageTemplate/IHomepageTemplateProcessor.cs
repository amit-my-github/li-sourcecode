using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template processor.
    /// </summary>
    public interface IHomepageTemplateProcessor : IBusinessBase
    {
        /// <summary>
        /// Applies the homepage template changes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="newlyCreateUserIdList">The newly create user identifier list.</param>
        /// <param name="applyHomepageTemplateScope">The apply homepage template scope.</param>
        bool ApplyHomepageTemplateChanges(int companyId, ICollection<int> newlyCreateUserIdList, int applyHomepageTemplateScope);

        /// <summary>
        /// Applies the homepage template layout.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The template identifier.</param>
        /// <param name="applyHomepageTemplateScope">The apply homepage template scope.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool AdminApplyHomepageTemplateChanges(int companyId, int homepageTemplateId, int applyHomepageTemplateScope);
    }
}
