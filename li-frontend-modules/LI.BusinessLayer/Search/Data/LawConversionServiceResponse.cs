using System.Net;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Law conversion service response class
    /// </summary>
    public class LawConversionServiceResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public string Data { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public HttpStatusCode Status { get; set; }

        /// <summary>
        /// Gets or sets the location header.
        /// </summary>
        /// <value>
        /// The location header.
        /// </value>
        public string LocationHeader { get; set; }

        #endregion
    }
}
