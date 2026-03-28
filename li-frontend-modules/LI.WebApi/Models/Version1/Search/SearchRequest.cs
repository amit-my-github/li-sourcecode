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

namespace LI.WebApi.Models.Version1.Search
{
    /// <summary>
    /// Search request
    /// </summary>
    public class SearchRequest : IValidatableObject
    {
        #region Member variables

        /// <summary>
        /// The minimum value of start
        /// </summary>
        private const int MinimumValueOfStart = 0;

        /// <summary>
        /// The maximum value of start
        /// </summary>
        private const int MaximumValueOfStart = 10000;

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
        /// Start position. Default value: 0. Value must be greater than or equal to 0 and less than or equal to 10000.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Rows. Default value: 20. Value must be less than or equal to 40.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Sort by. Default value: RELEVANCE_DESC. Sorting types are: RELEVANCE_DESC, PUBLICATION_DATE_DESC, ENACTMENT_DATE_DESC, PUBLICATION_DATE_ASC
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string Q { get; set; }

        /// <summary>
        /// Navigation filters. Multiple fq querystrings are allowed.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Fq { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show special feature.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show special feature; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSpecialFeature { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the special feature.
        /// </summary>
        /// <value>
        /// The special feature.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sf")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sf")]
        public string Sf { get; set; }
        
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
            if (Start < MinimumValueOfStart || Start > MaximumValueOfStart)
            {
                yield return new ValidationResult( string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.SearchRequestStartLimit, cultureCode), MinimumValueOfStart, MaximumValueOfStart), new List<string>{nameof(Start)});
            }
            if (Rows < MinimumValueOfRow || Rows > MaximumValueOfRow)
            {
                yield return new ValidationResult(string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.SearchRequestRowsMaximumValueLimit, cultureCode), MaximumValueOfRow), new List<string> {nameof(Rows)});
            }
            if (!string.IsNullOrWhiteSpace(Sort) && !(Sort.Equals(TextSearchSortOrder.RelevanceDesc, StringComparison.Ordinal) || Sort.Equals(TextSearchSortOrder.PublicationDateDesc, StringComparison.Ordinal) || Sort.Equals(TextSearchSortOrder.EnactmentDateDesc, StringComparison.Ordinal) || Sort.Equals(TextSearchSortOrder.PublicationDateAsc, StringComparison.Ordinal)))
            {
                yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.SearchRequestInvalidSortBy, cultureCode), new List<string> {nameof(Sort)});
            }

            if (string.IsNullOrWhiteSpace(Q) && string.IsNullOrWhiteSpace(Sf) && string.IsNullOrWhiteSpace(DocumentId))
            {
                yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.TextSearchBlankSearchText, cultureCode), new List<string> {nameof(Q)});
            }
            else if (string.IsNullOrWhiteSpace(Q) && (string.IsNullOrWhiteSpace(Sf) || string.IsNullOrWhiteSpace(DocumentId)))
            {
                if (string.IsNullOrWhiteSpace(Sf))
                {
                    yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureSearchMissingKeyMessage, cultureCode), new List<string> { nameof(Sf) });
                }
                else if (string.IsNullOrWhiteSpace(DocumentId))
                {
                    yield return new ValidationResult(TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureSearchMissingDocumentIdentifierMessage, cultureCode), new List<string> { nameof(DocumentId) });
                }
            }
        }

        #endregion

    }
}