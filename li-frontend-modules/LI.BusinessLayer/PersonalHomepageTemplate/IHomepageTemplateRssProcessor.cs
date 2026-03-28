using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for Home page RSS feeds processor.
    /// </summary>
    public interface IHomepageTemplateRssProcessor : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Apply the changes for source.
        /// </summary>
        /// <param name="userIds">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void ApplyChangesForRss(ICollection<int> userIds, int homepageTemplateId);

        #endregion
    }
}
