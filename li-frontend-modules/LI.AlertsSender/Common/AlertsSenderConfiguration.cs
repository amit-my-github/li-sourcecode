namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Alerts sender configuration class
    /// </summary>
    public static class AlertsSenderConfiguration
    {
        /// <summary>
        /// The maximum degree of parallelism for user
        /// </summary>
        public const int MaxDegreeOfParallelismForUser = 6;

        /// <summary>
        /// The maximum degree of parallelism for alert
        /// </summary>
        public const int MaxDegreeOfParallelismForAlert = 3;

        /// <summary>
        /// The maximum search results
        /// </summary>
        public const int MaxSearchResults = 100;

        /// <summary>
        /// The maximum search results cc
        /// </summary>
        public const int MaxSearchResultsCurrentContent = 100;

        /// <summary>
        /// The first line character length
        /// </summary>
        public const int FirstLineCharLength = 250;

        /// <summary>
        /// The second line character length
        /// </summary>
        public const int SecondLineCharLength = 500;

        /// <summary>
        /// The breadcrumb character length
        /// </summary>
        public const int BreadcrumbCharLength = 300;
        
        /// <summary>
        /// The name of the email sender
        /// </summary>
        public const string FromEmailName = "Legal Intelligence";

        /// <summary>
        /// The image path
        /// </summary>
        public const string ThemeImagePath = "/Content/Themes/Red/Images";

        /// <summary>
        /// The email basic image path
        /// </summary>
        public const string BasicImagePath = "/Content/Images";

        /// <summary>
        /// The document open url
        /// </summary>
        public const string DocumentOpenUrl = "/documents";

        /// <summary>
        /// The replay alert url
        /// </summary>
        public const string ReplayAlertUrl = "/{0}ReplayAlerts{1}";

        /// <summary>
        /// The alert unsubscribe url
        /// </summary>
        public const string AlertUnsubscribeUrl = "/Awareness";

        /// <summary>
        /// The default sub site code
        /// </summary>
        public const string DefaultSubSiteCode = "LI";

    }

}