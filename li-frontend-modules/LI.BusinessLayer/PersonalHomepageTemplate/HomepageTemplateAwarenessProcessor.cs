using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness processor class
    /// </summary>
    public class HomepageTemplateAwarenessProcessor : BusinessBase, IHomepageTemplateAwarenessProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateAwarenessRepository;

        /// <summary>
        /// Homepage template awareness widget processor
        /// </summary>
        private readonly IHomepageTemplateAwarenessWidgetProcessor _homepageTemplateAwarenessWidgetProcessor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateAwarenessProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateAwarenessRepository">The homepage template awareness repository.</param>
        /// <param name="homepageTemplateAwarenessWidgetProcessor">The homepage template awareness widget processor.</param>
        public HomepageTemplateAwarenessProcessor(string subSiteCode, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository, IHomepageTemplateAwarenessWidgetProcessor homepageTemplateAwarenessWidgetProcessor)
        {
            _homepageTemplateAwarenessRepository = homepageTemplateAwarenessRepository;
            _homepageTemplateAwarenessWidgetProcessor = homepageTemplateAwarenessWidgetProcessor;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _homepageTemplateAwarenessWidgetProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _homepageTemplateAwarenessWidgetProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Apply the changes for awareness.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        public void ApplyChangesForAwareness(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId)
        {
            var awarenessItems = _homepageTemplateAwarenessRepository.GetHomepageTemplateAwarenessList(homepageTemplateId, companyId);
            if (awarenessItems.HasItem())
            {
                _homepageTemplateAwarenessWidgetProcessor.ApplyChangesForAwarenessWidget(awarenessItems,userIdList,sharingType);
            }
        }

        #endregion
    }
}
