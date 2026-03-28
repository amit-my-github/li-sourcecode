using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Query;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Breadcrumb text generator class
    /// </summary>
    public class BreadcrumbTextGenerator : BusinessBase, IBreadcrumbTextGenerator
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The internal navigation
        /// </summary>
        private string _internalNavigation = string.Empty;

        /// <summary>
        /// The company name
        /// </summary>
        private string _companyName = string.Empty;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BreadcrumbTextGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public BreadcrumbTextGenerator(string subSiteCode, IAppUserRepository appUserRepository)
        {
            Filters = new List<string>();
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the breadcrumb text.
        /// </summary>
        /// <returns>
        /// Returns breadcrumb text
        /// </returns>
        public string GetBreadcrumbText()
        {
            _companyName = string.Empty;
            var text = new StringBuilder();
            if (Filters != null && Filters.Count > 0)
            {
                _internalNavigation = ConfigurationParameter.InternalContentTopLevelNavigationGroupName;
                foreach (var filter in Filters)
                {
                    var breadcrumb = new StringBuilder();
                    if (SolrQueryComment.HasComment(filter))
                    {
                        var result = SolrQueryComment.Extract(filter);
                        if (result != null && result.Comments.Count > 0)
                        {
                            var isNegativeFilter = NavigationUtility.IsNegativeFilter(result.Query);
                            breadcrumb.Append(Format(isNegativeFilter, result.Comments.First()));
                        }
                    }
                    else
                    {
                        var isNegativeFilter = NavigationUtility.IsNegativeFilter(filter);
                        var filterData = NavigationUtility.ParseFilter(isNegativeFilter ? NavigationUtility.RemoveNegativeOperator(filter) : filter);
                        if (filterData != null)
                        {
                            foreach (var value in filterData.Item2)
                            {
                                if (breadcrumb.Length > 0)
                                {
                                    breadcrumb.Append(", ");
                                }
                                breadcrumb.Append(Format(isNegativeFilter, GetFormattedFilterText(filterData.Item1, value)));
                            }
                        }
                    }
                    if (breadcrumb.Length > 0)
                    {
                        if (text.Length > 0)
                        {
                            text.Append(", ");
                        }
                        text.Append(breadcrumb);
                    }
                }
            }
            return text.ToString();
        }

        private static string Format(bool isNegativeFilter, string value)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", isNegativeFilter ? "-" : string.Empty, value);
        }

        /// <summary>
        /// Gets the formatted filter text.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns formatted filter text
        /// </returns>
        private string GetFormattedFilterText(string field, string value)
        {
            string text;
            if (NavigationUtility.IsHierarchicalFacet(field))
            {
                text = GetHierarchicalFacetBreadcrumb(field, value);
            }
            else if (NavigationUtility.IsFieldCollapsingFacet(field))
            {
                text = GetFieldCollapsingFacetBreadcrumb(value);
            }
            else
            {
                text = SetLibraryShopFilterText(value);
            }
            return text;
        }

        /// <summary>
        /// Gets the hierarchical facet breadcrumb.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns hierarchical facet breadcrumb
        /// </returns>
        private string GetHierarchicalFacetBreadcrumb(string field, string value)
        {
            var breadcrumb = new StringBuilder();
            var parts = value.Split('|');
            if (parts.Length > 1)
            {
                for (var i = 1; i < parts.Length; i++)
                {
                    if (breadcrumb.Length > 0)
                    {
                        breadcrumb.Append(" > ");
                    }
                    if (i == 1 && (string.Equals(field, SearchIndex.JurisdictionHf, StringComparison.Ordinal) || string.Equals(field, SearchIndex.JurisdictionHfDutchBelgium, StringComparison.Ordinal) || string.Equals(field, SearchIndex.JurisdictionHfFrenchBelgium, StringComparison.Ordinal)) && parts.Length > 2)
                    {
                        breadcrumb.Append(GetText(parts[i]) + "/" + GetText(parts[i + 1]));
                        i++;
                    }
                    else if (i == 1 && (string.Equals(field, SearchIndex.SourceHf, StringComparison.Ordinal) || string.Equals(field, SearchIndex.SourceHfDutchBelgium, StringComparison.Ordinal) || string.Equals(field, SearchIndex.SourceHfFrenchBelgium, StringComparison.Ordinal)) && parts.Length > 2 && IsInternalNavigation(parts[i]))
                    {
                        breadcrumb.Append(GetText(parts[i + 1]));
                        i++;
                    }
                    else
                    {
                        breadcrumb.Append(GetText(parts[i]));
                    }
                }
            }
            return breadcrumb.ToString();
        }

        private string GetFieldCollapsingFacetBreadcrumb(string value)
        {
            var breadcrumb = new StringBuilder();
            var parts = value.Split('|');
            breadcrumb.Append(parts.Length > 1 ? GetText(parts[parts.Length - 1]) : GetText(value));
            return breadcrumb.ToString();
        }

        /// <summary>
        /// Determines whether the specified value is internal navigation.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        ///   <c>true</c> if the specified value is internal navigation; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInternalNavigation(string value)
        {
            var data = value.Split(new[] { '_' }, StringSplitOptions.None).ToArray();
            return data.Length > 1 && string.Equals(data[1], _internalNavigation, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the text.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>
        /// Returns text
        /// </returns>
        private string GetText(string text)
        {
            var data = text.Split(new[] { '_' }, StringSplitOptions.None).ToArray();
            return NavigationUtility.UnescapeFieldValueSeparator(data.Length > 1 ? GetDisplayName(data[1]) : text);
        }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns display name
        /// </returns>
        private string GetDisplayName(string value)
        {
            if (string.Equals(value, _internalNavigation, StringComparison.OrdinalIgnoreCase) && UserId.HasValue)
            {
                if (string.IsNullOrWhiteSpace(_companyName))
                {
                    _companyName = _appUserRepository.GetCompanyNameByUser(UserId.Value);
                }
                value = _companyName;
            }
            return value;
        }

        /// <summary>
        /// Sets the library shop filter text.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        private string SetLibraryShopFilterText(string value)
        {
            var text = value;
            if (string.Equals(value, DigibiebShopFilterType.PurchasedThroughShop, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPurchased, UiCultureCode);
            }
            else if (string.Equals(value, DigibiebShopFilterType.RecentlyAddedWeeklyBooks, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLastWeek, UiCultureCode);
            }
            else if (string.Equals(value, DigibiebShopFilterType.RecentlyAddedMonthlyBooks, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLastMonth, UiCultureCode);
            }
            else if (string.Equals(value, DigibiebShopFilterType.RecentlyPublishedWeeklyBooks, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLastWeek, UiCultureCode);
            }
            else if (string.Equals(value, DigibiebShopFilterType.RecentlyPublishedMonthlyBooks, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLastMonth, UiCultureCode);
            }
            return text;
        }

        #endregion
    }
}
