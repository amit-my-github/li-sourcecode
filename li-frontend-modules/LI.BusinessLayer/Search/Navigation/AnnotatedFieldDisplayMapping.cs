using LI.Resources.Localization;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Annotated field display mapping class
    /// </summary>
    public static class AnnotatedFieldDisplayMapping
    {
        #region Methods

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns mapped value
        /// </returns>
        public static string GetMapping(string value, string uiCultureCode)
        {
            var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"true", TextResourceManager.GetResource(TextResourceKeys.Annotated, uiCultureCode)},
                {"false", TextResourceManager.GetResource(TextResourceKeys.NotAnnotated, uiCultureCode)}
            };
            return !string.IsNullOrWhiteSpace(value) && mapping.ContainsKey(value) ? mapping[value] : value;
        }

        #endregion
    }
}
