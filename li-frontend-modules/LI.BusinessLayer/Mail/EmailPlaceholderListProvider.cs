using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.Mail;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;
namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email placeholder list provider class.
    /// </summary>
    public class EmailPlaceholderListProvider : BusinessBase, IEmailPlaceholderListProvider
    {
        #region Member variables

        /// <summary>
        /// The email placeholder repository
        /// </summary>
        private readonly IEmailPlaceholderRepository _emailPlaceholderRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the emailplaceholderlist provider class.
        /// </summary>
        /// <param name="subSiteCode">The subsite code.</param>
        /// <param name="emailPlaceholderRepository">The email placeholder repository.</param>
        public EmailPlaceholderListProvider(string subSiteCode, IEmailPlaceholderRepository emailPlaceholderRepository)
        {
            _emailPlaceholderRepository = emailPlaceholderRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the fixed placeholder.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="subSiteId">The subsite identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed placeholder list response.
        /// </returns>
        public EmailPlaceholderListResponse GetFixedEmailPlaceholders(int startOffset, int? subSiteId, string cultureCode)
        {
            var placeholderData = _emailPlaceholderRepository.GetFixedEmailPlaceholders(startOffset, ConfigurationParameter.PageSizeForAdminModule, subSiteId, cultureCode);
            var responseResult = new List<EmailPlaceholder>();
            if (placeholderData.HasItem())
            {
                responseResult.AddRange(Mapper.Map<List<EmailPlaceholderDTO>, List<EmailPlaceholder>>(placeholderData));
            }
            var response = new EmailPlaceholderListResponse
            {
                EmailPlaceholders = responseResult,
                GetFixedEmailPlaceholderCount = _emailPlaceholderRepository.GetFixedEmailPlaceholderCount(subSiteId, cultureCode)
            };
            return response;
        }

        #endregion
    }
}
