using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library book edit price request class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LibraryBookEditPriceRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public string Price { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}