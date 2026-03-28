using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for Home page RSS feeds Processor.
    /// </summary>
    public interface IHomepageTemplateCustomLinkProcessor : IBusinessBase
    {
        /// <summary>
        /// Apply the changes for custom link.
        /// </summary>
        /// <param name="userIds">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void ApplyChangesForCustomLink(ICollection<int> userIds, int homepageTemplateId);
    }
}
