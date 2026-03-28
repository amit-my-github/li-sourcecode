using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Search field class
    /// </summary>
    public static class SearchField
    {
        #region Methods

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns fields
        /// </returns>
        public static ICollection<string> GetFields(string uiCultureCode)
        {
            return new List<string>
            {
                SearchIndex.Score,
                SearchIndex.TopResult,
                SearchIndex.Id,
                LanguageField.GetTitleTextField(uiCultureCode),
                LanguageField.GetPrimaryTitleField(uiCultureCode),
                LanguageField.GetSecondaryTitleField(uiCultureCode),
                SearchIndex.Url,
                LanguageField.GetJurisdictionHfField(uiCultureCode),
                SearchIndex.IssuingInstitution,
                SearchIndex.ParlDossierNumber,
                SearchIndex.DateEnactment,
                SearchIndex.DatePublication,
                SearchIndex.PublicationNumber,
                SearchIndex.SearchNumber,
                SearchIndex.SearchNumbers,
                SearchIndex.SpecialFeatures,
                SearchIndex.CaseNumber,
                SearchIndex.Annotated,
                SearchIndex.LawId,
                SearchIndex.Authors,
                SearchIndex.Source,
                SearchIndex.Publisher,
                LanguageField.GetSummaryTextField(uiCultureCode),
                SearchIndex.LawDocumentType,
                SearchIndex.DateWithdrawal,
                SearchIndex.DocumentVisibility,
                SearchIndex.IssueNumber,
                LanguageField.GetLawAreaField(uiCultureCode),
                SearchIndex.DateAdd,
                SearchIndex.Search2Fc,
                SearchIndex.SourceId,
                SearchIndex.IsbnIssn,
                SearchIndex.BookPrice,
                SearchIndex.Topic
            };
        }

        #endregion
    }
}
