using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Content Provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IContentProvider" />
    public class ContentProvider : BusinessBase, IContentProvider
    {
        #region Member variables

        /// <summary>
        /// The content cache
        /// </summary>
        private readonly IContentCache _contentCache;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="contentCache">The content cache.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyRepository">The company repository.</param>
        public ContentProvider(string subSiteCode, IContentCache contentCache, ISubSiteInformation subSiteInformation, ICompanyRepository companyRepository)
        {
            _contentCache = contentCache;
            _subSiteInformation = subSiteInformation;
            _companyRepository = companyRepository;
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
            _contentCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _contentCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the web content specific to keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <returns>
        /// Returns the web contents based on keys.
        /// </returns>
        public Dictionary<string, string> GetWebContentByKeys(ICollection<string> keys)
        {
            var contents = new Dictionary<string, string>();
            if (keys != null)
            {
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                foreach (string keyName in keys)
                {
                    var content = _contentCache.GetContentByName(keyName, siteId);
                    if (content == null)
                    {
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn("Content is missing . Key: " + keyName);
                    }
                    contents.Add(keyName, content);
                }
            }
            return contents;
        }

        /// <summary>
        /// Gets the brief web content by key.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns the brief web content by key</returns>
        public string GetWebContentByKey(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                var content = _contentCache.GetContentByName(name, siteId);
                if (content == null)
                {
                    LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn("Content is missing . Key: " + name);
                }
                return content;
            }
            return null;
        }

        /// <summary>
        /// Gets the list of content of the reset password page.
        /// </summary>
        /// <returns>Returns reset password content list</returns>
        public Dictionary<string, string> GetResetPasswordPageContent()
        {
            var keys = new List<string>
            {
                ContentKey.ChangePasswordTermsConditionsText,
                ContentKey.ChangePasswordTextTop
            };
            var content = GetWebContentByKeys(keys);
            return content;
        }

        /// <summary>
        /// Gets the content text of the feedback page.
        /// </summary>
        /// <param name="contentSiteCode">The content site code.</param>
        /// <param name="companyId">The company id.</param>
        /// <returns>Returns the regular or user choice web content about feedback.</returns>
        public string GetFeedbackContent(string contentSiteCode, int? companyId)
        {
            var contentText = string.Empty;
            var helpDeskEnabled = false;
            if (!string.IsNullOrWhiteSpace(contentSiteCode))
            {
                if (companyId.HasValue)
                {
                    var companySettings = _companyRepository.GetCompanySettings(companyId.Value);
                    if (companySettings?.IsHelpdesk != null && companySettings.IsHelpdesk.Value)
                    {
                        contentText = companySettings.FeedbackText.Trim();
                        helpDeskEnabled = true;
                    }
                }
                if (!helpDeskEnabled)
                {
                    var siteId = _subSiteInformation.GetSiteByCode(contentSiteCode).ID;
                    contentText = _contentCache.GetContentByName(ContentKey.HelpContactTitleText, siteId);
                }
                return contentText;
            }
            return null;
        }
        
        #endregion
    }
}