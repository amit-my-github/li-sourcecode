using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using EmailTemplate = LI.Model.BusinessModel.Mail.EmailTemplate;
using PlaceholderValue = LI.Core.Common.Constants.Placeholder;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email template management class.
    /// </summary>
    public class EmailTemplateManagement : BusinessBase, IEmailTemplateManagement
    {
        #region Member variables

        /// <summary>
        /// The email template repository
        /// </summary>
        private readonly IEmailTemplateRepository _emailTemplateRepository;

        /// <summary>
        /// The email placeholder repository
        /// </summary>
        private readonly IEmailPlaceholderRepository _emailPlaceholderRepository;

        /// <summary>
        /// The template
        /// </summary>
        private readonly ITemplate _template;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The email template cache
        /// </summary>
        private readonly IEmailTemplateCache _emailTemplateCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailTemplateManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emailTemplateRepository">The email template repository.</param>
        /// <param name="emailPlaceholderRepository">The email placeholder repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="template">The template.</param>
        /// <param name="emailTemplateCache">The email template cache.</param>
        public EmailTemplateManagement(string subSiteCode, IEmailTemplateRepository emailTemplateRepository, IEmailPlaceholderRepository emailPlaceholderRepository, ISubSiteInformation subSiteInformation, ITemplate template, IEmailTemplateCache emailTemplateCache)
        {
            _emailTemplateRepository = emailTemplateRepository;
            _emailPlaceholderRepository = emailPlaceholderRepository;
            _subSiteInformation = subSiteInformation;            
            _template = template;
            _emailTemplateCache = emailTemplateCache;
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
            _template.SubSiteCode = subSiteCode;
            _emailTemplateCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);            
            _template.UiCultureCode = uiCultureCode;
            _emailTemplateCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns email template based on identifier.</returns>
        public EmailTemplate GetEmailTemplate(int id)
        {
            var emailTemplateData = _emailTemplateRepository.GetEmailTemplate(id);
            return Mapper.Map<EmailTemplateDTO, EmailTemplate>(emailTemplateData);
        }

        /// <summary>
        /// Processes the email template.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email template process.</returns>
        public string ProcessEmailTemplate(int id)
        {
            var emailTemplate = _emailTemplateRepository.GetEmailTemplate(id);
            var content = ReplaceFixedPlaceHolders(emailTemplate.Value, emailTemplate.CultureCode);
            var websiteBaseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture));
            var globalPlaceholder = new Dictionary<string, string>
            {
                {PlaceholderValue.GlobalBasicImagePath, string.Format(CultureInfo.InvariantCulture, "{0}{1}", websiteBaseUrl, @"/Content/Images/")}
            };
            var contentData = _template.ProcessTemplate(content, "", null, null, globalPlaceholder);
            return contentData.Item1;
        }

        /// <summary>
        /// Replaces the fixed place holders.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns the template value.
        /// </returns>
        private string ReplaceFixedPlaceHolders(string value, string cultureCode)
        {
            var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            var fixedPlaceholder = _emailPlaceholderRepository.GetFixedPlaceholder(siteId, cultureCode);
            if (fixedPlaceholder != null && fixedPlaceholder.Any())
            {
                for (var i = 0; i < fixedPlaceholder.Count; i++)
                {
                    var escaped = Regex.Escape("{$" + fixedPlaceholder[i].Name.Trim() + "}");
                    var regexValue = new Regex(escaped, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    value = regexValue.Replace(value, fixedPlaceholder[i].Value.Trim());
                }
            }
            return value;
        }

        #endregion

    }
}
