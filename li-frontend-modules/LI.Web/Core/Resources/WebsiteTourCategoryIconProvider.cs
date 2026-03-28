using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Website tour category icon provider class.
    /// </summary>
    public static class WebsiteTourCategoryIconProvider
    {
        #region Properties

        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <value>
        /// The icon.
        /// </value>
        private static Dictionary<string, string> TourMainCategoryIcons => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {WebsiteTourCategory.General, "ic-round-info"},
            {WebsiteTourCategory.Search, "ic-search"},
            {WebsiteTourCategory.Alerts, "ic-bell"},
            {WebsiteTourCategory.Dossiers, "ic-folder"},
            {WebsiteTourCategory.Sources, "ic-book-open"}
        };

        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <value>
        /// The icon.
        /// </value>
        private static Dictionary<string, string> TourSubCategoryIcons => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {WebsiteTourCode.MainPage, "ic-round-info"},
            {WebsiteTourCode.TourOverview, "ic-round-info"},
            {WebsiteTourCode.PersonalHomepage, "ic-home"},
            {WebsiteTourCode.Search, "ic-search"},
            {WebsiteTourCode.AdvancedSearch, "ic-advance-search"},
            {WebsiteTourCode.Sources, "ic-book-open"},
            {WebsiteTourCode.AlertPage, "ic-bell"},
            {WebsiteTourCode.Dossiers, "ic-folder"},
            {WebsiteTourCode.Newsletters, "ic-mail"},
            {WebsiteTourCode.InfoPanel, "ic-question"},
            {WebsiteTourCode.AcademicBookshopBasic, "ic-cart-empty"},
            {WebsiteTourCode.AcademicBookshop, "ic-cart-empty"},
            {WebsiteTourCode.JustiBot, "ic-ai-search-beta"}
        };

        #endregion

        #region Methods
        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <param name="mainCategory">The main category.</param>
        /// <returns>
        /// Returns icon.
        /// </returns>
        public static string GetIconByMainCategory(string mainCategory)
        {
            return TourMainCategoryIcons.ContainsKey(mainCategory) ? TourMainCategoryIcons[mainCategory] : mainCategory;
        }

        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns icon.
        /// </returns>
        public static string GetIconByCode(string code)
        {
            return TourSubCategoryIcons.ContainsKey(code) ? TourSubCategoryIcons[code] : code;
        }

        #endregion
    }
}