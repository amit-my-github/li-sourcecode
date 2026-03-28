using LI.Core.Common.Constants;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.General;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Change password resource manager
    /// </summary>
    public class ChangePasswordResourceManager
    {
        #region Member variables

        /// <summary>
        /// The contents
        /// </summary>
        private Dictionary<String, String> _contents;

        /// <summary>
        /// The web content service
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        /// <summary>
        /// The sub site
        /// </summary>
        private readonly string _subSite;

        #endregion

        #region "Constructors & Finalizers"

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangePasswordResourceManager"/> class.
        /// </summary>
        public ChangePasswordResourceManager(string subSite)
        {
            _subSite = subSite;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public IWebContentServiceProxy WebContentService
        {
            get
            {
                return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode(_subSite)).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()}));
            }
            set { _webContentService = value; }
        }

        /// <summary>
        /// Initializes the content.
        /// </summary>
        private void InitializeContent()
        {
            if (_contents == null)
            {
                _contents = WebContentService.GetResetPasswordPageContent();
            }
        }

        /// <summary>
        /// Gets or sets the change password top text.
        /// </summary>
        /// <value>
        /// The change password top text.
        /// </value>
        public string ChangePasswordTopText
        {
            get
            {
                InitializeContent();
                return _contents.ContainsKey(ContentKey.ChangePasswordTextTop) ? _contents[ContentKey.ChangePasswordTextTop] : null;
            }
        }

        /// <summary>
        /// Gets the welcome text.
        /// </summary>
        /// <value>
        /// The welcome text.
        /// </value>
        public string WelcomeText
        {
            get
            {
                InitializeContent();

                string welcomeText = string.IsNullOrWhiteSpace(SessionManager.UserFullName)
                                                 ? string.Format(CultureInfo.InvariantCulture, "{0} {1}.",
                                                                 TextResources.WelcomeTo,
                                                                 SubSiteManager.GetSubSiteName(SubSiteManager.GetSubSiteCode()))
                                                 : string.Format(CultureInfo.InvariantCulture, "{0}, {1} {2}.",
                                                                 SessionManager.UserFullName,
                                                                 TextResources.WelcomeTo,
                                                                 SubSiteManager.GetSubSiteName(SubSiteManager.GetSubSiteCode()));
                return welcomeText;
            }
        }

        /// <summary>
        /// Gets the change password term and condition text.
        /// </summary>
        /// <value>
        /// The change password term and condition text.
        /// </value>
        public string ChangePasswordTermAndConditionText
        {
            get
            {
                InitializeContent();
                return _contents.ContainsKey(ContentKey.ChangePasswordTermsConditionsText) ? _contents[ContentKey.ChangePasswordTermsConditionsText] : null;
            }
        }
        #endregion
    }
}