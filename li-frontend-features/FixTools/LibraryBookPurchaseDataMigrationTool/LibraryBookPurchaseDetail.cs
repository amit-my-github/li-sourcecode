using System;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    /// Library book purchase detail class
    /// </summary>
    public class LibraryBookPurchaseDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The time stamp.
        /// </value>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int? EventId { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        public int? ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the document source.
        /// </summary>
        /// <value>
        /// The document source.
        /// </value>
        public string DocumentSource { get; set; }

        /// <summary>
        /// Gets or sets the changes made by user identifier.
        /// </summary>
        /// <value>
        /// The changes made by user identifier.
        /// </value>
        public int? ChangesMadeByUserId { get; set; }

        /// <summary>
        /// Gets or sets the customer segment.
        /// </summary>
        /// <value>
        /// The customer segment.
        /// </value>
        public string CustomerSegment { get; set; }

        /// <summary>
        /// Gets or sets the customer segment unit.
        /// </summary>
        /// <value>
        /// The customer segment unit.
        /// </value>
        public string CustomerSegmentUnit { get; set; }

        /// <summary>
        /// Gets or sets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the book purchased from.
        /// </summary>
        /// <value>
        /// The book purchased from.
        /// </value>
        public string BookPurchasedFrom { get; set; }

        /// <summary>
        /// Gets or sets the licenses.
        /// </summary>
        /// <value>
        /// The licenses.
        /// </value>
        public int Licenses { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        #endregion
    }
}
