using LI.Core.Common.Constants;
using LI.Core.Globalization;
using System;
using System.Collections.Generic;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Culture manager class
    /// </summary>
    public static class CultureManager
    {
        #region Methods

        /// <summary>
        /// Gets the current UI culture code.
        /// </summary>
        /// <returns>
        /// Returns UI culture code
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static string GetCurrentUiCultureCode()
        {
            string cultureCode;
            if(SessionManager.UserId.HasValue && !string.IsNullOrWhiteSpace(SessionManager.CurrentUiCultureCode) && CultureHelper.IsValidCultureCode(SessionManager.CurrentUiCultureCode))
            {
                cultureCode = SessionManager.CurrentUiCultureCode;
            }
            else if(!string.IsNullOrWhiteSpace(CookieManager.CultureCode) && CultureHelper.IsValidCultureCode(CookieManager.CultureCode))
            {
               cultureCode = CookieManager.CultureCode;
            }
            else
            {
                cultureCode = CultureCode.DutchNetherlands;
            }
            return cultureCode;
        }

        /// <summary>
        /// Sets the current UI culture code.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        public static void SetCurrentUiCultureCode(string cultureCode)
        {
            SessionManager.CurrentUiCultureCode = !string.IsNullOrWhiteSpace(cultureCode) && CultureHelper.IsValidCultureCode(cultureCode) ? cultureCode : CultureCode.DutchNetherlands;
        }

        /// <summary>
        /// Gets the name of the current two letter iso language.
        /// </summary>
        /// <returns>Returns two letter ISO language</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static string GetCurrentTwoLetterIsoLanguageName()
        {
            return CultureHelper.GetTwoLetterIsoLanguageName(GetCurrentUiCultureCode());
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="number">The number.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(int number)
        {
            return CultureHelper.FormatNumber(GetCurrentUiCultureCode(), number);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="number">The number.</param>
        /// <param name="numberDecimalDigits">The number decimal digits.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(int number, int? numberDecimalDigits)
        {
            return CultureHelper.FormatNumber(GetCurrentUiCultureCode(), number, numberDecimalDigits);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <returns>Returns culture specific number format</returns>
        public static string FormatNumber(decimal amount)
        {
            return CultureHelper.FormatNumber(GetCurrentUiCultureCode(), amount);
        }

        /// <summary>
        /// Formats the price.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="amount">The amount.</param>
        /// <returns>
        /// Returns culture specific number format
        /// </returns>
        public static string FormatNumber(string cultureCode, decimal amount)
        {
            return CultureHelper.FormatNumber(cultureCode, amount);
        }

        /// <summary>
        /// Formats the number.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <param name="numberDecimalDigits">The number decimal digits.</param>
        /// <returns>
        /// Returns culture specific number format
        /// </returns>
        public static string FormatNumber(decimal amount, int? numberDecimalDigits)
        {
            return CultureHelper.FormatNumber(GetCurrentUiCultureCode(), amount, numberDecimalDigits);
        }

        /// <summary>
        /// Gets the short date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific short date
        /// </returns>
        public static string GetShortDate(DateTime date)
        {
            return CultureHelper.GetShortDate(GetCurrentUiCultureCode(), date);
        }

        /// <summary>
        /// Gets the short date time.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific short date time
        /// </returns>
        public static string GetShortDateTime(DateTime date)
        {
            return CultureHelper.GetShortDateTime(GetCurrentUiCultureCode(), date);
        }

        /// <summary>
        /// Gets the long date time.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns culture specific long date time
        /// </returns>
        public static string GetLongDateTime(DateTime date)
        {
            return CultureHelper.GetLongDateTime(GetCurrentUiCultureCode(), date);
        }

        /// <summary>
        /// Gets the abbreviated day names.
        /// </summary>
        /// <returns>
        /// Returns abbreviated day names
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<string> GetAbbreviatedDayNames()
        {
            return CultureHelper.GetAbbreviatedDayNames(GetCurrentUiCultureCode());
        }

        /// <summary>
        /// Gets the currency symbol.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Return currency symbol
        /// </returns>
        public static string GetCurrencySymbol(string cultureCode)
        {
            return CultureHelper.GetCurrencySymbol(cultureCode);
        }

        #endregion
    }
}