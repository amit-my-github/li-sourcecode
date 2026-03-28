using LI.Core.Common.Constants;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete category provider class
    /// </summary>
    public static class AutoCompleteCategoryProvider
    {
        #region Member variables

        /// <summary>
        /// Gets the available categories.
        /// </summary>
        /// <value>
        /// The available categories.
        /// </value>
        private static ICollection<string> AvailableCategories => new List<string>
        {
            AutoCompleteCategory.Law,
            AutoCompleteCategory.Author,
            AutoCompleteCategory.LawArticle,
            AutoCompleteCategory.SourceTitle,
            AutoCompleteCategory.Authority,
            AutoCompleteCategory.Publication,
            AutoCompleteCategory.DocumentType,
            AutoCompleteCategory.Thesaurus,
            AutoCompleteCategory.RecentSearches,
            AutoCompleteCategory.InView
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the category text.
        /// </summary>
        /// <param name="categoryCode">The category code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns category text based on the culture code
        /// </returns>
        public static string GetCategoryText(string categoryCode, string uiCultureCode)
        {
            var categoryText = categoryCode;
            if (!string.IsNullOrWhiteSpace(categoryCode) && !string.IsNullOrWhiteSpace(uiCultureCode) && AvailableCategories.Contains(categoryCode))
            {
                categoryText = TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "TextSearch_AutoComplete_Group_{0}", categoryCode), uiCultureCode);
            }
            return categoryText;
        }

        #endregion
    }
}
