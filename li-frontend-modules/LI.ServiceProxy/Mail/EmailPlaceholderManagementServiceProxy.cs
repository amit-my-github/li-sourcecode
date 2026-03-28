using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;
using System.Globalization;
namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// Email placeholder management proxy class.
    /// </summary>
    public class EmailPlaceholderManagementServiceProxy : ServiceProxyBase, IEmailPlaceholderManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailPlaceholderManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public EmailPlaceholderManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Mail/EmailPlaceholderManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the fixed email placeholder.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="subSiteId">The subsite identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed placeholder list response.
        /// </returns>
        public EmailPlaceholderListResponse GetFixedEmailPlaceholders(int startOffset, int? subSiteId, string cultureCode)
        {
            var queryParam = new Dictionary<string, string>
                    {
                      {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)},
                      {"subSiteId", subSiteId.HasValue ? subSiteId.Value.ToString(CultureInfo.InvariantCulture) : null },
                      {"cultureCode", cultureCode.ToString(CultureInfo.InvariantCulture)}
                    };

            return GetRequest<EmailPlaceholderListResponse>("GetFixedEmailPlaceholders", queryParam);

        }

        /// <summary>
        ///  Saves the fixed email placeholder.
        /// </summary>
        /// <param name="placeholder">The email placeholder.</param>
        /// <returns>Returns the status of operation.</returns>
        public string SaveFixedEmailPlaceholder(EmailPlaceholder placeholder)
        {
            return MakeRequest<string, EmailPlaceholder>("SaveFixedEmailPlaceholder", ServiceRequestType.Post, placeholder);
        }

        /// <summary>
        /// Gets the email placeholder data based on identifier.
        /// </summary>
        /// <param name="id">The identifier</param>
        /// <returns>Returns the email placeholder data</returns>
        public EmailPlaceholder GetEmailPlaceholder(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id",id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<EmailPlaceholder>("GetEmailPlaceholder", queryParam);
        }
        #endregion

    }
}
