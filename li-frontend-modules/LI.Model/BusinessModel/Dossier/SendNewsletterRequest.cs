using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Send newsletter request class
    /// </summary>
    public class SendNewsletterRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search request.
        /// </summary>
        /// <value>
        /// The search request.
        /// </value>
        public SearchV2.SearchRequest SearchRequest { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether only preview is required or actual operation is also to be performed
        /// </summary>
        /// <value>
        ///   <c>true</c> if only preview is required; otherwise, <c>false</c>.
        /// </value>
        public bool IsPreview { get; set; }

        /// <summary>
        /// Gets or sets the newsletter distribution request.
        /// </summary>
        /// <value>
        /// The newsletter distribution request.
        /// </value>
        public NewsletterDistributionRequest NewsletterDistributionRequest { get; set; }

        #endregion
    }
}