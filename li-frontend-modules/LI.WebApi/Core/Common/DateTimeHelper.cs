using System;
using System.Globalization;

namespace LI.WebApi.Core.Common
{
    /// <summary>
    /// Date time helper class
    /// </summary>
    public static class DateTimeHelper
    {
        #region Methods

        /// <summary>
        /// Gets the universal time.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns universal time
        /// </returns>
        public static string GetUniversalTime(DateTime date)
        {
            return date.ToUniversalTime().ToString("u", CultureInfo.InvariantCulture);
        }

        #endregion
    }
}