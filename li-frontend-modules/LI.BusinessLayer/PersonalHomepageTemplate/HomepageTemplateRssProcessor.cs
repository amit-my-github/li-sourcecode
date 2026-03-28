using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template rss processor class
    /// </summary>
    public class HomepageTemplateRssProcessor : BusinessBase, IHomepageTemplateRssProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template source repository
        /// </summary>
        private readonly IHomepageTemplateRssRepository _homepageTemplateRssRepository;

        /// <summary>
        /// Source widget repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateRssProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateRssRepository">The homepage template source repository.</param>
        /// <param name="homepageRssFeedRepository">The source widget repository.</param>
        public HomepageTemplateRssProcessor(string subSiteCode, IHomepageTemplateRssRepository homepageTemplateRssRepository, IHomepageRssFeedRepository homepageRssFeedRepository)
        {
            _homepageTemplateRssRepository = homepageTemplateRssRepository;
            _homepageRssFeedRepository = homepageRssFeedRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Apply the changes for source.
        /// </summary>
        /// <param name="userIds">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void ApplyChangesForRss(ICollection<int> userIds, int homepageTemplateId)
        {
            var rssItems = _homepageTemplateRssRepository.GetRssFeedsByTemplateId(homepageTemplateId);
            if (rssItems.HasItem())
            {
                foreach (var rssItem in rssItems)
                {
                    _homepageRssFeedRepository.AddRssLinkOnHomepageFromTemplate(userIds, rssItem.FeedUrl, rssItem.MaxFeed,rssItem.Name,ConfigurationParameter.MaxRssFeedOnHomepage);
                }
            }
        }

        #endregion
    }
}
