using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Linq;
using HomepageWidgetPosition = LI.Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Homepage widget position manager class
    /// </summary>
    public class HomepageWidgetPositionManager : BusinessBase, IHomepageWidgetPositionManager
    {
        #region Member variables

        /// <summary>
        /// The homepage widget position repository
        /// </summary>
        private readonly IHomepageWidgetPositionRepository _homepageWidgetPositionRepository;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageWidgetPositionManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public HomepageWidgetPositionManager(string subSiteCode, IHomepageWidgetPositionRepository homepageWidgetPositionRepository, IUserPreferencesRepository userPreferencesRepository, ICompanyRepository companyRepository, IAppUserRepository appUserRepository)
        {
            SubSiteCode = subSiteCode;
            _homepageWidgetPositionRepository = homepageWidgetPositionRepository;
            _userPreferencesRepository = userPreferencesRepository;
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the widgets position with rows and columns
        /// </returns>
        public ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByUserId(int userId)
        {
            if (userId > 0)
            {
                var hompageWidgetPositions = _homepageWidgetPositionRepository.GetHomepageWidgetsPositionByUserId(userId);
                var userPreference = _userPreferencesRepository.GetUserPreference(userId) ?? _userPreferencesRepository.GetDefaultUserPreferences(userId);
                if (hompageWidgetPositions.HasItem())
                {
                    var homepageWidgetsPosition = Mapper.Map<ICollection<HomepageWidgetPositionDTO>, ICollection<HomepageWidgetPosition>>(hompageWidgetPositions);
                    return HideWidgetsFromUserPreference(userPreference, homepageWidgetsPosition, false);
                }
                return GetDefaultLayout(userPreference);
            }
            return new List<HomepageWidgetPosition>();
        }

        /// <summary>
        /// Adjusts the widget position.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <param name="userPreferenceRequest">The user preference request.</param>
        public void AdjustWidgetPosition(UserPreference userPreference, UserPreferenceRequest userPreferenceRequest)
        {
            if (userPreference != null && userPreferenceRequest != null)
            {
                var userWidgetPositionList = new Dictionary<string, bool>();
                var userId = userPreference.UserID;
                if (!_homepageWidgetPositionRepository.GetHomepageWidgetsPositionByUserId(userId).HasItem())
                {
                    GetUserPreferenceFalse(userPreference);
                }
                if (userPreference.IsShowLastSearchWidgetOnPhp != userPreferenceRequest.IsShowLastSearchWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.LatestSearches, userPreferenceRequest.IsShowLastSearchWidgetOnPhp);
                }
                if (userPreference.IsShowSourceWidgetOnPhp != userPreferenceRequest.IsShowSourceWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.Sources, userPreferenceRequest.IsShowSourceWidgetOnPhp);
                }
                if (userPreference.IsShowDossierWidgetOnPhp != userPreferenceRequest.IsShowDossierWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.Dossiers, userPreferenceRequest.IsShowDossierWidgetOnPhp);
                }
                if (userPreference.IsShowInternalKnowhowWidgetOnPhp != userPreferenceRequest.IsShowInternalKnowhowWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.Knowhow, userPreferenceRequest.IsShowInternalKnowhowWidgetOnPhp);
                }
                if (userPreference.IsShowAlertWidgetOnPhp != userPreferenceRequest.IsShowAlertWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.Alerts, userPreferenceRequest.IsShowAlertWidgetOnPhp);
                }
                if (userPreference.IsShowCustomFilterWidgetOnPhp != userPreferenceRequest.IsShowCustomFilterWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.CustomFilters, userPreferenceRequest.IsShowCustomFilterWidgetOnPhp);
                }
                if (userPreference.IsShowCustomLinkWidgetOnPhp != userPreferenceRequest.IsShowCustomLinkWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.CustomLinks, userPreferenceRequest.IsShowCustomLinkWidgetOnPhp);
                }
                if (userPreference.IsShowRssFeedWidgetOnPhp != userPreferenceRequest.IsShowRssFeedWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.Rss, userPreferenceRequest.IsShowRssFeedWidgetOnPhp);
                }
                if (userPreference.IsShowLibraryCatalogWidgetOnPhp != userPreferenceRequest.IsShowLibraryCatalogWidgetOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.LibraryCatalog, userPreferenceRequest.IsShowLibraryCatalogWidgetOnPhp);
                }
                if (userPreference.IsShowLastVisitedDocumentsOnPhp != userPreferenceRequest.IsShowLastVisitedDocumentsOnPhp)
                {
                    userWidgetPositionList.Add(HomepageWidget.RecentlyOpenedDocument, userPreferenceRequest.IsShowLastVisitedDocumentsOnPhp);
                }
                if (!CheckNewsWidgetExist(userId))
                {
                    userWidgetPositionList = AddNewsWidget(userWidgetPositionList);
                }
                userWidgetPositionList = AddCompanyInternalNewsWidget(userWidgetPositionList, userId, CheckCompanyInternalNewsWidget(userId));
                AddNewPositionWidget(userWidgetPositionList, userId, userPreferenceRequest.IsShowThreeColumnsOnPhp);
            }
        }

        /// <summary>
        /// Deletes all widget position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteAllWidgetPositionByUserId(int userId)
        {
            if (userId > 0)
            {
                _homepageWidgetPositionRepository.DeleteAllWidgetPositionByUserId(userId);
            }
        }

        /// <summary>
        /// Checks the news widget exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if news widgets exists else false</returns>
        private bool CheckNewsWidgetExist(int userId)
        {
            return _homepageWidgetPositionRepository.IsWidgetExist(userId, HomepageWidget.News);
        }

        /// <summary>
        /// Checks the company internal news widget.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if company internal news widgets exists else false</returns>
        private bool CheckCompanyInternalNewsWidget(int userId)
        {
            return _homepageWidgetPositionRepository.IsWidgetExist(userId, HomepageWidget.CompanyInternalNews);
        }

        /// <summary>
        /// Adds the news widget.
        /// </summary>
        /// <param name="widgetsPositionDetails">The widgets position details.</param>
        /// <returns>Returns the widgets after inserting news widgets according to position</returns>
        private static Dictionary<string, bool> AddNewsWidget(Dictionary<string, bool> widgetsPositionDetails)
        {
            return widgetsPositionDetails.Any(x => x.Value) ? AddWidgetForPositioning(HomepageWidget.News, widgetsPositionDetails) : widgetsPositionDetails;
        }

        /// <summary>
        /// Adds the company internal news widget.
        /// </summary>
        /// <param name="widgetsPositionDetails">The widgets position details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isCompanyInternalNewsExist">if set to true company internal news exist.</param>
        /// <returns>
        /// Returns the widgets after inserting company internal news widget according to position and preference.
        /// </returns>
        private Dictionary<string, bool> AddCompanyInternalNewsWidget(Dictionary<string, bool> widgetsPositionDetails, int userId, bool isCompanyInternalNewsExist)
        {
            var isShowSeparateWidgetForInternalNews = IsShowSeparateWidgetForInternalNews(userId);
            if (isShowSeparateWidgetForInternalNews && !isCompanyInternalNewsExist)
            {
                return AddWidgetForPositioning(HomepageWidget.CompanyInternalNews, widgetsPositionDetails);
            }
            if (!isShowSeparateWidgetForInternalNews && isCompanyInternalNewsExist)
            {
                widgetsPositionDetails.Add(HomepageWidget.CompanyInternalNews, false);
            }
            return widgetsPositionDetails;
        }

        /// <summary>
        /// Adds the widget for positioning.
        /// </summary>
        /// <param name="widgetName">Name of the widget.</param>
        /// <param name="widgetsPositionDetails">The widgets position details.</param>
        /// <returns>
        /// Returns the widgets after adding given static widgets
        /// </returns>
        private static Dictionary<string, bool> AddWidgetForPositioning(string widgetName, Dictionary<string, bool> widgetsPositionDetails)
        {
            var widgetsPosition = widgetsPositionDetails.ToList();
            var widgetsWithPriority = GetWidgetPriority();
            var givenWidgetPriority = widgetsWithPriority.Where(x => string.Equals(x.WidgetName, widgetName, StringComparison.OrdinalIgnoreCase)).Select(x => x.Priority).First();
            if (widgetsPosition.Count > 0)
            {
                var firstWidgetPriority = widgetsWithPriority.Where(x => string.Equals(x.WidgetName, widgetsPosition[0].Key, StringComparison.OrdinalIgnoreCase)).Select(x => x.Priority).First();
                widgetsPosition.Insert(firstWidgetPriority > givenWidgetPriority ? 0 : 1, new KeyValuePair<string, bool>(widgetName, true));
            }
            else
            {
                widgetsPosition.Insert(0, new KeyValuePair<string, bool>(widgetName, true));
            }
            return widgetsPosition.ToDictionary(x => x.Key, x => x.Value);
        }

        /// <summary>
        /// Adds the new position widget.
        /// </summary>
        /// <param name="userWidgetPositionDetails">The user widget position details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isThreeColumn">if set to true if three column.</param>
        private void AddNewPositionWidget(IDictionary<string, bool> userWidgetPositionDetails, int userId, bool isThreeColumn)
        {
            var isDeletedAnyWidget = false;
            foreach (var userWidget in userWidgetPositionDetails)
            {
                if (userWidget.Value)
                {
                    var allWidgetPositions = _homepageWidgetPositionRepository.GetHomepageWidgetsPositionByUserId(userId).OrderByDescending(x => x.RowNumber).ThenByDescending(x => x.ColumnNumber);
                    var lastRaw = allWidgetPositions.Select(p => p.RowNumber).FirstOrDefault();
                    var lastColumn = allWidgetPositions.Where(p => p.RowNumber == lastRaw).Select(p => p.ColumnNumber).FirstOrDefault();
                    var noOfColumn = isThreeColumn ? 3 : 2;
                    var numberOfLastRow = lastRaw == 0 ? 1 : lastRaw;
                    var widgetPosition = new Data.Entity.HomepageWidgetPosition
                    {
                        RowNumber = lastColumn < noOfColumn ? numberOfLastRow : lastRaw + 1,
                        ColumnNumber = lastColumn < noOfColumn ? lastColumn + 1 : 1,
                        Widget = userWidget.Key,
                        UserId = userId
                    };
                    _homepageWidgetPositionRepository.AddHomepageWidgetPosition(widgetPosition);
                }
                else
                {
                    isDeletedAnyWidget = true;
                    _homepageWidgetPositionRepository.DeleteWidgetPositionByUserIdAndWidgetId(userId, userWidget.Key);
                }
            }
            if (isDeletedAnyWidget)
            {
                ResetPosition(userId, isThreeColumn);
            }
        }

        /// <summary>
        /// Resets the position.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isThreeColumn">if set to true if three column.</param>
        private void ResetPosition(int userId, bool isThreeColumn)
        {
            var allWidgetPositions = _homepageWidgetPositionRepository.GetHomepageWidgetsPositionByUserId(userId).OrderBy(x => x.RowNumber).ThenBy(x => x.ColumnNumber);
            var lastRaw = allWidgetPositions.Select(p => p.RowNumber).LastOrDefault();
            var noOfColumn = isThreeColumn ? 3 : 2;
            var n = 0;
            for (var i = 0; i < lastRaw; i++)
            {
                for (var j = 0; j < noOfColumn; j++)
                {
                    if (n < allWidgetPositions.Count())
                    {
                        var widgetposition = allWidgetPositions.ElementAt(n);
                        widgetposition.ColumnNumber = j + 1;
                        widgetposition.RowNumber = i + 1;
                        widgetposition.UserId = userId;
                        _homepageWidgetPositionRepository.UpdateHomepageWidgetPosition(widgetposition);
                        n++;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Gets the homepage layout by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the homepage widget layout whether it is 2 or 3 column layout
        /// </returns>
        public int GetHomepageLayoutByUserId(int userId)
        {
            if (userId > 0)
            {
                var isThreeColumnView = _userPreferencesRepository.IsThreeColumnLayoutOnPhpByUserId(userId);
                return isThreeColumnView ? 3 : 2;
            }
            return 0;
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        public void SaveWidgetsPosition(ConfigureWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            if (configureWidgetsPositionRequest != null)
            {
                _homepageWidgetPositionRepository.DeleteAllWidgetPositionByUserId(configureWidgetsPositionRequest.UserId);
                var homepageWidgets = Mapper.Map<ICollection<HomepageWidgetPosition>, ICollection<Data.Entity.HomepageWidgetPosition>>(configureWidgetsPositionRequest.HomepageWidgetsPosition);
                _homepageWidgetPositionRepository.SaveWidgetsPosition(configureWidgetsPositionRequest.UserId, homepageWidgets);
            }
        }

        /// <summary>
        /// Hides the widgets from user preference.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <param name="homepageWidgets">The homepage widgets.</param>
        /// <param name="isDefaultLayout">if set to true, if default layout else false</param>
        /// <returns>
        /// Returns widgets after removing the hidden widgets
        /// </returns>
        private ICollection<HomepageWidgetPosition> HideWidgetsFromUserPreference(UserPreference userPreference, ICollection<HomepageWidgetPosition> homepageWidgets, bool isDefaultLayout)
        {
            var companyId = _appUserRepository.GetCompanyId(userPreference.UserID) ?? 0;
            var widgetPreferences = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
            {
                {HomepageWidget.LatestSearches, userPreference.IsShowLastSearchWidgetOnPhp},
                {HomepageWidget.Dossiers, userPreference.IsShowDossierWidgetOnPhp},
                {HomepageWidget.Knowhow, userPreference.IsShowInternalKnowhowWidgetOnPhp && _companyRepository.DisplayKnowhowOnPhp(companyId)},
                {HomepageWidget.Sources, userPreference.IsShowSourceWidgetOnPhp},
                {HomepageWidget.Alerts, userPreference.IsShowAlertWidgetOnPhp},
                {HomepageWidget.CustomFilters, userPreference.IsShowCustomFilterWidgetOnPhp},
                {HomepageWidget.Rss, userPreference.IsShowRssFeedWidgetOnPhp},
                {HomepageWidget.CustomLinks, userPreference.IsShowCustomLinkWidgetOnPhp},
                {HomepageWidget.News, true},
                {HomepageWidget.CompanyInternalNews, IsShowSeparateWidgetForInternalNews(userPreference.UserID)},
                {HomepageWidget.LibraryCatalog, userPreference.IsShowLibraryCatalogWidgetOnPhp && _companyRepository.DisplayLibraryCatalogOnPhp(companyId)},
                {HomepageWidget.RecentlyOpenedDocument, userPreference.IsShowLastVisitedDocumentsOnPhp},
            };
            var showColumnsOnPhp = userPreference.IsShowThreeColumnsOnPhp ? 3 : 2;
            return !isDefaultLayout ? CheckNewAddedWidget(homepageWidgets, widgetPreferences, showColumnsOnPhp) : homepageWidgets.Where(widget => widgetPreferences.First(x => string.Equals(x.Key, widget.WidgetName, StringComparison.OrdinalIgnoreCase)).Value).ToList();
        }

        /// <summary>
        /// Checks the new added widget.
        /// </summary>
        /// <param name="homepageWidgets">The homepage widgets.</param>
        /// <param name="widgetPreferences">The widget preferences.</param>
        /// <param name="numberOfColumn">The number of column.</param>
        /// <returns>Return the widget position after check is new widget enabled.</returns>
        private static ICollection<HomepageWidgetPosition> CheckNewAddedWidget(ICollection<HomepageWidgetPosition> homepageWidgets, Dictionary<string, bool> widgetPreferences, int numberOfColumn)
        {
            var widgetPosition = homepageWidgets.ToList();
            var homepageWidgetPositions = new List<HomepageWidgetPosition>();
            var newWidgetToBeAdded = new List<HomepageWidgetPosition>();
            foreach (var preference in widgetPreferences.Where(x => x.Value))
            {
                if (widgetPosition.Find(x => x.WidgetName == preference.Key) != null)
                {
                    homepageWidgetPositions.Add(widgetPosition.Find(x => string.Equals(x.WidgetName, preference.Key, StringComparison.OrdinalIgnoreCase)));
                }
                else
                {
                    newWidgetToBeAdded.Add(new HomepageWidgetPosition { WidgetName = preference.Key, Priority = GetWidgetPriority().First(x => string.Equals(x.WidgetName, preference.Key, StringComparison.OrdinalIgnoreCase)).Priority });
                }
            }
            if (newWidgetToBeAdded.HasItem())
            {
                homepageWidgetPositions.AddRange(newWidgetToBeAdded.OrderBy(x => x.Priority).Select(widget => GetNewWidgetPosition(homepageWidgetPositions, numberOfColumn, widget.WidgetName)));
            }
            return homepageWidgetPositions.OrderBy(x => x.RowNumber).ThenBy(x => x.ColumnNumber).ToList();
        }

        /// <summary>
        /// Gets the new widget position.
        /// </summary>
        /// <param name="homepageWidgets">The homepage widgets.</param>
        /// <param name="numberOfColumn">The number of column.</param>
        /// <param name="widgetName">Name of the widget.</param>
        /// <returns>
        /// Returns the new widget position
        /// </returns>
        private static HomepageWidgetPosition GetNewWidgetPosition(ICollection<HomepageWidgetPosition> homepageWidgets, int numberOfColumn, string widgetName)
        {
            var allWidgetPositions = homepageWidgets.OrderByDescending(x => x.RowNumber).ThenByDescending(x => x.ColumnNumber);
            var lastRow = allWidgetPositions.Select(p => p.RowNumber).FirstOrDefault();
            var lastColumn = allWidgetPositions.Where(p => p.RowNumber == lastRow).Select(p => p.ColumnNumber).FirstOrDefault();
            var numberOfLastRow = lastRow == 0 ? 1 : lastRow;
            return new HomepageWidgetPosition { WidgetName = widgetName, RowNumber = lastColumn < numberOfColumn ? numberOfLastRow : lastRow + 1, ColumnNumber = lastColumn < numberOfColumn ? lastColumn + 1 : 1 };
        }

        /// <summary>
        /// Gets the widget priority.
        /// </summary>
        /// <returns>Returns the widgets according to priority</returns>
        private static ICollection<HomepageWidgetPosition> GetWidgetPriority()
        {
            return new List<HomepageWidgetPosition>
            {
                new HomepageWidgetPosition {WidgetName = HomepageWidget.LatestSearches, Priority = 1},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Sources, Priority = 2},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.CompanyInternalNews, Priority = 3},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.News, Priority = 4},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Dossiers, Priority = 5},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Knowhow, Priority = 6},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Alerts, Priority = 7},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.CustomFilters, Priority = 8},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.CustomLinks, Priority = 9},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.Rss, Priority = 10},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.LibraryCatalog, Priority = 11},
                new HomepageWidgetPosition {WidgetName = HomepageWidget.RecentlyOpenedDocument, Priority = 12}
            };
        }

        /// <summary>
        /// Gets the default layout.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <returns>Returns the default layout depending layout selected in user preference</returns>
        private ICollection<HomepageWidgetPosition> GetDefaultLayout(UserPreference userPreference)
        {
            var widgetsByPriority = HideWidgetsFromUserPreference(userPreference, GetWidgetPriority().OrderBy(x => x.Priority).ToList(), true);
            var layoutSelected = userPreference.IsShowThreeColumnsOnPhp ? 3 : 2;
            var totalRows = userPreference.IsShowThreeColumnsOnPhp ? (widgetsByPriority.Count + 2) / layoutSelected : (widgetsByPriority.Count + 1) / layoutSelected;
            var elementCount = 0;
            for (var row = 1; row <= totalRows; row++)
            {
                for (var column = 1; column <= layoutSelected; column++)
                {
                    if (elementCount <= widgetsByPriority.Count - 1)
                    {
                        widgetsByPriority.ElementAt(elementCount).RowNumber = row;
                        widgetsByPriority.ElementAt(elementCount).ColumnNumber = column;
                        elementCount++;
                    }
                }
            }
            return widgetsByPriority;
        }

        /// <summary>
        /// Gets the user preference false.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        private static void GetUserPreferenceFalse(UserPreference userPreference)
        {
            userPreference.IsShowLastSearchWidgetOnPhp = false;
            userPreference.IsShowSourceWidgetOnPhp = false;
            userPreference.IsShowDossierWidgetOnPhp = false;
            userPreference.IsShowInternalKnowhowWidgetOnPhp = false;
            userPreference.IsShowAlertWidgetOnPhp = false;
            userPreference.IsShowCustomFilterWidgetOnPhp = false;
            userPreference.IsShowRssFeedWidgetOnPhp = false;
            userPreference.IsShowCustomLinkWidgetOnPhp = false;
            userPreference.IsShowLibraryCatalogWidgetOnPhp = false;
        }

        /// <summary>
        /// Determines whether is show separate widget for internal news to the specified user identifier.
        /// </summary>
        /// <param name="userid">The userid.</param>
        /// <returns>
        /// True, if is show separate widget for internal news to the specified user identifier; otherwise, false.
        /// </returns>
        private bool IsShowSeparateWidgetForInternalNews(int userid)
        {
            return _companyRepository.IsShowSeparateWidgetForCompanyInternalNews(userid);
        }

        #endregion
    }
}