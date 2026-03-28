using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Web;

namespace LI.WebApi.Models.Version2.Content
{
    /// <summary>
    /// Content request class
    /// </summary>
    /// <seealso cref="IValidatableObject" />
    public class ContentRequest : IValidatableObject
    {
       
        #region Member variables

        /// <summary>
        /// The minimum value of start
        /// </summary>
        private const int MinimumValueOfStart = 0;

        /// <summary>
        /// The minimum value of row
        /// </summary>
        private const int MinimumValueOfRow = 0;

        /// <summary>
        /// The maximum value of row
        /// </summary>
        private const int MaximumValueOfRow = 1000;

        #endregion

        #region Properties

        /// <summary>
        /// Start position. Default value: 0. Value must be greater than or equal to 0.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Rows. Default value: 20. Value must be less than or equal to 1000.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Gets or sets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        public string ToDate { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified object is valid.
        /// </summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>
        /// A collection that holds failed-validation information.
        /// </returns>
        [ExcludeFromCodeCoverage]
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var cultureCode = CultureManager.GetCultureCode(HttpContext.Current.GetOwinContext().Request.GetHeader(Headers.Language));
            if (Start < MinimumValueOfStart)
            {
                yield return new ValidationResult(string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.ContentApiStartPositionWarningMessage, cultureCode), MinimumValueOfStart), new List<string> { nameof(Start) });
            }
            if (Rows < MinimumValueOfRow || Rows > MaximumValueOfRow)
            {
                yield return new ValidationResult(string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.SearchRequestRowsMaximumValueLimit, cultureCode), MaximumValueOfRow), new List<string> { nameof(Rows) });
            }

            var isInvalidDateInput = false;
            var fromDate = DateTime.MinValue;
            var toDate = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(FromDate) || !IsValidUtcDate(FromDate, out fromDate))
            {
                yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.ContentApiInvalidFromDateMessage, cultureCode), new List<string> { nameof(FromDate) });
                isInvalidDateInput = true;
            }
            if (string.IsNullOrWhiteSpace(ToDate) || !IsValidUtcDate(ToDate, out toDate))
            {
                yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.ContentApiInvalidToDateMessage, cultureCode), new List<string> { nameof(ToDate) });
                isInvalidDateInput = true;
            }
            if (!isInvalidDateInput && fromDate != DateTime.MinValue && toDate != DateTime.MinValue && DateTime.Compare(fromDate, toDate) > 0)
            {
                yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.ContentApiDateDifferenceMessage, cultureCode), new List<string> { nameof(FromDate) });
            }
        }

        /// <summary>
        /// Determines whether it is valid UTC date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="parsedFromDate">The parsed from date.</param>
        /// <returns>
        ///   <c>true</c> if it is valid UTC date; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidUtcDate(string date, out DateTime parsedFromDate)
        {
            var allowedUtcDateFormats = new[] { DateFormat.Utc, DateFormat.UtcWithoutMillisecond };
            return DateTime.TryParseExact(date, allowedUtcDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsedFromDate);
        }

        #endregion

    }
}