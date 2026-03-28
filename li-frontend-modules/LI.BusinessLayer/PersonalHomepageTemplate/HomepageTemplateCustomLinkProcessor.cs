using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template custom link processor class
    /// </summary>
    public class HomepageTemplateCustomLinkProcessor : BusinessBase, IHomepageTemplateCustomLinkProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template custom link repository
        /// </summary>
        private readonly IHomepageTemplateCustomLinkRepository _homepageTemplateCustomLinkRepository;

        /// <summary>
        /// Source widget repository
        /// </summary>
        private readonly IHomepageCustomLinkRepository _homepageCustomLinkRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateCustomLinkProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateCustomLinkRepository">The homepage template custom link repository.</param>
        /// <param name="homepageCustomLinkRepository">The custom link widget repository.</param>
        public HomepageTemplateCustomLinkProcessor(string subSiteCode, IHomepageTemplateCustomLinkRepository homepageTemplateCustomLinkRepository, IHomepageCustomLinkRepository homepageCustomLinkRepository)
        {
            _homepageTemplateCustomLinkRepository = homepageTemplateCustomLinkRepository;
            _homepageCustomLinkRepository = homepageCustomLinkRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Apply the changes for custom link.
        /// </summary>
        /// <param name="userIds">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void ApplyChangesForCustomLink(ICollection<int> userIds, int homepageTemplateId)
        {
            var rssItems = _homepageTemplateCustomLinkRepository.GetCustomLinks(homepageTemplateId);
            if (rssItems.HasItem())
            {
                foreach (var rssItem in rssItems)
                {
                    _homepageCustomLinkRepository.AddCustomLinkOnHomepageFromTemplate(userIds, rssItem.Url, rssItem.Name, ConfigurationParameter.MaximumCustomLinksOnHomepage);
                }
            }
        }

        #endregion
    }
}
