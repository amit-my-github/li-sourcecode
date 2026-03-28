using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System;
using System.Collections.Generic;
using System.Linq;
using HomepageTemplateWidgetPosition = LI.Model.BusinessModel.PersonalHomepageTemplate.HomepageTemplateWidgetPosition;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageTemplate WidgetPositionManager class
    /// </summary>
    public class HomepageTemplateWidgetPositionManager : BusinessBase, IHomepageTemplateWidgetPositionManager
    {
        #region Member variables

        /// <summary>
        /// The homepage widget position repository
        /// </summary>
        private readonly IHomepageTemplateWidgetPositionRepository _homepageWidgetPositionRepository;

        /// <summary>
        /// The homepage template repository
        /// </summary>
        private readonly IHomepageTemplateRepository _homepageTemplateRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateWidgetPositionManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageWidgetPositionRepository">The homepage widget position repository.</param>
        /// <param name="homepageTemplateRepository">The homepage template repository.</param>
        public HomepageTemplateWidgetPositionManager(string subSiteCode, IHomepageTemplateWidgetPositionRepository homepageWidgetPositionRepository, IHomepageTemplateRepository homepageTemplateRepository)
        {
            SubSiteCode = subSiteCode;
            _homepageWidgetPositionRepository = homepageWidgetPositionRepository;
            _homepageTemplateRepository = homepageTemplateRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage layout by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template column</returns>
        public int GetHomepageLayoutColumnsByTemplateId(int templateId)
        {
            if (templateId > 0)
            {
                var isThreeColumnView = _homepageTemplateRepository.IsThreeColumnLayoutOnPhpByTemplateId(templateId);
                return isThreeColumnView ? 3 : 2;
            }
            return 0;
        }

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template collection of details</returns>
        public ICollection<HomepageTemplateWidgetPosition> GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            var homepageTemplates = new List<HomepageTemplateWidgetPosition>();
            if (templateId > 0)
            {
                var homepageWidgetPositions = _homepageWidgetPositionRepository.GetHomepageWidgetsPositionByTemplateId(templateId);
                var homepageTemplate = _homepageTemplateRepository.GetTemplatePreference(templateId);
                if (homepageWidgetPositions.HasItem())
                {
                    var homepageWidgetsPosition = Mapper.Map<ICollection<HomepageTemplateWidgetPositionDTO>, ICollection<HomepageTemplateWidgetPosition>>(homepageWidgetPositions);
                    return HideWidgets(homepageTemplate, homepageWidgetsPosition, false);
                }

                return GetDefaultTemplateLayout(homepageTemplate);
            }
            return homepageTemplates;
        }

        /// <summary>
        /// Gets the default layout.
        /// </summary>
        /// <param name="homepageTemplate">The homepage template.</param>
        /// <returns>Returns the default layout depending layout selected in home page template preference</returns>
        private ICollection<HomepageTemplateWidgetPosition> GetDefaultTemplateLayout(HomepageTemplate homepageTemplate)
        {
            var widgetsByPriority = HideWidgets(homepageTemplate, GetHomepageTemplateWidgetPriority().OrderBy(x => x.Priority).ToList(), true);
            var layoutSelected = homepageTemplate.IsShowThreeColumnsOnPhp ? 3 : 2;
            var totalRows = homepageTemplate.IsShowThreeColumnsOnPhp ? (widgetsByPriority.Count + 2) / layoutSelected : (widgetsByPriority.Count + 1) / layoutSelected;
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
        /// Hides the widgets.
        /// </summary>
        /// <param name="homepageTemplate">The homepage template.</param>
        /// <param name="homepageWidgets">The homepage widgets.</param>
        /// <param name="isDefaultLayout">if set to <c>true</c> [is default layout].</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private ICollection<HomepageTemplateWidgetPosition> HideWidgets(HomepageTemplate homepageTemplate, ICollection<HomepageTemplateWidgetPosition> homepageWidgets, bool isDefaultLayout)
        {
            var widgetPreferences = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
            {
                {HomepageWidget.LatestSearches,true},
                {HomepageWidget.Dossiers, true},
                {HomepageWidget.Knowhow, true},
                {HomepageWidget.Sources, true},
                {HomepageWidget.Alerts, true},
                {HomepageWidget.CustomFilters, true},
                {HomepageWidget.Rss, true},
                {HomepageWidget.CustomLinks, true},
                {HomepageWidget.News, true},
                {HomepageWidget.CompanyInternalNews, true},
                {HomepageWidget.RecentlyOpenedDocument, true}
            };
            return !isDefaultLayout ? CheckNewAddedHomepageTemplateWidget(homepageWidgets, widgetPreferences, GetIsShowThreeColumnsOnPhp(homepageTemplate.IsShowThreeColumnsOnPhp)) : homepageWidgets.Where(widget => widgetPreferences.First(x => string.Equals(x.Key, widget.WidgetName, StringComparison.OrdinalIgnoreCase)).Value).ToList();
        }

        /// <summary>
        /// Gets the is show three columns on PHP.
        /// </summary>
        /// <param name="isShowThreeColumnsOnPhp">if set to <c>true</c> [is show three columns on PHP].</param>
        /// <returns>Return true or false if IsShowThreeColumnsOnPhp</returns>
        private static int GetIsShowThreeColumnsOnPhp(bool isShowThreeColumnsOnPhp)
        {
            return isShowThreeColumnsOnPhp ? 3 : 2;
        }

        /// <summary>
        /// Checks the new added widget.
        /// </summary>
        /// <param name="homepageWidgets">The homepage widgets.</param>
        /// <param name="widgetPreferences">The widget preferences.</param>
        /// <param name="numberOfColumn">The number of column.</param>
        /// <returns>Return the widget position after check is new widget enabled.</returns>
        private static ICollection<HomepageTemplateWidgetPosition> CheckNewAddedHomepageTemplateWidget(ICollection<HomepageTemplateWidgetPosition> homepageWidgets, Dictionary<string, bool> widgetPreferences, int numberOfColumn)
        {
            var widgetPosition = homepageWidgets.ToList();
            var homepageWidgetPositions = new List<HomepageTemplateWidgetPosition>();
            var newWidgetToBeAdded = new List<HomepageTemplateWidgetPosition>();
            foreach (var preference in widgetPreferences.Where(x => x.Value))
            {
                if (widgetPosition.Find(x => x.WidgetName == preference.Key) != null)
                {
                    homepageWidgetPositions.Add(widgetPosition.Find(x => string.Equals(x.WidgetName, preference.Key, StringComparison.OrdinalIgnoreCase)));
                }
                else
                {
                    newWidgetToBeAdded.Add(new HomepageTemplateWidgetPosition { WidgetName = preference.Key, Priority = GetHomepageTemplateWidgetPriority().First(x => string.Equals(x.WidgetName, preference.Key, StringComparison.OrdinalIgnoreCase)).Priority });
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
        private static HomepageTemplateWidgetPosition GetNewWidgetPosition(ICollection<HomepageTemplateWidgetPosition> homepageWidgets, int numberOfColumn, string widgetName)
        {
            var allWidgetPositions = homepageWidgets.OrderByDescending(x => x.RowNumber).ThenByDescending(x => x.ColumnNumber);
            // ReSharper disable once PossibleMultipleEnumeration
            var lastRow = allWidgetPositions.Select(p => p.RowNumber).FirstOrDefault();
            // ReSharper disable once PossibleMultipleEnumeration
            var lastColumn = allWidgetPositions.Where(p => p.RowNumber == lastRow).Select(p => p.ColumnNumber).FirstOrDefault();
            return new HomepageTemplateWidgetPosition { WidgetName = widgetName, RowNumber = GetRowNumber(lastColumn, numberOfColumn, lastRow), ColumnNumber = GetColumnNumber(lastColumn, numberOfColumn) };
        }

        /// <summary>
        /// Gets the column number.
        /// </summary>
        /// <param name="lastColumn">The last column.</param>
        /// <param name="numberOfColumn">The number of column.</param>
        /// <returns></returns>
        private static int GetColumnNumber(int lastColumn, int numberOfColumn)
        {
            return lastColumn < numberOfColumn ? lastColumn + 1 : 1;
        }

        /// <summary>
        /// Gets the row number.
        /// </summary>
        /// <param name="lastColumn">The last column.</param>
        /// <param name="numberOfColumn">The number of column.</param>
        /// <param name="lastRow">The last row.</param>
        /// <returns></returns>
        private static int GetRowNumber(int lastColumn, int numberOfColumn, int lastRow)
        {
            if (lastColumn < numberOfColumn)
            {
                return lastRow == 0 ? 1 : lastRow;
            }
            else
            {
                return lastRow + 1;
            }
        }

        /// <summary>
        /// Gets the homepage template widget priority.
        /// </summary>
        /// <returns>Return the widget priority</returns>
        private static ICollection<HomepageTemplateWidgetPosition> GetHomepageTemplateWidgetPriority()
        {
            return new List<HomepageTemplateWidgetPosition>
            {
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.LatestSearches, Priority = 1},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Sources, Priority = 2},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.CompanyInternalNews, Priority = 3},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.News, Priority = 4},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Dossiers, Priority = 5},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Knowhow, Priority = 6},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Alerts, Priority = 7},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.CustomFilters, Priority = 8},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.CustomLinks, Priority = 9},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.Rss, Priority = 10},
                new HomepageTemplateWidgetPosition {WidgetName = HomepageWidget.RecentlyOpenedDocument, Priority = 11}
            };
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        public void SaveWidgetsPosition(ConfigureTemplateWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            if (configureWidgetsPositionRequest != null)
            {
                _homepageWidgetPositionRepository.DeleteAllWidgetPositionByTemplateId(configureWidgetsPositionRequest.TemplateId);
                var homepageWidgets = Mapper.Map<ICollection<HomepageTemplateWidgetPosition>, ICollection<TemplateWidgetPosition>>(configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition);
                _homepageWidgetPositionRepository.SaveWidgetsPosition(configureWidgetsPositionRequest.TemplateId, homepageWidgets);
            }
        }

        #endregion
    }
}
