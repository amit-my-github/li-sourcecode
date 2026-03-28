using LI.Model.BusinessModel.Mail;
namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Interface for the email placeholder list provider.
    /// </summary>
    public interface IEmailPlaceholderListProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the fixed email placeholder.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed placeholder list response.
        /// </returns>
        EmailPlaceholderListResponse GetFixedEmailPlaceholders(int startOffset, int? subSiteId, string cultureCode);

        #endregion
    }
}
