using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Template class
    /// </summary>
    public class Template : BusinessBase, ITemplate
    {
        #region Member variables

        /// <summary>
        /// The email placeholder cache
        /// </summary>
        private readonly IEmailPlaceholderCache _emailPlaceholderCache;

        /// <summary>
        /// The email template cache
        /// </summary>
        private readonly IEmailTemplateCache _emailTemplateCache;

        /// <summary>
        /// The site information
        /// </summary>
        private readonly ISubSiteInformation _siteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Template" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emailTemplateCache">The email template cache.</param>
        /// <param name="emailPlaceholderCache">The email placeholder cache.</param>
        /// <param name="siteInformation">The site information.</param>
        public Template(string subSiteCode, IEmailTemplateCache emailTemplateCache, IEmailPlaceholderCache emailPlaceholderCache, ISubSiteInformation siteInformation)
        {
            _emailTemplateCache = emailTemplateCache;
            _emailPlaceholderCache = emailPlaceholderCache;
            _siteInformation = siteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the template.
        /// </summary>
        /// <param name="templateKey">The template key.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        /// <param name="globalPlaceholders">The global placeholders.</param>
        public Tuple<string, string> SetTemplate(string templateKey, Dictionary<string, string> templatePlaceholders, Dictionary<string, string> globalPlaceholders)
        {
            var templateText = string.Empty;
            var subject = string.Empty;
            var templateData = _emailTemplateCache.GetTemplate(templateKey, UiCultureCode);
            if (templateData != null)
            {
                subject = templateData.Subject;
                templateText = templateData.Value;
            }
            if (!string.IsNullOrWhiteSpace(subject) && !string.IsNullOrWhiteSpace(templateText))
            {
                var siteInformation = _siteInformation.GetSiteByCode(SubSiteCode);
                var fixedPlaceholder = _emailPlaceholderCache.GetFixedPlaceholders(siteInformation.ID, UiCultureCode);
                return ProcessTemplate(templateText, subject, fixedPlaceholder, templatePlaceholders, globalPlaceholders);
            }
            return null;
        }

        /// <summary>
        /// Processes the EmailTemplate.Template.
        /// </summary>
        /// <param name="templateText">The template text.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="fixedPlaceholder">The fixed placeholder.</param>
        /// <param name="variablePlaceholder">The variable placeholder.</param>
        /// <param name="globalPlaceholder">The global placeholder.</param>
        public Tuple<string, string> ProcessTemplate(string templateText, string subject, ICollection<Data.Entity.DTO.EmailPlaceholderDTO> fixedPlaceholder, Dictionary<string, string> variablePlaceholder, Dictionary<string, string> globalPlaceholder)
        {
            var template = string.Empty;
            var mailSubject = string.Empty;
            if (!string.IsNullOrWhiteSpace(templateText))
            {
                template = Placeholder.ReplacePlaceholderByValue(templateText, variablePlaceholder, fixedPlaceholder, globalPlaceholder);
            }
            if (!string.IsNullOrWhiteSpace(subject))
            {
                mailSubject = Placeholder.ReplacePlaceholderByValue(subject, variablePlaceholder, fixedPlaceholder, globalPlaceholder);
            }
            return Tuple.Create(template, mailSubject);
        }

        #endregion
    }
}



