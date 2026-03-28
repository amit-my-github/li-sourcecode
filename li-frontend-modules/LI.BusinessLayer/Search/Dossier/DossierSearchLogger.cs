using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Dossier logger class.
    /// </summary>
    public class DossierSearchLogger : BusinessBase, IDossierSearchLogger
    {
        #region Member variables

        /// <summary>
        /// The application usage logger
        /// </summary>
        private readonly Logging.ILogger _applicationUsageLogger;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSearchLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="applicationUsageLogger">The application usage logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        public DossierSearchLogger(string subSiteCode, Logging.ILogger applicationUsageLogger, ISubSiteInformation subSiteInformation, IBreadcrumbTextGenerator breadcrumbTextGenerator)
        {
            NavigationFilters = new List<string>();
            _applicationUsageLogger = applicationUsageLogger;
            _subSiteInformation = subSiteInformation;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public AppUserDTO UserData { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public ICollection<string> NavigationFilters { get; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the response time.
        /// </summary>
        /// <value>
        /// The response time.
        /// </value>
        public int? ResponseTime { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _applicationUsageLogger.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _applicationUsageLogger.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        public void LogUsage()
        {
            if (!string.IsNullOrWhiteSpace(SearchAction))
            {
                LogActionUsage();
                LogSearchAction();
            }
        }

        /// <summary>
        /// Logs the action usage.
        /// </summary>

        private void LogActionUsage()
        {
            if (!string.IsNullOrWhiteSpace(SearchType) && !string.IsNullOrWhiteSpace(SearchAction) && UserId > 0 && UserData != null)
            {
                switch (SearchAction)
                {
                    case Core.Common.Constants.SearchAction.Search:
                    case Core.Common.Constants.SearchAction.PerformSearchFromResultPage:
                        LogAction(EventType.SearchText, null, GetSearchLogString(), UserData);
                        if (!string.IsNullOrWhiteSpace(SearchText))
                        {
                            LogAction(EventType.SearchData, LoggingSearchType.SearchInDossier, string.Empty, UserData);
                        }
                        if (string.Equals(SearchAction, Core.Common.Constants.SearchAction.Search, StringComparison.OrdinalIgnoreCase) && DossierId > 0)
                        {
                            LogAction(EventType.ViewDossierContents, null, string.Format(CultureInfo.InvariantCulture, "Dossier Id={0}", DossierId.ToString(CultureInfo.InvariantCulture)), UserData);
                        }
                        break;
                    case Core.Common.Constants.SearchAction.SimpleNavigation:
                    case Core.Common.Constants.SearchAction.AdvanceNavigation:
                    case Core.Common.Constants.SearchAction.RemoveNavigation:
                        _breadcrumbTextGenerator.Filters.Clear();
                        _breadcrumbTextGenerator.Filters.AddRange(NavigationFilters);
                        _breadcrumbTextGenerator.UserId = UserId;
                        LogAction(EventType.SearchData, LoggingSearchType.RefineSearchResultsDossier, _breadcrumbTextGenerator.GetBreadcrumbText(), UserData);
                        break;
                }
            }
        }

        /// <summary>
        /// Logs the search action.
        /// </summary>

        private void LogSearchAction()
        {
            if (!string.IsNullOrWhiteSpace(SearchType) && !string.IsNullOrWhiteSpace(SearchAction) && UserId > 0 && UserData != null)
            {
                switch (SearchAction)
                {
                    case Core.Common.Constants.SearchAction.Search:
                    case Core.Common.Constants.SearchAction.PerformSearchFromResultPage:
                    case Core.Common.Constants.SearchAction.SimpleNavigation:
                    case Core.Common.Constants.SearchAction.AdvanceNavigation:
                    case Core.Common.Constants.SearchAction.RemoveNavigation:
                        _breadcrumbTextGenerator.Filters.Clear();
                        _breadcrumbTextGenerator.Filters.AddRange(NavigationFilters);
                        _breadcrumbTextGenerator.UserId = UserId;
                        var logData = new ApplicationUsageLog
                        {
                            EventId = EventType.PerformSearch,
                            Timestamp = DateTime.Now,
                            SearchTypeId = (int?)LoggingSearchType.SearchInDossier,
                            SearchText = SearchText,
                            TotalResult = TotalResult,
                            ResponseTime = ResponseTime,
                            FilterPath = _breadcrumbTextGenerator.GetBreadcrumbText(),
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                            LanguageCode = UiCultureCode
                        };

                        logData.UserId = UserId;
                        logData.CompanyId = UserData.CompID;
                        logData.Department = UserData.Department;
                        logData.FunctionArea = UserData.FunctionArea;
                        logData.IsUserDataSet = true;
                        _applicationUsageLogger.LogApplicationUsage(logData);
                        break;
                }
            }
        }

        /// <summary>
        /// Logs for dossier result.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="searchTypeId">The search type identifier.</param>
        /// <param name="changesMade">The changes made.</param>
        /// <param name="userData">The user data.</param>
        private void LogAction(int? eventId, long? searchTypeId, string changesMade, AppUserDTO userData)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = eventId,
                Timestamp = DateTime.Now,
                UserId = UserId,
                CompanyId = userData.CompID,
                Department = userData.Department,
                FunctionArea = userData.FunctionArea,
                IsUserDataSet = true,
                SearchTypeId = (int?)(searchTypeId.HasValue && searchTypeId.Value > 0 ? searchTypeId : null),
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                ChangesMade = changesMade,
                LanguageCode = UiCultureCode
        };
            _applicationUsageLogger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Gets the search log string.
        /// </summary>
        /// <returns>Returns string for logging the search</returns>
        private string GetSearchLogString()
        {
            var addElement = new XElement("AllSearchText");
            var searchTextElement = new XElement("SearchText");
            searchTextElement.Add(new XElement("Text", !string.IsNullOrWhiteSpace(SearchText) ? new XCData(SearchText) : (object)string.Empty));
            searchTextElement.Add(new XElement("TitleText", string.Empty));
            searchTextElement.Add(new XElement("NotText", string.Empty));
            searchTextElement.Add(new XElement("AuthorText", string.Empty));
            searchTextElement.Add(new XElement("Count", TotalResult));
            addElement.Add(searchTextElement);
            return addElement.ToString(SaveOptions.DisableFormatting);
        }
        
        #endregion
    }
}