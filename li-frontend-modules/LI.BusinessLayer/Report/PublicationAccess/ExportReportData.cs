using System.Collections.Generic;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Export report data class
    /// </summary>
    public class ExportReportData
    {
        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportReportData"/> class.
        /// </summary>
        public ExportReportData()
        {
            PaidPublicationAccessDetail = new List<PublicationAccessDetail>();
            FreePublicationAccessDetail = new List<PublicationAccessDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher admin request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is publisher admin request; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublisherAdminRequest { get; set; }

        /// <summary>
        /// Gets or sets the paid publication access detail.
        /// </summary>
        /// <value>
        /// The paid publication access detail.
        /// </value>
        public ICollection<PublicationAccessDetail> PaidPublicationAccessDetail { get; }

        /// <summary>
        /// Gets or sets the free publication access detail.
        /// </summary>
        /// <value>
        /// The free publication access detail.
        /// </value>
        public ICollection<PublicationAccessDetail> FreePublicationAccessDetail { get; } 

        #endregion
    }
}
