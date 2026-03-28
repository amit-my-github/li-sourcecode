using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature navigation provider
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureNavigationProvider" />
    public class SpecialFeatureNavigationProvider : BusinessBase, ISpecialFeatureNavigationProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureNavigationProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SpecialFeatureNavigationProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the special feature search data.
        /// </summary>
        /// <value>
        /// The special feature search data.
        /// </value>
        public SpecialFeatureSearchData SpecialFeatureSearchData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent navigation.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent navigation; otherwise, <c>false</c>.
        /// </value>
        public bool PreventNavigation { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            SpecialFeatureSearchData = null;
            PreventNavigation = false;
        }

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns>Returns navigation</returns>
        public ICollection<NavigationGroup> GetNavigation(ICollection<NavigationGroup> navigationGroups)
        {
            navigationGroups = navigationGroups ?? new List<NavigationGroup>();
            if (SpecialFeatureSearchData != null)
            {
                SetSpecialFeatureNavigation(navigationGroups);
                SetParliamentDossierNumberNavigation(navigationGroups);
            }
            return navigationGroups.OrderBy(x => x.SortingPriority).ToList();
        }

        /// <summary>
        /// Sets the special feature navigation.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        private void SetSpecialFeatureNavigation(ICollection<NavigationGroup> navigationGroups)
        {
            if (!PreventNavigation && SpecialFeatureSearchData.CurrentSpecialFeatureLink == null && SpecialFeatureSearchData.SpecialFeatureLinks.Count > 1)
            {
                var group = new NavigationGroup
                {
                    Field = CustomNavigations.DocumentLink,
                    DisplayText = TextResourceManager.GetResource(TextResourceKeys.ParliamentHistoryTypeNavigationName, UiCultureCode),
                    SortingPriority = GroupSortingPriority.GetSortingPriority(CustomNavigations.DocumentLink),
                    NavigationItems = new List<NavigationItem>()
                };
                group.NavigationItems.AddRange(SpecialFeatureSearchData.SpecialFeatureLinks.Select(x => new NavigationItem
                {
                    DisplayText = x.LabelOnFilterPanel,
                    Value = x.Name
                }).ToList());
                navigationGroups.Add(group);
            }
        }

        /// <summary>
        /// Sets the parliament dossier number navigation.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        private void SetParliamentDossierNumberNavigation(ICollection<NavigationGroup> navigationGroups)
        {
            var parliamentDossierGroup = navigationGroups.FirstOrDefault(x => string.Equals(x.Field, SearchIndex.ParlDossierNumber, StringComparison.OrdinalIgnoreCase));
            if (SpecialFeatureSearchData.ShowParliamentDossierNumberNavigation && SpecialFeatureSearchData.CurrentSpecialFeatureLink != null && parliamentDossierGroup != null && parliamentDossierGroup.NavigationItems.HasItem())
            {
                var parliamentDossiers = parliamentDossierGroup.NavigationItems.ToList();
                ICollection<NavigationGroup> groups = null;
                if (string.Equals(SpecialFeatureSearchData.CurrentSpecialFeatureLink.Name, SpecialFeatureLinkType.LawHistory, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(SpecialFeatureSearchData.DocumentId))
                {
                    groups = GetParliamentDossierNumberNavigationForParliamentHistory(parliamentDossiers, UiCultureCode);
                }
                navigationGroups.Remove(parliamentDossierGroup);
                if (groups != null && groups.Count > 0)
                {
                    navigationGroups.AddRange(groups);
                }
            }
        }

        /// <summary>
        /// Gets the parliament dossier number navigation for parliament history.
        /// </summary>
        /// <param name="parliamentDossiers">The parliament dossiers.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns navigation groups for parliament history
        /// </returns>
        private static ICollection<NavigationGroup> GetParliamentDossierNumberNavigationForParliamentHistory(ICollection<NavigationItem> parliamentDossiers, string uiCultureCode)
        {
            var groups = new List<NavigationGroup>();
            if (parliamentDossiers.HasItem())
            {
                var sortingPriority = GroupSortingPriority.GetSortingPriority(SearchIndex.ParlDossierNumber);
                var parliamentDossierNavigationItems = GetNavigationItems(parliamentDossiers);
                groups.Add(new NavigationGroup
                {
                    DisplayText = TextResourceManager.GetResource(TextResourceKeys.ParliamentHistoryParliamentaryDocuments, uiCultureCode),
                    Field = SearchIndex.ParlDossierNumber,
                    SortingPriority = sortingPriority,
                    NavigationItems = parliamentDossierNavigationItems
                });
            }
            return groups;
        }

        /// <summary>
        /// Gets the navigation items.
        /// </summary>
        /// <param name="parliamentDossiers">The parliament dossiers.</param>
        /// <returns>Returns navigation items</returns>
        private static ICollection<NavigationItem> GetNavigationItems(IEnumerable<NavigationItem> parliamentDossiers)
        {
            var navigationItems = new List<NavigationItem>();
            foreach (var parliamentDossier in parliamentDossiers.Distinct())
            {
                navigationItems.Add(new NavigationItem
                {
                    DisplayText = parliamentDossier.DisplayText,
                    Value = parliamentDossier.Value,
                    Count = parliamentDossier.Count,
                    SortingPriority = navigationItems.Count + 1
                });
            }
            return navigationItems;
        }

        #endregion
    }
}
