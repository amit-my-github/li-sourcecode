using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source processor class
    /// </summary>
    public class HomepageTemplateSourceProcessor : BusinessBase, IHomepageTemplateSourceProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template source repository
        /// </summary>
        private readonly IHomepageTemplateSourceRepository _homepageTemplateSourceRepository;

        /// <summary>
        /// Source widget repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateSourceProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateSourceRepository">The homepage template source repository.</param>
        /// <param name="homepageBronnenRepository">The source widget repository.</param>
        public HomepageTemplateSourceProcessor(string subSiteCode, IHomepageTemplateSourceRepository homepageTemplateSourceRepository, IHomepageBronnenRepository homepageBronnenRepository)
        {
            _homepageTemplateSourceRepository = homepageTemplateSourceRepository;
            _homepageBronnenRepository = homepageBronnenRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Apply the changes for source.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        public void ApplyChangesForSource(List<int> userIdList, int homepageTemplateId)
        {
            var sourceItems = _homepageTemplateSourceRepository.GetHomepageTemplateSourceListByTemplateId(homepageTemplateId);
            if (sourceItems.HasItem())
            {
                foreach (var sourceItem in sourceItems)
                {
                    _homepageBronnenRepository.AddSourceOnHomepageFromTemplate(userIdList, sourceItem.TitleId, sourceItem.SiteId, ConfigurationParameter.MaxPinnedSourcesOnHomepage);
                }
            }
        }

        #endregion
    }
}