using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Logging.Data
{
    /// <summary>
    /// Application usage log class
    /// </summary>
    public class ApplicationUsageLog
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLog"/> class.
        /// </summary>
        public ApplicationUsageLog()
        {
            IsbnIssn = new List<string>();
            LawAreas = new List<string>();
            ModifiedLawAreas = new List<string>();
            ChunkIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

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
        /// Gets or sets the search type identifier.
        /// </summary>
        /// <value>
        /// The search type identifier.
        /// </value>
        public int? SearchTypeId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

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
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the document source.
        /// </summary>
        /// <value>
        /// The document source.
        /// </value>
        public string DocumentSource { get; set; }

        /// <summary>
        /// Gets or sets the filter used.
        /// </summary>
        /// <value>
        /// The filter used.
        /// </value>
        public string FilterUsed { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the changes made by user identifier.
        /// </summary>
        /// <value>
        /// The changes made by user identifier.
        /// </value>
        public int? ChangesMadeByUserId { get; set; }

        /// <summary>
        /// Gets or sets the changes made.
        /// </summary>
        /// <value>
        /// The changes made.
        /// </value>
        public string ChangesMade { get; set; }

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
        /// Gets or sets the name of the administrator.
        /// </summary>
        /// <value>
        /// The name of the administrator.
        /// </value>
        public string AdministratorName { get; set; }

        /// <summary>
        /// Gets or sets the name of the administrator company.
        /// </summary>
        /// <value>
        /// The name of the administrator company.
        /// </value>
        public string AdministratorCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the customer company identifier.
        /// </summary>
        /// <value>
        /// The customer company identifier.
        /// </value>
        public int? CustomerCompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the customer company.
        /// </summary>
        /// <value>
        /// The name of the customer company.
        /// </value>
        public string CustomerCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether user data is set.
        /// </summary>
        /// <value>
        /// <c>true</c> if user data is set; otherwise, <c>false</c>.
        /// </value>
        public bool IsUserDataSet { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public string IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the campaign template.
        /// </summary>
        /// <value>
        /// The campaign template.
        /// </value>
        public string CampaignTemplate { get; set; }

        /// <summary>
        /// Gets or sets the channel.
        /// </summary>
        /// <value>
        /// The channel.
        /// </value>
        public string Channel { get; set; }

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the visited source.
        /// </summary>
        /// <value>
        /// The visited source.
        /// </value>
        public string VisitedSource { get; set; }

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
        /// Gets or sets the automatic complete search text.
        /// </summary>
        /// <value>
        /// The automatic complete search text.
        /// </value>
        public string AutoCompleteSearchText { get; set; }

        /// <summary>
        /// Gets or sets the result position.
        /// </summary>
        /// <value>
        /// The result position.
        /// </value>
        public int AutoCompleteResultPosition { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string AutoCompleteCategory { get; set; }

        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>
        /// The run identifier.
        /// </value>
        public string RunId { get; set; }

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
        /// Gets or sets the response header.
        /// </summary>
        /// <value>
        /// The response header.
        /// </value>
        public string ResponseHeader { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public string DocumentIds { get; set; }

        /// <summary>
        /// Gets or sets the satisfaction score.
        /// </summary>
        /// <value>
        /// The satisfaction score.
        /// </value>
        public int? SatisfactionScore { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the subtopic.
        /// </summary>
        /// <value>
        /// The subtopic.
        /// </value>
        public string Subtopic { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete pre search text
        /// </summary>
        /// <value>
        /// The autocomplete pre search text.
        /// </value>
        public string AutoCompletePreSearchText { get; set; }

        /// <summary>
        /// Gets or sets the autocomplete keystrokes saved
        /// </summary>
        /// <value>
        /// The autocomplete keystroke saved.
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
        /// Gets or sets the response time.
        /// </summary>
        /// <value>
        /// The response time.
        /// </value>
        public int? ResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the user email address.
        /// </summary>
        /// <value>
        /// The user email address.
        /// </value>
        public string UserEmailAddress { get; set; }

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
        /// Gets or sets a value indicating whether prevent sub site logging.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent sub site logging; otherwise, <c>false</c>.
        /// </value>
        public bool PreventSubSiteLogging { get; set; }

        /// <summary>
        /// Gets or sets the automatic click response time.
        /// </summary>
        /// <value>
        /// The automatic click response time.
        /// </value>
        public int? AutoClickResponseTime { get; set; }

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
        /// Gets or sets the book title.
        /// </summary>
        /// <value>
        /// The book title.
        /// </value>
        public string BookTitle { get; set; }

        /// <summary>
        /// Gets or sets the book price.
        /// </summary>
        /// <value>
        /// The book price.
        /// </value>
        public float BookPrice { get; set; }

        /// <summary>
        /// Gets or sets the order amount.
        /// </summary>
        /// <value>
        /// The order amount.
        /// </value>
        public float OrderAmount { get; set; }

        /// <summary>
        /// Gets or sets the order reference identifier.
        /// </summary>
        /// <value>
        /// The order reference identifier.
        /// </value>
        public string OrderReferenceId { get; set; }

        /// <summary>
        /// Gets or sets the payment provider identifier.
        /// </summary>
        /// <value>
        /// The payment provider identifier.
        /// </value>
        public string PaymentProviderId { get; set; }

        /// <summary>
        /// Gets or sets the order status.
        /// </summary>
        /// <value>
        /// The order status.
        /// </value>
        public string OrderStatus { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        public string PresentationType { get; set; }

        /// <summary>
        /// Gets or sets the configuration identifier.
        /// </summary>
        /// <value>
        /// The configuration identifier.
        /// </value>
        public long? ConfigurationId { get; set; }

        /// <summary>
        /// Gets or sets the completion tokens.
        /// </summary>
        /// <value>
        /// The completion tokens.
        /// </value>
        public int? CompletionTokens { get; set; }

        /// <summary>
        /// Gets or sets the prompt tokens.
        /// </summary>
        /// <value>
        /// The prompt tokens.
        /// </value>
        public int? PromptTokens { get; set; }

        /// <summary>
        /// Gets or sets the total tokens.
        /// </summary>
        /// <value>
        /// The total tokens.
        /// </value>
        public int? TotalTokens { get; set; }

        /// <summary>
        /// Gets or sets the input.
        /// </summary>
        /// <value>
        /// The input.
        /// </value>
        public string Input { get; set; }

        /// <summary>
        /// Gets or sets the output.
        /// </summary>
        /// <value>
        /// The output.
        /// </value>
        public string Output { get; set; }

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

        /// <summary>
        /// Gets the chunk ids.
        /// </summary>
        /// <value>
        /// The chunk ids.
        /// </value>
        public ICollection<string> ChunkIds { get; private set; }

        #endregion
    }
}
