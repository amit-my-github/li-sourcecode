using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template user processor
    /// </summary>
    public interface IHomepageTemplateUserProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user identifier list.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        ICollection<int> GetUserIdList(int priority, int homepageTemplateId, int companyId);

        #endregion
    }
}
