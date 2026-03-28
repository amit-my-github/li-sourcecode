using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for Web Content.
    /// </summary>
    public interface IContentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the web content by keys.
        /// </summary>
        /// <param name="keys">The keys.</param>
        /// <returns>Returns the list of web contents.</returns>
        Dictionary<string, string> GetWebContentByKeys(ICollection<string> keys);

        /// <summary>
        /// Gets the web content by key.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns the brief web contents based on key</returns>
        string GetWebContentByKey(string name);

        /// <summary>
        /// Gets the content of the reset password page.
        /// </summary>
        /// <returns>Returns the Reset password page contents.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        Dictionary<string, string> GetResetPasswordPageContent();

        /// <summary>
        /// Gets the content of the feedback.
        /// </summary>
        /// <param name="contentSiteCode">The conten site code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the feedback content text.</returns>
        string GetFeedbackContent(string contentSiteCode, int? companyId);

        #endregion
    }

}