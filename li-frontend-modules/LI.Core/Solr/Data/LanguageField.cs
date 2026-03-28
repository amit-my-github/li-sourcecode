using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Solr.Data
{
    /// <summary>
    /// Language field class
    /// </summary>
    public static class LanguageField
    {
        #region Member variables

        /// <summary>
        /// The field mapping
        /// </summary>
        private static readonly ICollection<LanguageFieldData> FieldMapping = new List<LanguageFieldData>
        {
            new LanguageFieldData {BaseField = SearchIndex.PrimaryTitle, Field = SearchIndex.PrimaryTitleDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.PrimaryTitle, Field = SearchIndex.PrimaryTitleFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SecondaryTitle, Field = SearchIndex.SecondaryTitleDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SecondaryTitle, Field = SearchIndex.SecondaryTitleFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.TitleText, Field = SearchIndex.TitleTextDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.TitleText, Field = SearchIndex.TitleTextFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SummaryText, Field = SearchIndex.SummaryTextDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SummaryText, Field = SearchIndex.SummaryTextFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.LowercaseTitle, Field = SearchIndex.LowercaseTitleDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.LowercaseTitle, Field = SearchIndex.LowercaseTitleFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Status, Field = SearchIndex.StatusDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Status, Field = SearchIndex.StatusFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SourceHf, Field = SearchIndex.SourceHfDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.SourceHf, Field = SearchIndex.SourceHfFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.JurisdictionHf, Field = SearchIndex.JurisdictionHfDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.JurisdictionHf, Field = SearchIndex.JurisdictionHfFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.IssuingInstitutionHf, Field = SearchIndex.IssuingInstitutionHfDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.IssuingInstitutionHf, Field = SearchIndex.IssuingInstitutionHfFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.CategoriesHf, Field = SearchIndex.CategoriesHfDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.CategoriesHf, Field = SearchIndex.CategoriesHfFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.LawArea, Field = SearchIndex.LawAreaDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.LawArea, Field = SearchIndex.LawAreaFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Keyword, Field = SearchIndex.KeywordDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Keyword, Field = SearchIndex.KeywordFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Text2, Field = SearchIndex.Text2DutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Text2, Field = SearchIndex.Text2FrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.DocumentTypes, Field = SearchIndex.DocumentTypesDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.DocumentTypes, Field = SearchIndex.DocumentTypesFrenchBelgium, CultureCode = CultureCode.FrenchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Topic, Field = SearchIndex.TopicDutchBelgium, CultureCode = CultureCode.DutchBelgium},
            new LanguageFieldData {BaseField = SearchIndex.Topic, Field = SearchIndex.TopicFrenchBelgium, CultureCode = CultureCode.FrenchBelgium}
        };

        #endregion

        #region Methods

        /// <summary>
        /// Gets the primary title field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns primary title field
        /// </returns>
        public static string GetPrimaryTitleField(string uiCultureCode)
        {
            return GetField(SearchIndex.PrimaryTitle, uiCultureCode);
        }

        /// <summary>
        /// Gets the secondary title field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns secondary title field.
        /// </returns>
        public static string GetSecondaryTitleField(string uiCultureCode)
        {
            return GetField(SearchIndex.SecondaryTitle, uiCultureCode);
        }

        /// <summary>
        /// Gets the title text field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns title text field
        /// </returns>
        public static string GetTitleTextField(string uiCultureCode)
        {
            return GetField(SearchIndex.TitleText, uiCultureCode);
        }

        /// <summary>
        /// Gets the summary text field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns summary text field
        /// </returns>
        public static string GetSummaryTextField(string uiCultureCode)
        {
            return GetField(SearchIndex.SummaryText, uiCultureCode);
        }

        /// <summary>
        /// Gets the lowercase title field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns lowercase title field.
        /// </returns>
        public static string GetLowercaseTitleField(string uiCultureCode)
        {
            return GetField(SearchIndex.LowercaseTitle, uiCultureCode);
        }

        /// <summary>
        /// Gets the status field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns status field.
        /// </returns>
        public static string GetStatusField(string uiCultureCode)
        {
            return GetField(SearchIndex.Status, uiCultureCode);
        }

        /// <summary>
        /// Gets the source hf field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns source hf field.
        /// </returns>
        public static string GetSourceHfField(string uiCultureCode)
        {
            return GetField(SearchIndex.SourceHf, uiCultureCode);
        }

        /// <summary>
        /// Gets the jurisdiction hf field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns jurisdiction hf field.
        /// </returns>
        public static string GetJurisdictionHfField(string uiCultureCode)
        {
            return GetField(SearchIndex.JurisdictionHf, uiCultureCode);
        }

        /// <summary>
        /// Gets the issuing institution hf field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns issuing institution hf field.
        /// </returns>
        public static string GetIssuingInstitutionHfField(string uiCultureCode)
        {
            return GetField(SearchIndex.IssuingInstitutionHf, uiCultureCode);
        }

        /// <summary>
        /// Gets the categories hf field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns categories hf field.
        /// </returns>
        public static string GetCategoriesHfField(string uiCultureCode)
        {
            return GetField(SearchIndex.CategoriesHf, uiCultureCode);
        }

        /// <summary>
        /// Gets the law area field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns law area field.
        /// </returns>
        public static string GetLawAreaField(string uiCultureCode)
        {
            return GetField(SearchIndex.LawArea, uiCultureCode);
        }

        /// <summary>
        /// Gets the text2 field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns text2 field.
        /// </returns>
        public static string GetText2Field(string uiCultureCode)
        {
            return GetField(SearchIndex.Text2, uiCultureCode);
        }

        /// <summary>
        /// Gets the document types field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns document types field.
        /// </returns>
        public static string GetDocumentTypesField(string uiCultureCode)
        {
            return GetField(SearchIndex.DocumentTypes, uiCultureCode);
        }

        /// <summary>
        /// Gets the topic field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns topic field.
        /// </returns>
        public static string GetTopicField(string uiCultureCode)
        {
            return GetField(SearchIndex.Topic, uiCultureCode);
        }

        /// <summary>
        /// Gets the keyword field.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns keyword field.
        /// </returns>
        public static string GetKeywordField(string uiCultureCode)
        {
            return GetField(SearchIndex.Keyword, uiCultureCode);
        }

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <returns>
        /// Returns fields
        /// </returns>
        public static ICollection<string> GetFields(string field)
        {
            var fields = new List<string> {field};
            fields.AddRange(FieldMapping.Where(x => string.Equals(x.BaseField, field, StringComparison.OrdinalIgnoreCase)).Select(x => x.Field).ToList());
            return fields.Distinct().ToList();
        }
        
        /// <summary>
        /// Gets the field.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns field
        /// </returns>
        public static string GetField(string field, string uiCultureCode)
        {
            var result = FieldMapping.FirstOrDefault(x => string.Equals(x.BaseField, field, StringComparison.OrdinalIgnoreCase) && string.Equals(x.CultureCode, uiCultureCode, StringComparison.OrdinalIgnoreCase));
            return result != null ? result.Field : field;
        }

        #endregion
    }
}
