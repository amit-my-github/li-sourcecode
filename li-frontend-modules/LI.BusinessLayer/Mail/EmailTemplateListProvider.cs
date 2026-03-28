using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// The email template list provider class.
    /// </summary>
    public class EmailTemplateListProvider : BusinessBase, IEmailTemplateListProvider
    {
        #region Member variables

        /// <summary>
        /// The email template repository.
        /// </summary>
        private readonly IEmailTemplateRepository _emailTemplateRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailTemplateListProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub sitecode.</param>
        /// <param name="emailTemplateRepository">The email template respository.</param>
        public EmailTemplateListProvider(string subSiteCode, IEmailTemplateRepository emailTemplateRepository)
        {
            _emailTemplateRepository = emailTemplateRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the email templates.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates list response.
        /// </returns>
        public EmailTemplateListResponse GetEmailTemplates(int startOffset, string cultureCode, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();
            }
            var emailTemplateData = _emailTemplateRepository.GetEmailTemplates(startOffset, ConfigurationParameter.PageSizeForAdminModule, cultureCode, searchText);
            var responseResult = new List<EmailTemplate>();
            if (emailTemplateData.HasItem())
            {
                responseResult.AddRange(Mapper.Map<List<EmailTemplateDTO>, List<EmailTemplate>>(emailTemplateData));
            }
            var response = new EmailTemplateListResponse
            {
                EmailTemplates = responseResult,
                TotalResult = GetEmailTemplateCount(cultureCode, searchText)
            };
            return response;
        }

        /// <summary>
        /// Gets the email templates total count.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates total count.
        /// </returns>
        private int GetEmailTemplateCount(string cultureCode, string searchText)
        {
            return _emailTemplateRepository.GetEmailTemplateCount(cultureCode, searchText);
        }

        #endregion
    }
}
