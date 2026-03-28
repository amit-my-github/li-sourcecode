using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Website tour category text provider class.
    /// </summary>
    public static class WebsiteTourCategoryTextProvider
    {
        #region Properties

        /// <summary>
        /// Gets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        private static Dictionary<string, string> Category => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {WebsiteTourCategory.General, TextResources.WebsiteTourCategoryGeneral},
            {WebsiteTourCategory.Search, TextResources.WebsiteTourCategorySearch},
            {WebsiteTourCategory.Alerts, TextResources.WebsiteTourCategoryAlerts},
            {WebsiteTourCategory.Dossiers, TextResources.WebsiteTourCategoryDossiers},
            {WebsiteTourCategory.Sources, TextResources.WebsiteTourCategorySources}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the category.
        /// </summary>
        /// <param name="categoryCode">The category code.</param>
        /// <returns>
        /// Returns category.
        /// </returns>
        public static string GetCategory(string categoryCode)
        {
            return Category.ContainsKey(categoryCode) ? Category[categoryCode] : categoryCode;
        }

        #endregion

    }
}