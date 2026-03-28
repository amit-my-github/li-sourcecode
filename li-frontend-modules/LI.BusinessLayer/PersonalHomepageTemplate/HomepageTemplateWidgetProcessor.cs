using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template widget processor class
    /// </summary>
    public class HomepageTemplateWidgetProcessor : BusinessBase, IHomepageTemplateWidgetProcessor
    {
        #region Member variables

        /// <summary>
        /// Homepage template awareness processor
        /// </summary>
        private readonly IHomepageTemplateAwarenessProcessor _homepageTemplateAwarenessProcessor;

        /// <summary>
        /// Homepage template dossier processor
        /// </summary>
        private readonly IHomepageTemplateDossierProcessor _homepageTemplateDossierProcessor;

        /// <summary>
        /// Homepage template source processor
        /// </summary>
        private readonly IHomepageTemplateSourceProcessor _homepageTemplateSourceProcessor;

        /// <summary>
        /// Homepage template rss processor
        /// </summary>
        private readonly IHomepageTemplateRssProcessor _homepageTemplateRssProcessor;

        /// <summary>
        /// Homepage template custom link processor
        /// </summary>
        private readonly IHomepageTemplateCustomLinkProcessor _homepageTemplateCustomLinkProcessor;

        /// <summary>
        /// The homepage template layout processor
        /// </summary>
        private readonly IHomepageTemplateLayoutProcessor _homepageTemplateLayoutProcessor;


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateWidgetProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateAwarenessProcessor">The homepage template awareness processor.</param>
        /// <param name="homepageTemplateDossierProcessor">The homepage template dossier processor.</param>
        /// <param name="homepageTemplateSourceProcessor">The homepage template source processor.</param>
        /// <param name="homepageTemplateRssProcessor">The homepage template RSS processor.</param>
        /// <param name="homepageTemplateCustomLinkProcessor">The homepage template custom link processor.</param>
        /// <param name="homepageTemplateLayoutProcessor">The homepage template layout processor.</param>
        public HomepageTemplateWidgetProcessor(string subSiteCode, IHomepageTemplateAwarenessProcessor homepageTemplateAwarenessProcessor, IHomepageTemplateDossierProcessor homepageTemplateDossierProcessor, IHomepageTemplateSourceProcessor homepageTemplateSourceProcessor, IHomepageTemplateRssProcessor homepageTemplateRssProcessor, IHomepageTemplateCustomLinkProcessor homepageTemplateCustomLinkProcessor, IHomepageTemplateLayoutProcessor homepageTemplateLayoutProcessor)
        {
            _homepageTemplateAwarenessProcessor = homepageTemplateAwarenessProcessor;
            _homepageTemplateDossierProcessor = homepageTemplateDossierProcessor;
            _homepageTemplateSourceProcessor = homepageTemplateSourceProcessor;
            _homepageTemplateRssProcessor = homepageTemplateRssProcessor;
            _homepageTemplateCustomLinkProcessor = homepageTemplateCustomLinkProcessor;
            _homepageTemplateLayoutProcessor = homepageTemplateLayoutProcessor;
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
            _homepageTemplateAwarenessProcessor.SubSiteCode = subSiteCode;
            _homepageTemplateDossierProcessor.SubSiteCode = subSiteCode;
            _homepageTemplateSourceProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _homepageTemplateAwarenessProcessor.UiCultureCode = uiCultureCode;
            _homepageTemplateDossierProcessor.UiCultureCode = uiCultureCode;
            _homepageTemplateSourceProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Apply the homepage template widget changes.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        public void ApplyHomepageTemplateWidgetChanges(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId)
        {
            _homepageTemplateAwarenessProcessor.ApplyChangesForAwareness(userIdList, homepageTemplateId, sharingType, companyId);
            _homepageTemplateDossierProcessor.ApplyChangesForDossier(userIdList, homepageTemplateId, sharingType, companyId);
            _homepageTemplateSourceProcessor.ApplyChangesForSource(userIdList, homepageTemplateId);
            _homepageTemplateRssProcessor.ApplyChangesForRss(userIdList, homepageTemplateId);
            _homepageTemplateCustomLinkProcessor.ApplyChangesForCustomLink(userIdList, homepageTemplateId);
        }

        /// <summary>
        /// Applies the homepage template layout changes.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="companyId">The company identifier.</param>
        public void ApplyHomepageTemplateLayoutChanges(List<int> userIdList, int homepageTemplateId, int sharingType, int companyId)
        {
            _homepageTemplateLayoutProcessor.ApplyChangesForLayout(userIdList, homepageTemplateId, sharingType, companyId);
        }

        #endregion
        }
}
