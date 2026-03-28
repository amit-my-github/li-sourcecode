using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template processor class
    /// </summary>
    public class HomepageTemplateProcessor : BusinessBase, IHomepageTemplateProcessor
    {
        #region Member variables

        /// <summary>
        /// Awareness widget repository
        /// </summary>
        private readonly IHomepageTemplateRepository _homepageTemplateRepository;

        /// <summary>
        /// Homepage template widget processor class
        /// </summary>
        private readonly IHomepageTemplateWidgetProcessor _homepageTemplateWidgetProcessor;

        /// <summary>
        /// Homepage template user processor class
        /// </summary>
        private readonly IHomepageTemplateUserProcessor _homepageTemplateUserProcessor;

        /// <summary>
        /// Homepage template rss processor class
        /// </summary>
        private readonly IHomepageTemplateRssProcessor _homepageTemplateRssProcessor;

        /// <summary>
        /// Homepage template custom link processor class
        /// </summary>
        private readonly IHomepageTemplateCustomLinkProcessor _homepageTemplateCustomLinkProcessor;

        /// <summary>
        /// The homepage template widget limit validation
        /// </summary>
        private readonly IHomepageTemplateWidgetLimitValidation _homepageTemplateWidgetLimitValidation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateRepository">The homepage template repository.</param>
        /// <param name="homepageTemplateWidgetProcessor">The homepage template widget processor.</param>
        /// <param name="homepageTemplateUserProcessor">The homepage template user processor.</param>
        /// <param name="homepageTemplateRssProcessor">The homepage template RSS processor.</param>
        /// <param name="homepageTemplateCustomLinkProcessor">The homepage template custom link processor.</param>
        /// <param name="homepageTemplateWidgetLimitValidation">The homepage template widget limit validation.</param>
        public HomepageTemplateProcessor(string subSiteCode, IHomepageTemplateRepository homepageTemplateRepository, IHomepageTemplateWidgetProcessor homepageTemplateWidgetProcessor, IHomepageTemplateUserProcessor homepageTemplateUserProcessor, IHomepageTemplateRssProcessor homepageTemplateRssProcessor, IHomepageTemplateCustomLinkProcessor homepageTemplateCustomLinkProcessor, IHomepageTemplateWidgetLimitValidation homepageTemplateWidgetLimitValidation)
        {
            _homepageTemplateRepository = homepageTemplateRepository;
            _homepageTemplateWidgetProcessor = homepageTemplateWidgetProcessor;
            _homepageTemplateUserProcessor = homepageTemplateUserProcessor;
            _homepageTemplateRssProcessor = homepageTemplateRssProcessor;
            _homepageTemplateCustomLinkProcessor = homepageTemplateCustomLinkProcessor;
            _homepageTemplateWidgetLimitValidation = homepageTemplateWidgetLimitValidation;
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
            _homepageTemplateWidgetProcessor.SubSiteCode = subSiteCode;
            _homepageTemplateUserProcessor.SubSiteCode = subSiteCode;
            _homepageTemplateRssProcessor.SubSiteCode = subSiteCode;
            _homepageTemplateCustomLinkProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _homepageTemplateWidgetProcessor.UiCultureCode = uiCultureCode;
            _homepageTemplateUserProcessor.UiCultureCode = uiCultureCode;
            _homepageTemplateRssProcessor.UiCultureCode = uiCultureCode;
            _homepageTemplateCustomLinkProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Applies the homepage template changes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="newlyCreateUserIdList">The newly create user identifier list.</param>
        /// <param name="applyHomepageTemplateScope">The apply scope template.</param>
        public bool ApplyHomepageTemplateChanges(int companyId, ICollection<int> newlyCreateUserIdList, int applyHomepageTemplateScope)
        {
            _homepageTemplateRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsHomepageTemplate = _homepageTemplateRepository.GetHomepageTemplateDataByCompanyIdAndSharingType(companyId, SharingTypes.Company);
            bool isMaxLimitReached = false;
            if (dsHomepageTemplate.HasData())
            {
                foreach (DataRow dr in dsHomepageTemplate.Tables[0].Rows)
                {
                    var homepageTemplateIdValue = Convert.ToInt32(dr["HomepageTemplateId"], CultureInfo.InvariantCulture);
                    var priority = Convert.ToInt32(dr["Priority"], CultureInfo.InvariantCulture);
                    var homepageTemplate = _homepageTemplateRepository.GetHomepageTemplateDetails(homepageTemplateIdValue, companyId);
                    var sharingType = homepageTemplate.SharingType;
                    if (newlyCreateUserIdList.HasItem() && priority == 1)
                    {
                        continue;
                    }
                    var userIdList = _homepageTemplateUserProcessor.GetUserIdList(priority, homepageTemplateIdValue, companyId);
                    var updatedUserIds = new List<int>();
                    if (newlyCreateUserIdList.HasItem() && userIdList.HasItem())
                    {
                        updatedUserIds.AddRange(from userId in newlyCreateUserIdList where userIdList.Contains(userId) select userId);
                    }
                    else if (userIdList.HasItem())
                    {
                        updatedUserIds = userIdList.ToList();
                    }
                    if (!updatedUserIds.HasItem()) continue;
                    isMaxLimitReached = ApplyHomepageTemplateByScope(applyHomepageTemplateScope, homepageTemplateIdValue, sharingType, updatedUserIds, companyId);
                }
            }
            return isMaxLimitReached;
        }

        /// <summary>
        /// Applies the homepage template layout.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="applyHomepageTemplateScope">The apply homepage template scope.</param>
        /// <returns></returns>
        public bool AdminApplyHomepageTemplateChanges(int companyId, int homepageTemplateId, int applyHomepageTemplateScope)
        {
            _homepageTemplateRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            bool isMaxLimitReached = false;
            var homepageTemplate = _homepageTemplateRepository.GetHomepageTemplateDetails(homepageTemplateId, companyId);
            var sharingType = homepageTemplate.SharingType;
            var dsHomepageTemplate = _homepageTemplateRepository.GetPriority(companyId, sharingType, homepageTemplateId);
            if (dsHomepageTemplate.HasData())
            {
                var priority = Convert.ToInt32(dsHomepageTemplate.Tables[0].Rows[0]["Priority"], CultureInfo.InvariantCulture);
                var userIdList = _homepageTemplateUserProcessor.GetUserIdList(priority, homepageTemplateId, companyId);
                if (userIdList.ToList().HasItem())
                {
                    isMaxLimitReached = ApplyHomepageTemplateByScope(applyHomepageTemplateScope, homepageTemplateId, sharingType, userIdList, companyId);
                }
            }
            return isMaxLimitReached;
        }

        /// <summary>
        /// Applies the homepage template by scope.
        /// </summary>
        /// <param name="applyHomepageTemplateScope">The apply homepage template scope.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns True if maximum limit reached, otherwise return false
        /// </returns>
        private bool ApplyHomepageTemplateByScope(int applyHomepageTemplateScope, int homepageTemplateId, int sharingType, ICollection<int> userIdList, int companyId)
        {
            var isMaxLimitReached = false;
            if (applyHomepageTemplateScope == HomepageTemplateScope.Layout)
            {
                _homepageTemplateWidgetProcessor.ApplyHomepageTemplateLayoutChanges(userIdList.ToList(), homepageTemplateId, sharingType, companyId);
            }
            else if (applyHomepageTemplateScope == HomepageTemplateScope.Item)
            {
                _homepageTemplateWidgetProcessor.ApplyHomepageTemplateWidgetChanges(userIdList.ToList(), homepageTemplateId, sharingType, companyId);
            }
            else if (applyHomepageTemplateScope == HomepageTemplateScope.LayoutAndItem)
            {
                _homepageTemplateWidgetProcessor.ApplyHomepageTemplateLayoutChanges(userIdList.ToList(), homepageTemplateId, sharingType, companyId);
                _homepageTemplateWidgetProcessor.ApplyHomepageTemplateWidgetChanges(userIdList.ToList(), homepageTemplateId, sharingType, companyId);
            }
            if (applyHomepageTemplateScope != HomepageTemplateScope.Layout)
            {
                isMaxLimitReached = _homepageTemplateWidgetLimitValidation.IsMaximumLimitReached(userIdList.ToList(), homepageTemplateId, sharingType, companyId);
            }
            return isMaxLimitReached;
        }

        #endregion
    }
}
