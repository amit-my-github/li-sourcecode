using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export bookshop transaction report event.
    /// </summary>
    public class ExportBookshopTransactionReportEvent : ExportScheduleDetail
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportBookshopTransactionReportEvent"/> class.
        /// </summary>
        public ExportBookshopTransactionReportEvent()
        {
            Statuses = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>
        /// The transaction identifier.
        /// </value>
        public string TransactionId { get; set; }

        /// <summary>
        /// Gets the statuses.
        /// </summary>
        /// <value>
        /// The statuses.
        /// </value>
        public ICollection<string> Statuses { get; private set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }

        #endregion

    }
}
