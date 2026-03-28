using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document information provider class
    /// </summary>
    public class DocumentInformationProvider : BusinessBase, IDocumentInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;
        
        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The document URL helper
        /// </summary>
        private readonly IDocumentUrlHelper _documentUrlHelper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentInformationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="documentUrlHelper">The document URL helper.</param>
        public DocumentInformationProvider(string subSiteCode, ISolrSearcher solrSearcher, ILogger logger, ISubSiteInformation subSiteInformation, IAccessCodeFilterProvider accessCodeFilterProvider, IDocumentUrlHelper documentUrlHelper)
        {
            _solrSearcher = solrSearcher;
            _logger = logger;
            _subSiteInformation = subSiteInformation;            
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _documentUrlHelper = documentUrlHelper;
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
            _logger.SubSiteCode = subSiteCode;            
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _documentUrlHelper.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _documentUrlHelper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the law detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law detail 
        /// </returns>
        public LawDetailResponse GetLawDetail(LawDetailRequest request)
        {
            LawDetailResponse response = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id, SearchIndex.LawId, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.DateEnactment, SearchIndex.DateWithdrawal, SearchIndex.LawDocumentType }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result.Documents.HasItem())
                {
                    response = ParseDocument(result);
                    if (!response.IsLaw)
                    {
                        response = GetMainLawDetail(response.LawId);
                    }
                }
                if (request.IsFromAwareness.HasValue && request.IsFromAwareness.Value)
                {
                    LogUsageForDocumentOpenFromAlert(request);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the document identifier by URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Returns the document id</returns>
        public string GetDocumentIdByUrl(string url)
        {
            var documentId = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Url, url))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                var id = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    documentId = id;
                }
            }
            return documentId;
        }

        /// <summary>
        /// Gets the document by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        public DocumentResponse GetDocumentById(string id)
        {
            DocumentResponse documentResponse = null;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, id))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.DateAdd, SearchIndex.Url }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                documentResponse = new DocumentResponse
                {
                    Url = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Url)
                };
                var dateAdded = result.Documents.FirstOrDefault().GetValue<DateTime?>(SearchIndex.DateAdd);
                if (dateAdded.HasValue)
                {
                    documentResponse.DateAdded = dateAdded.Value.ToUniversalTime();
                }
            }
            return documentResponse;
        }

        /// <summary>
        /// Gets the document data.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Document data response
        /// </returns>
        public DocumentResponse GetDocumentData(string url, int userId)
        {
            DocumentResponse documentResponse = null;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Url, url))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.Source, SearchIndex.SourceType }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                var id = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                var titleText = result.Documents.FirstOrDefault().GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode));
                var sourceType = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.SourceType);
                var source = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.Source)[0];
                if (!string.IsNullOrWhiteSpace(id))
                {
                    documentResponse = new DocumentResponse
                    {
                        DocumentId = id,
                        TitleText = titleText,
                        Source = source,
                        SourceType = sourceType
                    };
                }
            }
            return documentResponse;
        }

        /// <summary>
        /// Gets the document identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document id.
        /// </returns>
        public string GetDocumentIdBySource(string source)
        {
            var documentId = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Source, source))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                var id = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                if (!string.IsNullOrWhiteSpace(id))
                {
                    documentId = id;
                }
            }
            return documentId;
        }

        /// <summary>
        /// Gets the document URL by identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns document url.
        /// </returns>
        public string GetDocumentUrlById(string documentId, int userId)
        {
            var url = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Url }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                url = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Url);
            }
            return url;
        }

        /// <summary>
        /// Gets the document URL by identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns document url.
        /// </returns>
        public string GetDocumentUrlById(string documentId, string url)
        {
            return _documentUrlHelper.GetContentViewerRedirectUrl(documentId, url);
        }

        /// <summary>
        /// Gets the document metadata.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document metadata
        /// </returns>
        public DocumentMetadata GetDocumentMetadata(DocumentMetadataRequest request)
        {
            DocumentMetadata documentMetadata = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id, LanguageField.GetPrimaryTitleField(UiCultureCode), LanguageField.GetSecondaryTitleField(UiCultureCode), LanguageField.GetTitleTextField(UiCultureCode), LanguageField.GetSummaryTextField(UiCultureCode), LanguageField.GetJurisdictionHfField(UiCultureCode), LanguageField.GetLawAreaField(UiCultureCode), SearchIndex.Source, SearchIndex.IssuingInstitution, SearchIndex.PublicationNumber, SearchIndex.IssueNumber, SearchIndex.CaseNumber, SearchIndex.DatePublication, SearchIndex.DateEnactment, SearchIndex.DateAdd, SearchIndex.Publisher, SearchIndex.Authors, LanguageField.GetDocumentTypesField(UiCultureCode), LanguageField.GetText2Field(UiCultureCode), LanguageField.GetSourceHfField(UiCultureCode), SearchIndex.SearchNumbers, SearchIndex.DateModification }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    var solrDocument = result.Documents[0];
                    documentMetadata = new DocumentMetadata
                    {
                        Id = solrDocument.GetValue<string>(SearchIndex.Id),
                        Url = DocumentUtility.GetDocumentUrl(solrDocument.GetValue<string>(SearchIndex.Id)),
                        PrimaryTitle = solrDocument.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode)),
                        SecondaryTitle = solrDocument.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode)),
                        TitleText = solrDocument.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)),
                        Summary = solrDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)),
                        Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher),
                        Jurisdiction = DocumentUtility.GetJurisdiction(solrDocument.GetValue<string[]>(LanguageField.GetJurisdictionHfField(UiCultureCode))),
                        IssuingInstitution = solrDocument.GetValue<string>(SearchIndex.IssuingInstitution),
                        PublicationNumber = solrDocument.GetValue<string>(SearchIndex.PublicationNumber),
                        IssueNumber = solrDocument.GetValue<string>(SearchIndex.IssueNumber),
                        CaseNumber = solrDocument.GetValue<string>(SearchIndex.CaseNumber),
                        PublicationDate = SolrDocumentParser.GetNumericDate(solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication)),
                        EnactmentDate = SolrDocumentParser.GetNumericDate(solrDocument.GetValue<DateTime?>(SearchIndex.DateEnactment)),
                        DateAdded = SolrDocumentParser.GetNumericDate(solrDocument.GetValue<DateTime?>(SearchIndex.DateAdd)),
                        DateModification = solrDocument.GetValue<DateTime?>(SearchIndex.DateModification),
                        Text = solrDocument.GetValue<string>(LanguageField.GetText2Field(UiCultureCode))
                    };
                    documentMetadata.LawArea.AddRange(solrDocument.GetValue<string[]>(LanguageField.GetLawAreaField(UiCultureCode)));
                    documentMetadata.Sources.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Source));
                    documentMetadata.Authors.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Authors));
                    documentMetadata.DocumentTypes.AddRange(solrDocument.GetValue<string[]>(LanguageField.GetDocumentTypesField(UiCultureCode)));
                    documentMetadata.SearchNumbers.AddRange(solrDocument.GetValue<string[]>(SearchIndex.SearchNumbers));
                    var sourceTypes = SourceUtility.GetSourceTypes(solrDocument.GetValue<string[]>(LanguageField.GetSourceHfField(UiCultureCode)));
                    if (sourceTypes != null && sourceTypes.Count > 0)
                    {
                        documentMetadata.SourceType = sourceTypes[0];
                    }
                }
            }
            return documentMetadata;
        }

        /// <summary>
        /// Gets the document identifier by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        public string GetDocumentIdBySearchNumber(string searchNumber)
        {
            var documentId = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchNumber))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.SearchNumbers, searchNumber))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id },
                    OrderBy = new[] { new SortOrder(SearchIndex.DateAdd, SortingDirection.Desc) }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result.Documents.HasItem())
                {
                    documentId = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                }
            }
            return documentId;
        }

        /// <summary>
        /// Gets the document chapter detail by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns document chapter details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        public ICollection<DocumentChapterDetail> GetDocumentChapterDetailBySource(string source, int userId)
        {
            var documentChapterDetails = new List<DocumentChapterDetail>();
            if (!string.IsNullOrWhiteSpace(source) && userId > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Source, source))
                {
                    Rows = 100,
                    Fields = new[] { SearchIndex.Id, SearchIndex.Url },
                    FilterQueries = new Collection<ISolrQuery> { new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source, DocumentVisibility.Default) }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                do
                {
                    queryBuilder.Start = start;
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents.HasItem())
                    {
                        var chapterDetail = result.Documents.Select(document => new DocumentChapterDetail { DocumentId = document.GetValue<string>(SearchIndex.Id), PageNo = GetQueryStringValue(document.GetValue<string>(SearchIndex.Url), DocumentOpenConfiguration.LibraryBookPageQueryString) }).OrderBy(x => x.PageNo).ToList();
                        if (chapterDetail.HasItem())
                        {
                            documentChapterDetails.AddRange(chapterDetail);
                        }
                        if (start == 0)
                        {
                            totalDocuments = result.NumberFound;
                        }
                        documentCount += result.Documents.Count;
                        start += queryBuilder.Rows.Value;
                    }

                } while (totalDocuments > documentCount);
            }
            return documentChapterDetails;
        }

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        public int? GetSourceIdBySource(string source)
        {

            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Source, source))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.SourceId }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.Documents.HasItem() ? result.Documents.FirstOrDefault().GetValue<int?>(SearchIndex.SourceId) : null;
        }

        /// <summary>
        /// Gets the document by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Document response
        /// </returns>
        public DocumentResponse GetDocumentBySource(string source)
        {
            var documentResponse = new DocumentResponse();
            if (!string.IsNullOrWhiteSpace(source))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Source, source))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.SourceId, SearchIndex.Id, SearchIndex.Authors, SearchIndex.Publisher, SearchIndex.DatePublication }
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result.Documents.HasItem())
                {
                    documentResponse.SourceId = result.Documents.FirstOrDefault().GetValue<int?>(SearchIndex.SourceId);
                    documentResponse.DocumentId = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                    var datePublication = result.Documents.FirstOrDefault().GetValue<DateTime?>(SearchIndex.DatePublication);
                    if (datePublication.HasValue)
                    {
                        documentResponse.PublicationYear = datePublication.Value.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
                    }
                    documentResponse.Publisher = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Publisher);
                    documentResponse.Authors.AddRange(result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.Authors));
                }
            }
            return documentResponse;
        }

        /// <summary>
        /// Determines whether an ecli number exist in solr document.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        ///   <c>true</c> if an ecli number exist in solr document; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEcliNumberExist(string searchText)
        {
            var isExist = false;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.SearchNumbers, searchText))
                {
                    Start = 0,
                    Rows = 0
                };
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                isExist = result != null && result.NumberFound > 0;
            }
            return isExist;
        }

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns special feature URL
        /// </returns>
        public string GetSpecialFeatureUrl(string documentId, string specialFeatureName)
        {
            return _documentUrlHelper.GetSpecialFeatureUrl(documentId, specialFeatureName);
        }

        /// <summary>
        /// Gets the query string value.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns page no.
        /// </returns>
        private static int GetQueryStringValue(string url, string key)
        {
            var uri = new Uri(url);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            return Convert.ToInt32(queryItems.Get(key), CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Gets the main law detail.
        /// </summary>
        /// <param name="lawId">The law identifier.</param>
        /// <returns>
        /// Returns main law detail response
        /// </returns>
        private LawDetailResponse GetMainLawDetail(string lawId)
        {
            LawDetailResponse response = null;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var fieldQuery = new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.LawDocumentType, LawDocumentType.NLLaw), new SolrFieldQuery(SearchIndex.LawId, lawId) };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id, SearchIndex.LawId, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.DateEnactment, SearchIndex.DateWithdrawal, SearchIndex.LawDocumentType }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result.Documents.HasItem())
            {
                response = ParseDocument(result);
            }
            return response;
        }

        /// <summary>
        /// Parses the document.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Law detail 
        /// </returns>
        private LawDetailResponse ParseDocument(SolrResult result)
        {
            var document = result.Documents[0];
            var response = new LawDetailResponse { LawId = document.GetValue<string>(SearchIndex.LawId), LawName = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)), IsLaw = string.Equals(document.GetValue<string>(SearchIndex.LawDocumentType), LawDocumentType.NLLaw, StringComparison.OrdinalIgnoreCase), LawDocumentId = document.GetValue<string>(SearchIndex.Id) };
            var dateEnactment = document.GetValue<DateTime?>(SearchIndex.DateEnactment);
            if (dateEnactment.HasValue)
            {
                response.EnactmentDate = dateEnactment.Value.ToUniversalTime();
            }
            var withdrawalDate = document.GetValue<DateTime?>(SearchIndex.DateWithdrawal);
            if (withdrawalDate.HasValue)
            {
                response.WithdrawalDate = withdrawalDate.Value.ToUniversalTime();
            }
            return response;
        }

        /// <summary>
        /// Logs the usage for document open from alert.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogUsageForDocumentOpenFromAlert(LawDetailRequest request)
        {
            var logData = new ApplicationUsageLog
            {
                UserId = request.UserId,
                EventId = EventType.DocumentAccessedViaAwareness,
                Department = request.Department,
                FunctionArea = request.FunctionArea,
                IsUserDataSet = true,
                Timestamp = DateTime.Now,
                ChangesMadeByUserId = request.UserId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                DocumentId = request.DocumentId,
                CompanyId = request.CompanyId
            };
            _logger.ApplicationUsageLog(logData);
        }

        #endregion
    }
}
