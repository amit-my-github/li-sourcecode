using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source preview provider class
    /// </summary>
    public class SourcePreviewProvider : BusinessBase, ISourcePreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The preview parser
        /// </summary>
        private readonly IPreviewParser _previewParser;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The highlighting data provider
        /// </summary>
        private readonly IHighlightingDataProvider _highlightingDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourcePreviewProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="previewParser">The preview parser.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="highlightingDataProvider">The highlighting data provider.</param>
        public SourcePreviewProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IPreviewParser previewParser, IFallbackStatusProvider fallbackStatusProvider, IAccessCodeFilterProvider accessCodeFilterProvider, IAppUserRepository appUserRepository, IHighlightingDataProvider highlightingDataProvider)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _previewParser = previewParser;
            _fallbackStatusProvider = fallbackStatusProvider;
            _accessCodeFilterProvider = accessCodeFilterProvider;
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
            _previewParser.SubSiteCode = subSiteCode;
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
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
            _previewParser.UiCultureCode = uiCultureCode;
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _highlightingDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the preview details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source preview details.
        /// </returns>
        public SourcePreviewResponse GetPreviewDetails(SourcePreviewRequest request)
        {
            SourcePreviewResponse response = null;
            if (request != null && !string.IsNullOrWhiteSpace(request.DisplayCode) && request.UserId > 0)
            {
                _solrIndexSearcher.FilterQueries.Clear();
                var companyId = _appUserRepository.GetCompanyId(request.UserId) ?? 0;
                if (companyId > 0)
                {
                    var accessCodeFilter = request.DossierId.HasValue ? _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(request.UserId, companyId, request.DossierId.Value) : _accessCodeFilterProvider.GetFilterByUser(request.UserId, companyId);
                    if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                    {
                        _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                    }
                }
                _solrIndexSearcher.Start = 0;
                _solrIndexSearcher.Rows = 1;
                _solrIndexSearcher.Fields.Clear();
                _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.Id, SearchIndex.Source, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.SourceType, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, LanguageField.GetSourceHfField(UiCultureCode), LanguageField.GetLawAreaField(UiCultureCode), SearchIndex.DateCommencement, SearchIndex.DateWithdrawal, LanguageField.GetSummaryTextField(UiCultureCode), SearchIndex.Url, SearchIndex.SourceFc, SearchIndex.IsbnIssn, SearchIndex.DocumentVisibility, SearchIndex.Authors });
                _solrIndexSearcher.FilterQueries.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.Id, request.DisplayCode),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                    {
                        new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                        {
                            new SolrFieldQuery(SearchIndex.Source, request.DisplayCode),
                            new SolrFieldQuery(SearchIndex.SourceFc, request.DisplayCode)
                        }, QueryOperator.Or),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    }, QueryOperator.And)
                }, QueryOperator.Or));
                _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
                _solrIndexSearcher.Caller = SolrQueryCaller.SourcePreview;
                var result = _solrIndexSearcher.Execute();
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    var document = result.Documents[0];
                    if (!string.IsNullOrWhiteSpace(request.DisplayCode) && !string.Equals(document.GetValue<string>(SearchIndex.Id), request.DisplayCode, StringComparison.Ordinal) && !string.Equals(document.GetValue<string[]>(SearchIndex.Source)[0], request.DisplayCode, StringComparison.Ordinal))
                    {
                        response = new SourcePreviewResponse
                        {
                            Publisher = document.GetValue<string>(SearchIndex.Publisher),
                            DisplayCode = document.GetValue<string>(SearchIndex.SourceFc),
                            SourceId = document.GetValue<string>(SearchIndex.Id)
                        };
                    }
                    else
                    {
                        response = _previewParser.ParseResult(document, request.DossierId, request.UserId, companyId);
                    }
                    SetSnippets(request, response, companyId);
                }
            }
            return response;
        }

        /// <summary>
        /// Sets the snippets.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetSnippets(SourcePreviewRequest request, SourcePreviewResponse response, int companyId)
        {
            if (request.ShowSnippet && !string.IsNullOrWhiteSpace(request.DocumentIdForSnippet))
            {
                _highlightingDataProvider.DocumentIds = new List<string> { request.DocumentIdForSnippet };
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

        #endregion
    }
}