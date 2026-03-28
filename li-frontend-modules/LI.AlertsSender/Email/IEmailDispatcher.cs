using System.Collections.Generic;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the email dispatcher.
    /// </summary>
    public interface IEmailDispatcher
    {
        #region Methods

        /// <summary>
        /// Dispatches the mail.
        /// </summary>
        /// <param name="toEmail">To email.</param>
        /// <param name="ccEmail">The cc email.</param>
        /// <param name="bccEmail">The BCC email.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="extraLogInfo">The extra log information.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="templatePlaceholders">The template place holders</param>
        /// <param name="templateKey">The template key.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns whether mail delivered or not
        /// </returns>
        bool DispatchMail(string toEmail, string ccEmail, string bccEmail, string subject, string extraLogInfo, string siteCode, Dictionary<string, string> templatePlaceholders, string templateKey, string cultureCode);

        #endregion
    }
}