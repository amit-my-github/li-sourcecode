namespace LI.Core.Solr.Field
{
    /// <summary>
    /// Application usage index class
    /// </summary>
    public static class AppUsageIndex
    {
        #region Member variables

        /// <summary>
        /// The identifier
        /// </summary>
        public const string Id = "ID";

        /// <summary>
        /// The timestamp
        /// </summary>
        public const string Timestamp = "TimeStamp";

        /// <summary>
        /// The event identifier
        /// </summary>
        public const string EventId = "EventID";

        /// <summary>
        /// The search type identifier
        /// </summary>
        public const string SearchTypeId = "SearchTypeID";

        /// <summary>
        /// The user identifier
        /// </summary>
        public const string UserId = "UserID";

        /// <summary>
        /// The document URL
        /// </summary>
        public const string DocumentUrl = "DocumentURL";

        /// <summary>
        /// The document source
        /// </summary>
        public const string DocumentSource = "DocumentSource";

        /// <summary>
        /// The filter used
        /// </summary>
        public const string FilterUsed = "FilterUsed";

        /// <summary>
        /// The changes made
        /// </summary>
        public const string ChangesMade = "ChangesMade";

        /// <summary>
        /// The change by user identifier
        /// </summary>
        public const string ChangeByUserId = "ChangeByUserID";

        /// <summary>
        /// The remarks
        /// </summary>
        public const string Remarks = "Remarks";

        /// <summary>
        /// The document identifier
        /// </summary>
        public const string DocumentId = "DocumentID";

        /// <summary>
        /// The application identifier
        /// </summary>
        public const string AppId = "AppID";

        /// <summary>
        /// The short timestamp
        /// </summary>
        public const string ShortTimestamp = "ShortTimeStamp";

        /// <summary>
        /// The publisher
        /// </summary>
        public const string Publisher = "Publisher";

        /// <summary>
        /// The company identifier
        /// </summary>
        public const string CompanyId = "CompID";

        /// <summary>
        /// The department
        /// </summary>
        public const string Department = "Department";

        /// <summary>
        /// The function area
        /// </summary>
        public const string FunctionArea = "FunctionArea";

        /// <summary>
        /// The year
        /// </summary>
        public const string Year = "Year";

        /// <summary>
        /// The week
        /// </summary>
        public const string Week = "Week";

        /// <summary>
        /// The quarter
        /// </summary>
        public const string Quarter = "Quarter";

        /// <summary>
        /// The month
        /// </summary>
        public const string Month = "Month";

        /// <summary>
        /// The site identifier
        /// </summary>
        public const string SiteId = "SiteID";

        /// <summary>
        /// The document source search
        /// </summary>
        public const string DocumentSourceSearch = "DocumentSource_Search";

        /// <summary>
        /// The publisher search
        /// </summary>
        public const string PublisherSearch = "Publisher_Search";

        /// <summary>
        /// The department search
        /// </summary>
        public const string DepartmentSearch = "Department_Search";

        /// <summary>
        /// The function area search
        /// </summary>
        public const string FunctionAreaSearch = "FunctionArea_Search";

        /// <summary>
        /// The admin name
        /// </summary>
        public const string AdminName = "AdminName";

        /// <summary>
        /// The admin company name
        /// </summary>
        public const string AdminCompanyName = "AdminCompanyName";

        /// <summary>
        /// The customer company identifier
        /// </summary>
        public const string CustomerCompanyId = "CustomerCompanyID";

        /// <summary>
        /// The customer company name
        /// </summary>
        public const string CustomerCompanyName = "CustomerCompanyName";

        /// <summary>
        /// The changes made search
        /// </summary>
        public const string ChangesMadeSearch = "ChangesMade_Search";

        /// <summary>
        /// The search text
        /// </summary>
        public const string SearchText = "SearchText";

        /// <summary>
        /// The filter path
        /// </summary>
        public const string FilterPath = "FilterPath";

        /// <summary>
        /// The total result
        /// </summary>
        public const string TotalResult = "TotalResult";

        /// <summary>
        /// The campaign template
        /// </summary>
        public const string CampaignTemplate = "CampaignTemplate";

        /// <summary>
        /// The ip address
        /// </summary>
        public const string IpAddress = "IPAddress";

        /// <summary>
        /// The unique user
        /// </summary>
        public const string UniqueUsers = "UniqueUsers";
        
        /// <summary>
        /// The channel
        /// </summary>
        public const string Channel = "Channel";

        /// <summary>
        /// The token
        /// </summary>
        public const string Token = "Token";

        /// <summary>
        /// The search text search
        /// </summary>
        public const string SearchTextSearch = "SearchText_Search";

        /// <summary>
        /// The visited source
        /// </summary>
        public const string VisitedSource = "VisitedSource";

        /// <summary>
        /// The search session identifier
        /// </summary>
        public const string SearchSessionId = "SearchSessionId";

        /// <summary>
        /// The dwell identifier
        /// </summary>
        public const string DwellId = "DwellId";

        /// <summary>
        /// The duration
        /// </summary>
        public const string Duration = "Duration";

        /// <summary>
        /// The pagination count
        /// </summary>
        public const string PaginationCount = "PaginationCount";

        /// <summary>
        /// The difference
        /// </summary>
        public const string Difference = "Difference";

        /// <summary>
        /// The document position
        /// </summary>
        public const string DocumentPosition = "DocumentPosition";

        /// <summary>
        /// The is removed
        /// </summary>
        public const string IsRemoved = "IsRemoved";

        /// <summary>
        /// The autocomplete search text
        /// </summary>
        public const string AutoCompleteSearchText = "SearchText_AC";

        /// <summary>
        /// The autocomplete result position
        /// </summary>
        public const string AutoCompleteResultPosition = "ResultPosition_AC";

        /// <summary>
        /// The autocomplete category
        /// </summary>
        public const string AutoCompleteCategory = "Category_AC";

        /// <summary>
        /// The run identifier
        /// </summary>
        public const string RunId = "RunID";

        /// <summary>
        /// The customer segment
        /// </summary>
        public const string CustomerSegment = "CustomerSegment";

        /// <summary>
        /// The customer segment unit
        /// </summary>
        public const string CustomerSegmentUnit = "CustomerSegmentUnit";

        /// <summary>
        /// The response header
        /// </summary>
        public const string ResponseHeader = "ResponseHeader";

        /// <summary>
        /// The document ids
        /// </summary>
        public const string DocumentIds = "DocumentIDs";

        /// <summary>
        /// The satisfaction score
        /// </summary>
        public const string SatisfactionScore = "SatisfactionScore";

        /// <summary>
        /// The topic
        /// </summary>
        public const string Topic = "Topic";

        /// <summary>
        /// The subtopic
        /// </summary>
        public const string Subtopic = "Subtopic";

        /// <summary>
        /// The autocomplete pre search text
        /// </summary>
        public const string AutoCompletePreSearchText = "SearchTextPre_AC";

        /// <summary>
        /// The autocomplete keystroke saved
        /// </summary>
        public const string AutoCompleteKeystrokesSaved = "KeystrokesSaved_AC";

        /// <summary>
        /// The language code
        /// </summary>
        public const string LanguageCode = "LanguageCode";

        /// <summary>
        /// The total keystrokes saved
        /// </summary>
        public const string TotalKeystrokesSaved = "TotalKeystrokesSaved";

        /// <summary>
        /// The browser
        /// </summary>
        public const string Browser = "Browser";

        /// <summary>
        /// The response time
        /// </summary>
        public const string ResponseTime = "ResponseTime";

        /// <summary>
        /// The user email address/
        /// </summary>
        public const string UserEmailAddress = "UserEmailAddress";

        /// <summary>
        /// The user email address search
        /// </summary>
        public const string UserEmailAddressSearch = "UserEmailAddress_Search";

        /// <summary>
        /// The book purchased from
        /// </summary>
        public const string BookPurchasedFrom = "BookPurchasedFrom";

        /// <summary>
        /// The licenses
        /// </summary>
        public const string Licenses = "Licenses";

        /// <summary>
        /// The average response time
        /// </summary>
        public const string AverageResponseTime = "Average_ResponseTime";

        /// <summary>
        /// The automatic click response time
        /// </summary>
        public const string AutoClickResponseTime = "AutoClickResponseTime";

        /// <summary>
        /// The isbn issn
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public const string IsbnIssn = "ISBNISSN";

        /// <summary>
        /// The book title
        /// </summary>
        public const string BookTitle = "BookTitle";

        /// <summary>
        /// The order amount
        /// </summary>
        public const string OrderAmount = "OrderAmount";

        /// <summary>
        /// The order reference identifier
        /// </summary>
        public const string OrderReferenceId = "OrderReferenceId";

        /// <summary>
        /// The payment provider identifier
        /// </summary>
        public const string PaymentProviderId = "PaymentProviderId";

        /// <summary>
        /// The book price
        /// </summary>
        public const string BookPrice = "BookPrice";

        /// <summary>
        /// The order status
        /// </summary>
        public const string OrderStatus = "OrderStatus";

        /// <summary>
        /// The source type
        /// </summary>
        public const string SourceType = "SourceType";

        /// <summary>
        /// The average response time
        /// </summary>
        public const string AverageSatisfactionScore = "Average_SatisfactionScore";

        /// <summary>
        /// The presentation type
        /// </summary>
        public const string PresentationType = "PresentationType";

        /// <summary>
        /// The configuration identifier
        /// </summary>
        public const string ConfigurationId = "ConfigurationId";

        /// <summary>
        /// The completion tokens
        /// </summary>
        public const string CompletionTokens = "CompletionTokens";

        /// <summary>
        /// The prompt tokens
        /// </summary>
        public const string PromptTokens = "PromptTokens";

        /// <summary>
        /// The total tokens
        /// </summary>
        public const string TotalTokens = "TotalTokens";

        /// <summary>
        /// The input
        /// </summary>
        public const string Input = "Input";

        /// <summary>
        /// The output
        /// </summary>
        public const string Output = "Output";

        /// <summary>
        /// The query
        /// </summary>
        public const string Query = "Query";

        /// <summary>
        /// The modified query
        /// </summary>
        public const string ModifiedQuery = "ModifiedQuery";

        /// <summary>
        /// The law area
        /// </summary>
        public const string LawArea = "LawArea";

        /// <summary>
        /// The modified law area
        /// </summary>
        public const string ModifiedLawArea = "ModifiedLawArea";

        /// <summary>
        /// The chunk identifier
        /// </summary>
        public const string ChunkId = "ChunkId";

        #endregion
    }
}
