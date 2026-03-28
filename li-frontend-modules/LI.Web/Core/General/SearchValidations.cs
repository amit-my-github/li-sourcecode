using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Search;
using LI.Web.Core.Resources;
using LI.Web.ViewModel.Search;
using System;
using System.Globalization;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Search validations class
    /// </summary>
    public static class SearchValidations
    {
        #region Methods

        /// <summary>
        /// Validates the date.
        /// </summary>
        /// <param name="dateValue">The date value.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public static bool ValidateDate(string dateValue)
        {
            return DateTime.TryParseExact(dateValue, DateFormat.InputDateFormat, null, DateTimeStyles.None, out _);
        }

        /// <summary>
        /// Determines whether the specified message has any validation message
        /// </summary>
        /// <param name="validationMessage">The validation message.</param>
        /// <returns>true if any validation exist otherwise false</returns>
        private static bool NoValidationMessageExist(string validationMessage)
        {
            return string.IsNullOrWhiteSpace(validationMessage);
        }

        /// <summary>
        /// Validates the search text for boolean/wildcard search.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns validation message if search text is found invalid, else returns empty string
        /// </returns>
        public static string ValidateBooleanWildcardSearchText(string searchText)
        {
            var validationResult = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText(searchText, false);
            var validationMessage = string.Empty;
            switch (validationResult)
            {
                case SearchTextValidationStatus.IncorrectSyntax:
                    validationMessage = TextResources.SearchResultBooleanWildcardIncorrectSyntax;
                    break;
                case SearchTextValidationStatus.InvalidNotText:
                    validationMessage = TextResources.SearchResultBooleanWildcardInvalidNotText;
                    break;
                case SearchTextValidationStatus.IncorrectBooleanOperator:
                    validationMessage = TextResources.SearchResultBooleanWildcardInvalidOperator;
                    break;
                case SearchTextValidationStatus.InvalidWordCluster:
                    validationMessage = TextResources.SearchResultBooleanWildcardInvalidMultipleWildcard;
                    break;
                case SearchTextValidationStatus.InvalidPhraseWordCluster:
                    validationMessage = TextResources.SearchResultBooleanWildcardInvalidPhraseText;
                    break;
            }
            return validationMessage;
        }

        /// <summary>
        /// Validates the comprehensive search request date.
        /// </summary>
        /// <param name="dateField">The date field.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns validation message for invalid data
        /// </returns>
        public static string ValidateComprehensiveSearchDate(string dateField, string startDate, string endDate)
        {
            var validationMessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(dateField))
            {
                if (string.IsNullOrWhiteSpace(startDate) && string.IsNullOrWhiteSpace(endDate))
                {
                    validationMessage = TextResources.ComprehensiveSearchDateFilterRequired;
                }
                else if (!string.IsNullOrWhiteSpace(startDate) && !ValidateDate(startDate))
                {
                    validationMessage = TextResources.IncorrectDateErrorMessage;
                }
                else if (!string.IsNullOrWhiteSpace(endDate) && !ValidateDate(endDate))
                {
                    validationMessage = TextResources.IncorrectDateErrorMessage;
                }
                else if (!string.IsNullOrWhiteSpace(startDate) && !string.IsNullOrWhiteSpace(endDate) && DateTime.ParseExact(endDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).Date < DateTime.ParseExact(startDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).Date)
                {
                    validationMessage = TextResources.ComprehensiveSearchInvalidDateSelection;
                }
            }
            return validationMessage;
        }

        /// <summary>
        /// Validates the comprehensive search request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns validation message
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
        public static string ValidateComprehensiveSearchRequest(ComprehensiveSearchViewModel request)
        {
            var validationMessage = string.Empty;
            if (request != null)
            {
                if (!string.IsNullOrWhiteSpace(request.TitleSearchText))
                {
                    validationMessage = request.IsBooleanWildcardSearch ? ValidateBooleanWildcardSearchText(request.TitleSearchText) : ValidateTitleSearchText(request.TitleSearchText);
                }
                if (NoValidationMessageExist(validationMessage) && !string.IsNullOrWhiteSpace(request.AuthorSearchText) && request.AuthorSearchText.Length <= 1)
                {
                    validationMessage = TextResources.ComprehensiveSearchInvalidAuthorText;
                }
                if (NoValidationMessageExist(validationMessage))
                {
                    validationMessage = ValidateComprehensiveSearchDate(request.DateFilterField, request.DateFilterStartValue, request.DateFilterEndValue);
                }
                if (NoValidationMessageExist(validationMessage) && request.IsBooleanWildcardSearch && !string.IsNullOrWhiteSpace(request.SearchText))
                {
                    validationMessage = ValidateBooleanWildcardSearchText(request.SearchText);
                }
            }
            return validationMessage;
        }
        
        /// <summary>
        /// Validates the title search text. 
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return string with proper validation message</returns>
        public static string ValidateTitleSearchText(string searchText)
        {
            var validationMessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var validationResult = SearchTextValidator.ValidateTitleSearchText(searchText);
                switch (validationResult)
                {
                    case SearchTextValidationStatus.Success:
                        break;
                    case SearchTextValidationStatus.BlankPhrasesInTitleText:
                        validationMessage = TextResources.ComprehensiveSearchBlankPhrasesInTitleText;
                        break;
                    case SearchTextValidationStatus.InvalidClusterInTitleText:
                        validationMessage = TextResources.ComprehensiveSearchInvalidClusterInTitleText;
                        break;
                    case SearchTextValidationStatus.NotTextInTitleText:
                        validationMessage = TextResources.ComprehensiveSearchNotTextInTitleText;
                        break;
                }
            }
            return validationMessage;
        }

        #endregion
    }
}