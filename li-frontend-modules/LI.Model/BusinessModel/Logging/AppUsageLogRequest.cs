using System.Collections.Generic;

namespace LI.Model.BusinessModel.Logging
{
    /// <summary>
    /// Application usage request class
    /// </summary>
    public class AppUsageLogRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AppUsageLogRequest"/> class.
        /// </summary>
        public AppUsageLogRequest()
        {
            IsbnIssn = new List<string>();
            LawAreas = new List<string>();
            ModifiedLawAreas = new List<string>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the even identifier.
        /// </summary>
        /// <value>
        /// The even identifier.
        /// </value>
        public int? EventId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the change by user identifier.
        /// </summary>
        /// <value>
        /// The change by user identifier.
        /// </value>
        public int ChangeByUserId { get; set; }

        /// <summary>
        /// Gets or sets the changes made.
        /// </summary>
        /// <value>
        /// The changes made.
        /// </value>
        public string ChangesMade { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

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
        /// Gets or sets a value indicating whether this instance is user data set.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is user data set; otherwise, <c>false</c>.
        /// </value>
        public bool IsUserDataSet { get; set; }

        /// <summary>
        /// Gets or sets the search type identifier.
        /// </summary>
        /// <value>
        /// The search type identifier.
        /// </value>
        public long SearchTypeId { get; set; }

        /// <summary>
        /// Gets or sets the document source.
        /// </summary>
        /// <value>
        /// The document source.
        /// </value>
        public string DocumentSource { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the document position.
        /// </summary>
        /// <value>
        /// The document position.
        /// </value>
        public int? DocumentPosition { get; set; }

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        /// <summary>
        /// Gets or sets the dwell identifier.
        /// </summary>
        /// <value>
        /// The dwell identifier.
        /// </value>
        public string DwellId { get; set; }

        /// <summary>
        /// Gets or sets the duration.
        /// </summary>
        /// <value>
        /// The duration.
        /// </value>
        public int? Duration { get; set; }

        /// <summary>
        /// Gets or sets the pagination count.
        /// </summary>
        /// <value>
        /// The pagination count.
        /// </value>
        public int? PaginationCount { get; set; }

        /// <summary>
        /// Gets or sets the difference.
        /// </summary>
        /// <value>
        /// The difference.
        /// </value>
        public double? Difference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is removed.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is removed; otherwise, <c>false</c>.
        /// </value>
        public bool? IsRemoved { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filter path.
        /// </summary>
        /// <value>
        /// The filter path.
        /// </value>
        public string FilterPath { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int? TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete search text.
        /// </summary>
        /// <value>
        /// The autocomplete search text.
        /// </value>

        public string AutoCompleteSearchText { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete result position.
        /// </summary>
        /// <value>
        /// The autocomplete result position.
        /// </value>
        public int AutoCompleteResultPosition { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string AutoCompleteCategory { get; set; }
        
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
        /// Gets or sets the satisfaction score.
        /// </summary>
        /// <value>
        /// The satisfaction score.
        /// </value>
        public int? SatisfactionScore { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete pre search text
        /// </summary>
        /// <value>
        /// The autocomplete pre search text.
        /// </value>
        public string AutoCompletePreSearchText { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete keystroke value
        /// </summary>
        /// <value>
        /// The autocomplete keystroke value.
        /// </value>
        public int AutoCompleteKeystrokesSaved { get; set; }

        /// <summary>
        /// Gets or sets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the browser.
        /// </summary>
        /// <value>
        /// The browser.
        /// </value>
        public string Browser { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public string IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the isbn issn.
        /// </summary>
        /// <value>
        /// The isbn issn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        public ICollection<string> IsbnIssn { get; private set; }

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Gets or sets the modified query.
        /// </summary>
        /// <value>
        /// The modified query.
        /// </value>
        public string ModifiedQuery { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        /// <summary>
        /// Gets the modified law areas.
        /// </summary>
        /// <value>
        /// The modified law areas.
        /// </value>
        public ICollection<string> ModifiedLawAreas { get; private set; }

        #endregion
    }
}