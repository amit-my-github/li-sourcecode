using LI.Model.BusinessModel.Dossier;

namespace LI.NewsletterSender.BusinessLogicWrapper
{
    /// <summary>
    /// Interface for dossier.
    /// </summary>
    public interface IDossier
    {
        #region Methods

        /// <summary>
        /// Sends the newsletter.
        /// </summary>
        /// <param name="sendNewsletterRequest">The send newsletter request.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns status after sending the newsletter
        /// </returns>
        string SendNewsletter(SendNewsletterRequest sendNewsletterRequest, string siteCode, string uiCultureCode);

        #endregion
    }
}
