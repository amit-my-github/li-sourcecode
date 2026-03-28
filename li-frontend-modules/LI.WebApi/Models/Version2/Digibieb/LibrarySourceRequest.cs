using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Web;

namespace LI.WebApi.Models.Version2.Digibieb
{
    /// <summary>
    /// Library source request
    /// </summary>
    public class LibrarySourceRequest : IValidatableObject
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
        private const int MaximumValueOfRow = 40;

        #endregion

        #region Properties

        /// <summary>
        /// Start position. Default value: 0. The value must be greater than or equal to 0 and less than or equal to 10000.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Rows. Default value: 20. The value must be less than or equal to 40.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string Q { get; set; }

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
                yield return new ValidationResult(string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.LibrarySourceRequestStartLimit, cultureCode), MinimumValueOfStart), new List<string> { nameof(Start) });
            }
            if (Rows < MinimumValueOfRow || Rows > MaximumValueOfRow)
            {
                yield return new ValidationResult(string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.LibrarySourceRequestRowsMaximumValueLimit, cultureCode), MaximumValueOfRow), new List<string> { nameof(Rows) });
            }
        }

        #endregion
    }
}