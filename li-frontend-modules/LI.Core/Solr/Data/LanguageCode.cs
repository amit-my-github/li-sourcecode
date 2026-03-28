using LI.Core.Common.Constants;
using System.Collections.Generic;

namespace LI.Core.Solr.Data
{
    /// <summary>
    /// Language code class
    /// </summary>
    public static class LanguageCode
    {
        #region Member variables

        /// <summary>
        /// The dutch netherlands
        /// </summary>
        public const string DutchNetherlands = "NL_NL";

        /// <summary>
        /// The english united states
        /// </summary>
        public const string EnglishUnitedStates = "EN_US";

        /// <summary>
        /// The french belgium
        /// </summary>
        public const string FrenchBelgium = "FR_BE";

        /// <summary>
        /// The dutch belgium
        /// </summary>
        public const string DutchBelgium = "NL_BE";

        /// <summary>
        /// The mapping
        /// </summary>
        private static readonly Dictionary<string, string> Mapping = new Dictionary<string, string>
        {
            {DutchNetherlands, CultureCode.DutchNetherlands},
            {EnglishUnitedStates, CultureCode.EnglishUnitedStates},
            {DutchBelgium, CultureCode.DutchBelgium},
            {FrenchBelgium, CultureCode.FrenchBelgium}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <param name="languageCode">The language code.</param>
        /// <returns>
        /// Returns culture code.
        /// </returns>
        public static string GetCultureCode(string languageCode)
        {
            return Mapping.ContainsKey(languageCode) ? Mapping[languageCode] : null;
        }

        #endregion
    }
}
