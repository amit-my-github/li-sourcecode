using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source URL provider class
    /// </summary>
    public class SourceUrlProvider : BusinessBase, ISourceUrlProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUrlProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="companyRepository">The company repository.</param>
        public SourceUrlProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IFallbackStatusProvider fallbackStatusProvider, IAccessCodeFilterProvider accessCodeFilterProvider, ICompanyRepository companyRepository)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _fallbackStatusProvider = fallbackStatusProvider;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _companyRepository = companyRepository;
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
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source URL response
        /// </returns>
        public SourceUrlResponse GetSourceUrl(SourceUrlRequest request)
        {
            SourceUrlResponse response = null;
            if (request != null && (!string.IsNullOrWhiteSpace(request.SourceId) || request.TitleId.HasValue || !string.IsNullOrWhiteSpace(request.DisplayCode)))
            {
                _solrIndexSearcher.FilterQueries.Clear();
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
                var accessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterByUser(request.UserId, request.CompanyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                _solrIndexSearcher.Start = 0;
                _solrIndexSearcher.Rows = 1;
                _solrIndexSearcher.Fields.Clear();
                _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.Source, SearchIndex.Publisher, SearchIndex.Url, SearchIndex.SourceType, SearchIndex.SpecialFeatures });
                if (!string.IsNullOrWhiteSpace(request.DisplayCode))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Source, request.DisplayCode));
                }
                else if (!string.IsNullOrWhiteSpace(request.SourceId))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Id, request.SourceId)); 
                }
                else if (request.TitleId.HasValue)
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceId, request.TitleId.Value.ToString(CultureInfo.InvariantCulture)));
                }
                _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
                var result = _solrIndexSearcher.Execute();
                if (result != null && result.Documents != null && result.Documents.Count > 0)
                {
                    var document = result.Documents[0];
                    response = ParseResult(document, request);
                }
            }
            return response;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source URL response
        /// </returns>
        private SourceUrlResponse ParseResult(SolrDocument document, SourceUrlRequest request)
        {
            var response = new SourceUrlResponse();
            var displayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
            var publisher = document.GetValue<string>(SearchIndex.Publisher);
            var url = document.GetValue<string>(SearchIndex.Url);
            var sourceType = document.GetValue<string>(SearchIndex.SourceType);
            var sourceExternSpecialFeature = SpecialFeatureLinkGenerator.GetValue(document.GetValue<string[]>(SearchIndex.SpecialFeatures), SpecialFeatureLinkType.SourceExtern);
            var baseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray());
            response.DisplayCode = displayCode;
            if (SourceUtility.IsDigibiebSource(url))
            {
                response.Url = baseUrl + "/documents?treesource=" + displayCode.ToUrlEncode() + "&isdigibieb=1";
                if (request.PageNumber > 0)
                {
                    response.Url = response.Url + "&pn=" + request.PageNumber.ToString(CultureInfo.InvariantCulture);
                    if (!string.IsNullOrWhiteSpace(request.AnnotationId))
                    {
                        response.Url += "&aid=" + request.AnnotationId.ToUrlEncode();
                    }
                }
            }
            else if (SourceUtility.IsSingleDocumentSource(url))
            {
                response.Url = baseUrl + url;
            }
            else if (SourceUtility.IsSearchableSource(url) && string.IsNullOrWhiteSpace(sourceExternSpecialFeature))
            {
                response.AllowSearch = true;
            }
            else
            {
                string redirectUrl;
                _fallbackStatusProvider.Sources.Clear();
                _fallbackStatusProvider.Sources.Add(displayCode);
                _fallbackStatusProvider.Publisher = publisher;
                _fallbackStatusProvider.IsKluwerEipEnabledForCompany = _companyRepository.GetKluwerStatus(request.CompanyId);
                redirectUrl = !request.WithoutFallback && !string.Equals(sourceType, SourceType.Tool, StringComparison.OrdinalIgnoreCase) && (_fallbackStatusProvider.GetStatus() || SourceUtility.IsBook(sourceType))
                    ? GetFallbackUrl(displayCode, request.IsBrowseMode)
                    : GetRedirectUrl(sourceExternSpecialFeature, url);
                if (!string.IsNullOrWhiteSpace(redirectUrl) && !DocumentUtility.IsWebsiteInternalUrl(redirectUrl))
                {
                    var documentUrlData = new DocumentUrl
                    {
                        Url = redirectUrl,
                        OpenFrom = DocumentOpenFrom.ReferenceDocument,
                        Publisher = publisher,
                        Source = displayCode,
                        IsFromPhp = request.IsOpenFromHomepage.HasValue && request.IsOpenFromHomepage.Value
                    };
                    var documentUrl = baseUrl + "/documents" + documentUrlData.GetDocumentUrl();
                    documentUrl = AppendBookmark(documentUrl, redirectUrl);
                    redirectUrl = documentUrl + "&wf=true";
                }
                response.Url = redirectUrl;
            }

            return response;
        }

        /// <summary>
        /// Gets the fallback URL.
        /// </summary>
        /// <param name="displayCode">The display code.</param>
        /// <param name="isBrowseMode">if set to <c>true</c> [is browser mode].</param>
        /// <returns>
        /// Returns fallback URL
        /// </returns>
        private string GetFallbackUrl(string displayCode, bool? isBrowseMode)
        {
            var fallBackUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/documents?treesource=" + displayCode.ToUrlEncode();
            return isBrowseMode.HasValue ? fallBackUrl + "&bm=" + isBrowseMode.Value : fallBackUrl;
        }

        /// <summary>
        /// Appends the bookmark.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="originalUrl">The original URL.</param>
        /// <returns>
        /// Returns url
        /// </returns>
        private static string AppendBookmark(string documentUrl, string originalUrl)
        {
            const string matchBookmark = ".pdf#";
            if (originalUrl.IndexOf(matchBookmark, StringComparison.OrdinalIgnoreCase) > -1)
            {
                //LI-1437
                var index = originalUrl.IndexOf(matchBookmark, StringComparison.OrdinalIgnoreCase);
                if (index > -1)
                {
                    documentUrl = documentUrl + "#" + originalUrl.Substring(index + matchBookmark.Length);
                }
            }
            return documentUrl;
        }


        /// <summary>
        /// Determines whether It has valid URL the specified source URL.
        /// </summary>
        /// <param name="sourceUrl">The source URL.</param>
        /// <returns>
        ///   <c>true</c> if It has valid URL the specified source URL; otherwise, <c>false</c>.
        /// </returns>
        private static bool HasValidUrl(string sourceUrl)
        {
            return !string.IsNullOrWhiteSpace(sourceUrl) && (sourceUrl.StartsWith("link=", StringComparison.OrdinalIgnoreCase) || sourceUrl.StartsWith("url=", StringComparison.OrdinalIgnoreCase)) && sourceUrl.IndexOf('=') > -1 && sourceUrl.IndexOf('=') + 1 <= sourceUrl.Length;
        }

        /// <summary>
        /// Gets the redirect URL.
        /// </summary>
        /// <param name="sourceExternSpecialFeature">The source extern special feature.</param>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns redirect URL
        /// </returns>
        private static string GetRedirectUrl(string sourceExternSpecialFeature, string url)
        {
            return HasValidUrl(sourceExternSpecialFeature) ? sourceExternSpecialFeature.Substring(sourceExternSpecialFeature.IndexOf('=') + 1) : url;
        }

        #endregion
    }
}
