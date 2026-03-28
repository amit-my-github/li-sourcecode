using LI.Core.Common.Constants;
using LI.Core.Globalization;

namespace LI.WebApi.Core.Common
{
    /// <summary>
    /// Culture manager class
    /// </summary>
    public static class CultureManager
    {
        #region Methods

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns culture code
        /// </returns>
        public static string GetCultureCode(string cultureCode)
        {
            return !string.IsNullOrWhiteSpace(cultureCode) && CultureHelper.IsValidCultureCode(cultureCode) ? cultureCode : CultureCode.DutchNetherlands;
        }

        #endregion
    }
}