using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// The email template management service proxy class.
    /// </summary>
    public class EmailTemplateManagementServiceProxy : ServiceProxyBase, IEmailTemplateManagementServiceProxy
    {
        #region constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailTemplateManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public EmailTemplateManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Mail/EmailTemplateManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the email template list response.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email template list response.
        /// </returns>
        public EmailTemplateListResponse GetEmailTemplates(int startOffset, string cultureCode, string searchText)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)},
                    {"cultureCode", cultureCode.ToString(CultureInfo.InvariantCulture)},
                    {"searchText", searchText }
                };
            return GetRequest<EmailTemplateListResponse>("GetEmailTemplates", queryParam);
        }

        /// <summary>
        /// Processes the email template.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email template process.</returns>
        public string ProcessEmailTemplate(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("ProcessEmailTemplate", queryParam);
        }

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the email template data based on identifier.
        /// </returns>
        public EmailTemplate GetEmailTemplate(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id",id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<EmailTemplate>("GetEmailTemplate", queryParam);
        }


        #endregion
    }
}
