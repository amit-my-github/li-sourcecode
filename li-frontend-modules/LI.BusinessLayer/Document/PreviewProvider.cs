using LI.BusinessLayer.Search;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Preview provider class
    /// </summary>
    public class PreviewProvider : BusinessBase, IPreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The preview generator
        /// </summary>
        private readonly IPreviewGenerator _previewGenerator;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The highlighting data provider
        /// </summary>
        private readonly IHighlightingDataProvider _highlightingDataProvider;

        /// <summary>
        /// The meta fields
        /// </summary>
        private ICollection<KeyValuePair<string, string>> _metaFields;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PreviewProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="previewGenerator">The preview generator.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="highlightingDataProvider">The highlighting data provider.</param>
        public PreviewProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IPreviewGenerator previewGenerator, IAppUserRepository appUserRepository, IHighlightingDataProvider highlightingDataProvider)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _previewGenerator = previewGenerator;
            _appUserRepository = appUserRepository;
            _highlightingDataProvider = highlightingDataProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _previewGenerator.SubSiteCode = subSiteCode;
            _highlightingDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _previewGenerator.UiCultureCode = uiCultureCode;
            _highlightingDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns preview data
        /// </returns>
        public PreviewResponse GetPreview(PreviewRequest request)
        {
            PreviewResponse response = null;
            if (request != null)
            {

                var userData = _appUserRepository.GetBasicInformation(request.UserId);
                _solrIndexSearcher.FilterQueries.Clear();
                _solrIndexSearcher.Start = 0;
                _solrIndexSearcher.Rows = 1;
                _solrIndexSearcher.Query = new SolrFieldQuery(SearchIndex.Id, request.DocumentId);
                _metaFields = request.IsGroupDocumentCall ? GetMetaFieldsForGroup(UiCultureCode) : GetMetaFields(UiCultureCode);
                _solrIndexSearcher.Fields.Clear();
                _solrIndexSearcher.Fields.AddRange(GetFields());
                var result = _solrIndexSearcher.Execute();
                if (result.NumberFound > 0 && result.Documents.HasItem())
                {
                    _previewGenerator.CompanyId = userData.CompID;
                    response = GetPreview(result, request);
                    SetSnippets(request, response, userData.CompID);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the meta fields.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns meta fields.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<KeyValuePair<string, string>> GetMetaFields(string uiCultureCode)
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(SearchIndex.Authors, PreviewMetadataKey.Authors),
                new KeyValuePair<string, string>(LanguageField.GetJurisdictionHfField(uiCultureCode), PreviewMetadataKey.JurisdictionHf),
                new KeyValuePair<string, string>(LanguageField.GetSourceHfField(uiCultureCode), PreviewMetadataKey.SourceHf),
                new KeyValuePair<string, string>(SearchIndex.PublicationNumber, PreviewMetadataKey.PublicationNumber),
                new KeyValuePair<string, string>(SearchIndex.CaseNumber, PreviewMetadataKey.CaseNumber),
                new KeyValuePair<string, string>(SearchIndex.Annotated, PreviewMetadataKey.Annotated),
                new KeyValuePair<string, string>(LanguageField.GetLawAreaField(uiCultureCode), PreviewMetadataKey.LawArea),
                new KeyValuePair<string, string>(LanguageField.GetTopicField(uiCultureCode), PreviewMetadataKey.Topic),
                new KeyValuePair<string, string>(LanguageField.GetIssuingInstitutionHfField(uiCultureCode), PreviewMetadataKey.IssuingInstitutionHf),
                new KeyValuePair<string, string>(SearchIndex.DateEnactment, PreviewMetadataKey.EnactmentDate),
                new KeyValuePair<string, string>(SearchIndex.DatePublication, PreviewMetadataKey.PublicationDate),
                new KeyValuePair<string, string>(SearchIndex.DateCommencement, PreviewMetadataKey.CommencementDate),
                new KeyValuePair<string, string>(SearchIndex.DateWithdrawal, PreviewMetadataKey.WithdrawalDate),
                new KeyValuePair<string, string>(SearchIndex.DateAdd, PreviewMetadataKey.DateAdded),
                new KeyValuePair<string, string>(LanguageField.GetStatusField(uiCultureCode), PreviewMetadataKey.Status),
                new KeyValuePair<string, string>(SearchIndex.SearchNumbers, PreviewMetadataKey.SearchNumbers)
            };
        }

        /// <summary>
        /// Gets the meta fields for group.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns meta fields for group.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static ICollection<KeyValuePair<string, string>> GetMetaFieldsForGroup(string uiCultureCode)
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(LanguageField.GetJurisdictionHfField(uiCultureCode), PreviewMetadataKey.JurisdictionHf),
                new KeyValuePair<string, string>(SearchIndex.PublicationNumber, PreviewMetadataKey.PublicationNumber),
                new KeyValuePair<string, string>(SearchIndex.CaseNumber, PreviewMetadataKey.CaseNumber),
                new KeyValuePair<string, string>(LanguageField.GetLawAreaField(uiCultureCode), PreviewMetadataKey.LawArea),
                new KeyValuePair<string, string>(LanguageField.GetTopicField(uiCultureCode), PreviewMetadataKey.Topic),
                new KeyValuePair<string, string>(LanguageField.GetIssuingInstitutionHfField(uiCultureCode), PreviewMetadataKey.IssuingInstitutionHf),
                new KeyValuePair<string, string>(SearchIndex.DateEnactment, PreviewMetadataKey.EnactmentDate),
                new KeyValuePair<string, string>(SearchIndex.DatePublication, PreviewMetadataKey.PublicationDate),
                new KeyValuePair<string, string>(SearchIndex.DateCommencement, PreviewMetadataKey.CommencementDate),
                new KeyValuePair<string, string>(SearchIndex.DateWithdrawal, PreviewMetadataKey.WithdrawalDate),
                new KeyValuePair<string, string>(SearchIndex.DateAdd, PreviewMetadataKey.DateAdded)
            };
        }

        /// <summary>
        /// Sets the snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetSnippets(PreviewRequest request, PreviewResponse response, int companyId)
        {
            if (request.ShowSnippet)
            {
                _highlightingDataProvider.DocumentIds = !string.IsNullOrWhiteSpace(request.DocumentIdForSnippet) ? new List<string> { request.DocumentIdForSnippet } : new List<string> { request.DocumentId };
                _highlightingDataProvider.SearchText = request.SearchText;
                _highlightingDataProvider.UserId = request.UserId;
                _highlightingDataProvider.CompanyId = companyId;
                _highlightingDataProvider.BooleanWildcardSearch = request.IsBooleanWildcardSearch;
                _highlightingDataProvider.ExcludedFilters.AddRange(request.ExcludedFilters);
                var snippets = _highlightingDataProvider.GetSnippets();
                response.Snippets.Clear();
                if (snippets != null && snippets.Count > 0 && snippets.ElementAt(0).Snippets.Count > 0)
                {
                    response.Snippets.AddRange(snippets.ElementAt(0).Snippets);
                }
            }
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns preview data
        /// </returns>
        private PreviewResponse GetPreview(SolrResult result, PreviewRequest request)
        {
            _previewGenerator.MetaFields.Clear();
            _previewGenerator.MetaFields.AddRange(_metaFields);
            _previewGenerator.DocumentId = request.DocumentId;
            _previewGenerator.UserId = request.UserId;
            _previewGenerator.DossierId = request.DossierId;
            _previewGenerator.SearchType = request.SearchType;
            _previewGenerator.IsGroupDocumentCall = request.IsGroupDocumentCall;
            _previewGenerator.DocumentGroupType = request.DocumentGroupType;
            return _previewGenerator.Generate(result.Documents[0]);
        }

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <returns>
        /// Returns fields
        /// </returns>
        private ICollection<string> GetFields()
        {
            var fields = new List<string> { SearchIndex.Id, LanguageField.GetTitleTextField(UiCultureCode), LanguageField.GetSummaryTextField(UiCultureCode), SearchIndex.SearchNumber, SearchIndex.PublicationNumber, SearchIndex.CaseNumber, SearchIndex.Source, SearchIndex.LawId, SearchIndex.ParlDossierNumber, SearchIndex.LawDocumentType, SearchIndex.DocumentVisibility, LanguageField.GetJurisdictionHfField(UiCultureCode), SearchIndex.Publisher, SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SpecialFeatures, SearchIndex.DatePublication };
            if (_metaFields.HasItem())
            {
                foreach (var metaField in _metaFields.Where(metaField => !fields.Contains(metaField.Key)))
                {
                    fields.Add(metaField.Key);
                }
            }
            return fields;
        }

        #endregion

    }
}