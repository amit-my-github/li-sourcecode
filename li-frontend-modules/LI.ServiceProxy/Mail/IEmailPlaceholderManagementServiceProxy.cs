using LI.Model.BusinessModel.Mail;
namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// Interface for the email placeholder management service proxy.
    /// </summary>
   public interface IEmailPlaceholderManagementServiceProxy : IServiceProxyBase
   {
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
       EmailPlaceholderListResponse GetFixedEmailPlaceholders(int startOffset, int? subSiteId, string cultureCode);

       /// <summary>
       /// Saves the fixed email placeholder.
       /// </summary>
       /// <param name="placeholder">The email placeholder.</param>
       /// <returns>Returns the status of operation.</returns>
       string SaveFixedEmailPlaceholder(EmailPlaceholder placeholder);

       /// <summary>
       /// Gets the email placeholder data based on identifier.
       /// </summary>
       /// <param name="id">The identifier.</param>
       /// <returns>Returns the email placeholder data.</returns>
       EmailPlaceholder GetEmailPlaceholder(int id);

       #endregion
   }
}
