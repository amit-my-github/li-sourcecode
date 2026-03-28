using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Logger class.
    /// </summary>
    public class Logger : BusinessBase, ILogger
    {
        #region Member variables

        /// <summary>
        /// The application usage logger
        /// </summary>
        private readonly IAppUsageLogger _appUsageLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Logger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUsageLogger">The application usage logger.</param>
        public Logger(string subSiteCode, IAppUsageLogger appUsageLogger)
        {
            NavigationFilters = new List<string>();
            LawAreas = new List<string>();
            _appUsageLogger = appUsageLogger;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public ICollection<string> NavigationFilters { get; }

        /// <summary>
        /// Gets or sets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public AppUserDTO UserData { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the advance search.
        /// </summary>
        /// <value>
        /// The advance search.
        /// </value>
        public AdvanceSearch AdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        public string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the response time.
        /// </summary>
        /// <value>
        /// The response time.
        /// </value>
        public int? ResponseTime { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        public string SearchRequestId { get; set; }

        /// <summary>
        /// Gets or sets the automatic click response time.
        /// </summary>
        /// <value>
        /// The automatic click response time.
        /// </value>
        public int? AutoClickResponseTime { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; }

        /// <summary>
        /// Gets or sets the similar case search.
        /// </summary>
        /// <value>
        /// The similar case search.
        /// </value>
        public SimilarCaseSearch SimilarCaseSearch { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _appUsageLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _appUsageLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        public void LogUsage()
        {
            _appUsageLogger.TotalResult = TotalResult;
            _appUsageLogger.ResponseTime = ResponseTime;
            _appUsageLogger.NavigationFilters.Clear();
            _appUsageLogger.NavigationFilters.AddRange(NavigationFilters);
            _appUsageLogger.UserId = UserId;
            _appUsageLogger.SearchText = SearchText;
            _appUsageLogger.UserData = UserData;
            _appUsageLogger.SearchAction = SearchAction;
            _appUsageLogger.ApplicationName = ApplicationName;
            _appUsageLogger.SearchType = SearchType;
            _appUsageLogger.AdvanceSearch = AdvanceSearch;
            _appUsageLogger.DocumentId = DocumentId;
            _appUsageLogger.SpecialFeatureName = SpecialFeatureName;
            _appUsageLogger.AutoClickResponseTime = AutoClickResponseTime;
            _appUsageLogger.SearchRequestId = SearchRequestId;
            _appUsageLogger.LawAreas.Clear();
            _appUsageLogger.LawAreas.AddRange(LawAreas);
            _appUsageLogger.SimilarCaseSearch = SimilarCaseSearch;
            _appUsageLogger.LogUsage();
        }

        /// <summary>
        /// Logs the response.
        /// </summary>
        /// <param name="result">The result.</param>
        public void LogResponse(SolrResult result)
        {
            _appUsageLogger.UserId = UserId;
            _appUsageLogger.UserData = UserData;
            _appUsageLogger.SearchRequestId = SearchRequestId;
            _appUsageLogger.SimilarCaseSearch = SimilarCaseSearch;
            _appUsageLogger.LogResponse(result);
        }

        #endregion
    }
}
