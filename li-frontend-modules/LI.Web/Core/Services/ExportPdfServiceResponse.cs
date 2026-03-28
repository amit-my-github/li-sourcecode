using LI.Web.Services.DocumentOpen;

namespace LI.Web.Core.Services
{
    /// <summary>
    /// Export pdf service response class
    /// </summary>
    public class ExportPdfServiceResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public PdfResponse Response { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public string ErrorId { get; set; }

        #endregion
    }
}