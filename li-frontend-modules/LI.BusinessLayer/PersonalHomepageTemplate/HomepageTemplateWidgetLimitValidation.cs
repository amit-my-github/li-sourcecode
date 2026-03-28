using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template widget manager class.
    /// </summary>
    public class HomepageTemplateWidgetLimitValidation : BusinessBase, IHomepageTemplateWidgetLimitValidation
    {
        #region Member variables

        /// <summary>
        /// Homepage template awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// The dossier home page repository
        /// </summary>
        private readonly IHomepageDossierRepository _homepageDossierRepository;

        /// <summary>
        /// The homepage bronnen repository
        /// </summary>
        private readonly IHomepageBronnenRepository _homepageBronnenRepository;

        /// <summary>
        /// Homepage template source repository
        /// </summary>
        private readonly IHomepageTemplateSourceRepository _homepageTemplateSourceRepository;

        /// <summary>
        /// The homepage template source repository
        /// </summary>
        private readonly IHomepageCustomLinkRepository _customLinkRepository;

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        /// <summary>
        /// The homepage library catalog repository
        /// </summary>
        private readonly IHomepageLibraryCatalogRepository _homepageLibraryCatalogRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateWidgetLimitValidation" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageDossierRepository">The dossier home page repository.</param>
        /// <param name="homepageTemplateSourceRepository">The homepage template source repository.</param>
        /// <param name="customLinkRepository">The custom link repository.</param>
        /// <param name="homepageBronnenRepository">The homepage bronnen repository.</param>
        /// <param name="homepageRssFeedRepository">The homepage RSS feed repository.</param>
        /// <param name="homepageLibraryCatalogRepository">The homepage library catalog repository.</param>
        public HomepageTemplateWidgetLimitValidation(string subSiteCode, IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageDossierRepository homepageDossierRepository, IHomepageTemplateSourceRepository homepageTemplateSourceRepository, IHomepageCustomLinkRepository customLinkRepository, IHomepageBronnenRepository homepageBronnenRepository, IHomepageRssFeedRepository homepageRssFeedRepository, IHomepageLibraryCatalogRepository homepageLibraryCatalogRepository)
        {
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageDossierRepository = homepageDossierRepository;
            _homepageTemplateSourceRepository = homepageTemplateSourceRepository;
            _homepageBronnenRepository = homepageBronnenRepository;
            _customLinkRepository = customLinkRepository;
            _homepageRssFeedRepository = homepageRssFeedRepository;
            _homepageLibraryCatalogRepository = homepageLibraryCatalogRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether [is maximum limit reached] [the specified user identifier list].
        /// </summary>
        /// <param name="users">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///    Anyone reached maximum limit then its true return otherwise false return.
        /// </returns>
        public bool IsMaximumLimitReached(ICollection<int> users, int homepageTemplateId, int sharingType, int companyId)
        {
            if (users != null)
            {
                foreach (var userId in users)
                {
                    var alreadyAddedAwarenessCount = _homepageAwarenessRepository.GetHomepageAwarenessCount(userId);
                    if (alreadyAddedAwarenessCount >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                    {
                        return true;
                    }
                    var alreadyAddedCustomFilterCount = _homepageAwarenessRepository.GetCustomFiltersCountForUser(userId);
                    if (alreadyAddedCustomFilterCount >= ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage)
                    {
                        return true;
                    }
                    var alreadyAddedDossierCount = _homepageDossierRepository.GetDossierOnHomepageCount(userId);
                    if (alreadyAddedDossierCount >= ConfigurationParameter.MaxPinnedDossiersOnHomepage)
                    {
                        return true;
                    }
                    var sourceItems = _homepageTemplateSourceRepository.GetHomepageTemplateSourceListByTemplateId(homepageTemplateId);
                    if (sourceItems.HasItem())
                    {
                        foreach (var sourceItem in sourceItems)
                        {
                            var alreadyAddedSourceCount = _homepageBronnenRepository.GetAddedSourceOnHomepageCount(userId, sourceItem.SiteId);
                            if (alreadyAddedSourceCount >= ConfigurationParameter.MaxPinnedSourcesOnHomepage)
                            {
                                return true;
                            }
                        }
                    }
                    var alreadyAddedCustomLinkCount = _customLinkRepository.GetCountByUserId(userId);
                    if (alreadyAddedCustomLinkCount >= ConfigurationParameter.MaximumCustomLinksOnHomepage)
                    {
                        return true;
                    }
                    var alreadyAddedRssCount = _homepageRssFeedRepository.GetRssFeedsCount(userId);
                    if (alreadyAddedRssCount >= ConfigurationParameter.MaxRssFeedOnHomepage)
                    {
                        return true;
                    }
                    var alreadyAddedCatalogCount = _homepageLibraryCatalogRepository.GetAddedCatalogOnHomepageCount(userId);
                    {
                        if (alreadyAddedCatalogCount >= ConfigurationParameter.MaxPinnedSourcesOnHomepage)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        #endregion
    }
}
