using LI.BusinessLayer.Configuration;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness widget processor class
    /// </summary>
    public class HomepageTemplateAwarenessWidgetProcessor : BusinessBase, IHomepageTemplateAwarenessWidgetProcessor
    {
        #region Member variables

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        /// <summary>
        /// Homepage template awareness management
        /// </summary>
        private readonly IHomepageTemplateAwarenessManagement _homepageTemplateAwarenessManagement;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateAwarenessWidgetProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        /// <param name="homepageTemplateAwarenessManagement">The homepage template awareness management.</param>
        public HomepageTemplateAwarenessWidgetProcessor(string subSiteCode, IHomepageAwarenessRepository homepageAwarenessRepository, IHomepageTemplateAwarenessManagement homepageTemplateAwarenessManagement)
        {
            _homepageAwarenessRepository = homepageAwarenessRepository;
            _homepageTemplateAwarenessManagement = homepageTemplateAwarenessManagement;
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
            _homepageTemplateAwarenessManagement.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _homepageTemplateAwarenessManagement.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Apply the changes for awareness widget.
        /// </summary>
        /// <param name="awarenessItems">The awareness items.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        public void ApplyChangesForAwarenessWidget(ICollection<HomepageTemplateAwarenessDTO> awarenessItems, ICollection<int> userIdList, int sharingType)
        {
            if (awarenessItems != null)
            {
                foreach (var awarenessItem in awarenessItems)
                {
                    var newlyAddedUserIds = _homepageAwarenessRepository.AddAwarenessOnHomepageFromTemplate(userIdList, awarenessItem.AwarenessId, awarenessItem.AwarenessType, ConfigurationParameter.MaxPinnedAwarenessOnHomepage);
                    _homepageTemplateAwarenessManagement.ApplyChangesForAwareness(awarenessItem, newlyAddedUserIds, sharingType);
                }
            }
        }

        #endregion
    }
}