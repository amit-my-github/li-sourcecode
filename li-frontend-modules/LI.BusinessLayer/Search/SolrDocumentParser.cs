using AutoMapper;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Solr document parser class
    /// </summary>
    public class SolrDocumentParser : BusinessBase, ISolrDocumentParser
    {
        #region Member variables

        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;

        /// <summary>
        /// The ecli primary document finder
        /// </summary>
        private readonly IEcliPrimaryDocumentFinder _ecliPrimaryDocumentFinder;

        /// <summary>
        /// The group metadata
        /// </summary>
        private ICollection<GroupMetadata> _groupMetadata;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrDocumentParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        /// <param name="ecliPrimaryDocumentFinder">The ecli primary document finder.</param>
        public SolrDocumentParser(string subSiteCode, ISpecialFeatureProvider specialFeatureProvider, IEcliPrimaryDocumentFinder ecliPrimaryDocumentFinder)
        {
            _specialFeatureProvider = specialFeatureProvider;
            _ecliPrimaryDocumentFinder = ecliPrimaryDocumentFinder;
            ExpandedResults = new List<ExpandedResult>();
            TopResults = new List<Data.TopResult>();
            Transactions = new List<TransactionInformation>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the expanded results.
        /// </summary>
        /// <value>
        /// The expanded results.
        /// </value>
        public ICollection<ExpandedResult> ExpandedResults { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent custom title.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent custom title; otherwise, <c>false</c>.
        /// </value>
        public bool PreventCustomTitle { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include search type in URL.
        /// </summary>
        /// <value>
        /// <c>true</c> if include search type in URL; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeSearchTypeInUrl { get; set; }

        /// <summary>
        /// Gets or sets the top results.
        /// </summary>
        /// <value>
        /// The top results.
        /// </value>
        public ICollection<Data.TopResult> TopResults { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent document links.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent document links; otherwise, <c>false</c>.
        /// </value>
        public bool PreventDocumentLinks { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent alternative publications.
        /// </summary>
        /// <value>
        /// True if alternative publications are prevented in result otherwise, false.
        /// </value>
        public bool PreventAlternativePublications { get; set; }

        /// <summary>
        /// Gets or sets the extended result.
        /// </summary>
        /// <value>
        /// The extended result.
        /// </value>
        public ExtendedResult ExtendedResult { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        public ICollection<TransactionInformation> Transactions { get; }

        /// <summary>
        /// Gets or sets the search from.
        /// </summary>
        /// <value>
        /// The search from.
        /// </value>
        public string SearchFrom { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _specialFeatureProvider.SubSiteCode = subSiteCode;
            _ecliPrimaryDocumentFinder.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
            _ecliPrimaryDocumentFinder.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the specified document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Return document
        /// </returns>
        public Model.BusinessModel.SearchV2.Document Parse(SolrDocument solrDocument)
        {
            Cleanup();
            var document = ParseInternal(solrDocument);
            if (document != null)
            {
                var solrDocuments = new List<SolrDocument> { solrDocument };
                var documents = new List<Model.BusinessModel.SearchV2.Document> { document };
                AddDocumentLinks(solrDocuments, documents);
                return documents.FirstOrDefault();
            }
            return null;
        }

        /// <summary>
        /// Parses the specified documents.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>
        /// Return documents
        /// </returns>
        public ICollection<Model.BusinessModel.SearchV2.Document> Parse(ICollection<SolrDocument> solrDocuments)
        {
            var timer = Stopwatch.StartNew();
            Cleanup();
            var documents = new List<Model.BusinessModel.SearchV2.Document>();
            if (solrDocuments != null && solrDocuments.Count > 0)
            {
                documents.AddRange(solrDocuments.Select(ParseInternal).Where(document => document != null));
                AddDocumentLinks(solrDocuments, documents);
            }
            timer.Stop();
            Transactions.Insert(0, new TransactionInformation { TransactionType = SearchTransactionType.DocumentParsing, ParentTransactionType = SearchTransactionType.TotalSearch, Duration = timer.ElapsedMilliseconds, Level = 1 });
            return documents;
        }

        /// <summary>
        /// Gets the type of the result document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Returns solr result type
        /// </returns>
        private static string GetResultDocumentType(SolrDocument solrDocument)
        {
            var documentVisibility = solrDocument.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault();
            var resultDocumentType = ResultDocumentType.Default;
            if (documentVisibility == null) return resultDocumentType;
            if (string.Equals(documentVisibility, DocumentVisibility.Catalog, StringComparison.OrdinalIgnoreCase))
            {
                resultDocumentType = ResultDocumentType.Catalog;
            }
            if (string.Equals(documentVisibility, DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase))
            {
                resultDocumentType = ResultDocumentType.Source;
            }
            return resultDocumentType;
        }

        /// <summary>
        /// Internal method for parsing.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        private Model.BusinessModel.SearchV2.Document ParseInternal(SolrDocument solrDocument)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            return solrDocument == null
                ? null
                : IsApplyBookGrouping(solrDocument.GetValue<string>(SearchIndex.Search2Fc)) ? CreateGroupDocument(solrDocument) : CreateDocument(solrDocument);
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Creates the document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        private Model.BusinessModel.SearchV2.Document CreateDocument(SolrDocument solrDocument)
        {
            var datePublication = solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication);
            var authors = solrDocument.GetValue<string[]>(SearchIndex.Authors);
            var document = new Model.BusinessModel.SearchV2.Document
            {
                ResultDocumentType = GetResultDocumentType(solrDocument),
                Id = solrDocument.GetValue<string>(SearchIndex.Id),
                Title = solrDocument.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)),
                Summary = solrDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)),
                Jurisdiction = DocumentUtility.GetJurisdiction(solrDocument.GetValue<string[]>(LanguageField.GetJurisdictionHfField(UiCultureCode))),
                DocumentType = DocumentUtility.GetDocumentType(solrDocument.GetValue<string[]>(LanguageField.GetJurisdictionHfField(UiCultureCode))),
                LawArea = solrDocument.GetValue<string[]>(LanguageField.GetLawAreaField(UiCultureCode)),
                Sources = solrDocument.GetValue<string[]>(SearchIndex.Source),
                IssuingInstitution = solrDocument.GetValue<string>(SearchIndex.IssuingInstitution),
                CaseNumber = solrDocument.GetValue<string>(SearchIndex.CaseNumber),
                PublicationNumber = solrDocument.GetValue<string>(SearchIndex.PublicationNumber),
                IssueNumber = solrDocument.GetValue<string>(SearchIndex.IssueNumber),
                FormattedIssueNumber = IssueNumber.Format(solrDocument.GetValue<string>(SearchIndex.IssueNumber)),
                NumericPublicationDate = GetNumericDate(datePublication),
                NumericEnactmentDate = GetNumericDate(solrDocument.GetValue<DateTime?>(SearchIndex.DateEnactment)),
                NumericDateAdded = GetNumericDate(solrDocument.GetValue<DateTime?>(SearchIndex.DateAdd)),
                Timestamp = solrDocument.GetValue<DateTime?>(SearchIndex.Timestamp),
                Url = GetUrl(solrDocument),
                OriginalUrl = GetOriginalUrl(solrDocument.GetValue<string>(SearchIndex.Url)),
                SearchNumber = solrDocument.GetValue<string>(SearchIndex.SearchNumber),
                IsPreferred = solrDocument.GetValue<bool?>(SearchIndex.TopResult),
                IsCaseLaw = TopResults != null && TopResults.Any(topResult => topResult.IsMatch(solrDocument) && CaseLawNumber.IsMatch(topResult.Value)),
                Authors = authors,
                BookPrice = solrDocument.GetValue<float?>(SearchIndex.BookPrice),
                Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher),
                Isbn = solrDocument.GetValue<string>(SearchIndex.IsbnIssn),
                AccessCode = solrDocument.GetValue<string[]>(SearchIndex.AccessCode),
                SourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId)
            };
            if (datePublication.HasValue)
            {
                document.PublicationYear = datePublication.Value.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
            }
            if (authors.HasItem())
            {
                document.AuthorText = string.Join("; ", authors);
            }
            document.SearchNumbers.AddRange(solrDocument.GetValue<string[]>(SearchIndex.SearchNumbers));
            document.Topics.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Topic));
            SetRanking(document, solrDocument);
            SetDossierSearchData(document, solrDocument);
            if (!PreventCustomTitle)
            {
                document.DisplayTitle = solrDocument.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode));
                document.DisplaySubtitle = solrDocument.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
            }
            if (!string.IsNullOrWhiteSpace(SearchType) && string.Equals(SearchType, Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase) && string.Equals(solrDocument.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault(), DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase))
            {
                document.Url = DocumentUtility.GetSourcePermalink(document.Id);
            }
            return document;
        }

        /// <summary>
        /// Gets the numeric date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns numeric date
        /// </returns>
        public static int? GetNumericDate(DateTime? date)
        {
            return date.HasValue ? Convert.ToInt32(date.Value.ToUniversalTime().ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) : (int?)null;
        }

        /// <summary>
        /// Sets the dossier search data.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="solrDocument">The solr document.</param>
        private void SetDossierSearchData(Model.BusinessModel.SearchV2.Document document, SolrDocument solrDocument)
        {
            if (DossierId.HasValue && DossierId.Value > 0)
            {
                document.HasAccess = solrDocument.GetValue<bool?>(SearchIndex.HasAccess) ?? true;
                var documentVisibility = solrDocument.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault();
                document.DossierSearchInformation = new DossierSearchInformation
                {
                    DocumentVisibility = documentVisibility
                };
                if (string.Equals(documentVisibility, DocumentVisibility.DossierNote, StringComparison.OrdinalIgnoreCase))
                {
                    document.ResultDocumentType = ResultDocumentType.DossierNote;
                    document.Url = string.Empty;
                    document.DossierSearchInformation.IsPendingNote = false;
                }

                if (document.Sources != null && document.Sources.Count > 0 && string.Equals(documentVisibility, DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase))
                {
                    document.ResultDocumentType = ResultDocumentType.Source;
                    var displayCode = solrDocument.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                    document.DossierSearchInformation.DisplayCode = displayCode;                   
                    var sourceId = solrDocument.GetValue<string>(SearchIndex.Id);
                    document.DossierSearchInformation.SourceId = sourceId;
                    if (!string.IsNullOrWhiteSpace(sourceId) || !string.IsNullOrWhiteSpace(displayCode))
                    {
                        document.Url = !string.IsNullOrWhiteSpace(sourceId) ? DocumentUtility.GetSourcePermalink(sourceId) : $"permalink?source={displayCode.ToUrlEncode()}";
                    }
                }
            }
        }

        /// <summary>
        /// Creates the group document.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        private Model.BusinessModel.SearchV2.Document CreateGroupDocument(SolrDocument solrDocument)
        {
            var searchFc = solrDocument.GetValue<string>(SearchIndex.Search2Fc);
            var expandedResult = ExpandedResults.Where(e => string.Equals(e.Name, searchFc, StringComparison.Ordinal)).Select(e => e).First();
            var groupData = DocumentGroupHelper.ParseGroupValue(searchFc);
            var metadata = GetGroupMetadata(solrDocument, groupData, expandedResult, searchFc);
            var document = new Model.BusinessModel.SearchV2.Document
            {
                ResultDocumentType = ResultDocumentType.Group,
                Title = metadata.Title,
                DisplayTitle = metadata.Title,
                DisplaySubtitle = metadata.Subtitle,
                AuthorText = metadata.AuthorText,
                Publisher = metadata.Publisher,
                PublicationYear = metadata.PublicationYear,
                GroupInformation = new GroupInformation
                {
                    GroupType = groupData.Item1,
                    GroupValue = searchFc,
                    Source = GetSource(solrDocument.GetValue<string[]>(SearchIndex.Source), groupData, metadata),
                    SourceId = GetSourceId(solrDocument.GetValue<int?>(SearchIndex.SourceId), groupData, metadata),
                    Count = expandedResult.NumberFound + 1,
                    Filter = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.Search2Fc, NavigationUtility.EscapeFieldValueSeparator(searchFc)),
                    PrimaryDocumentId = metadata.PrimaryDocumentId,
                    GroupItems = new List<Model.BusinessModel.SearchV2.Document>()
                }
            };
            document.GroupInformation.GroupItems.Add(CreateDocument(solrDocument));
            if (expandedResult.Documents != null && expandedResult.Documents.Count > 0)
            {
                ((List<Model.BusinessModel.SearchV2.Document>)document.GroupInformation.GroupItems).AddRange(expandedResult.Documents.Select(CreateDocument).Where(doc => doc != null));
            }
            document.IsPreferred = IsPreferredDocumentExist(document.GroupInformation.GroupItems);
            return document;
        }

        /// <summary>
        /// Gets the source.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <param name="groupData">The group data.</param>
        /// <param name="metadata">The metadata.</param>
        /// <returns>
        /// Returns source
        /// </returns>
        private static string GetSource(string[] sources, Tuple<string, string> groupData, GroupMetadata metadata)
        {
            if (string.Equals(groupData.Item1, DocumentGroupType.Book, StringComparison.OrdinalIgnoreCase) && sources != null && sources.Length > 1 && !string.IsNullOrWhiteSpace(metadata.Title))
            {
                var source = Array.Find(sources, x => string.Equals(x, metadata.Title, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrWhiteSpace(source))
                {
                    return source;
                }
            }            
            return string.Equals(groupData.Item1, DocumentGroupType.Ecli, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(metadata.PrimaryDocumentSource) ? metadata.PrimaryDocumentSource : sources?.FirstOrDefault();
        }

        /// <summary>
        /// Gets the source identifier.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="groupData">The group data.</param>
        /// <param name="metadata">The metadata.</param>
        /// <returns>
        /// Returns source identifier
        /// </returns>
        private static int? GetSourceId(int? sourceId, Tuple<string, string> groupData, GroupMetadata metadata)
        {
            return string.Equals(groupData.Item1, DocumentGroupType.Ecli, StringComparison.OrdinalIgnoreCase) && metadata.PrimaryDocumentSourceId.HasValue
                ? metadata.PrimaryDocumentSourceId
                : sourceId;
        }

        /// <summary>
        /// Gets the group metadata.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="groupData">The group data.</param>
        /// <param name="expandedResult">The expanded result.</param>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>
        /// Returns group metadata
        /// </returns>
        private GroupMetadata GetGroupMetadata(SolrDocument solrDocument, Tuple<string, string> groupData, ExpandedResult expandedResult, string searchFc)
        {
            var groupMetadata = new GroupMetadata
            {
                Title = groupData.Item2
            };
            if (string.Equals(groupData.Item1, DocumentGroupType.Book, StringComparison.OrdinalIgnoreCase))
            {
                var sourceType = string.Empty;
                if (Regex.IsMatch(groupData.Item2, @"^\d+\|", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    var bookInformation = NavigationUtility.GetBookInformationFromSearchFc(groupData.Item2);
                    if (bookInformation != null)
                    {
                        groupMetadata.Title = bookInformation.Title;
                        sourceType = bookInformation.SourceType;
                    }
                }
                groupMetadata.Subtitle = GetBookSubtitle(sourceType, solrDocument.GetValue<string>(SearchIndex.Publisher));
                var datePublication = solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication);
                var authors = solrDocument.GetValue<string[]>(SearchIndex.Authors);
                if (datePublication.HasValue)
                {
                    groupMetadata.PublicationYear = datePublication.Value.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
                }
                if (authors.HasItem())
                {
                    groupMetadata.AuthorText = string.Join("; ", authors);
                }
                groupMetadata.Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher);
            }
            else if (string.Equals(groupData.Item1, DocumentGroupType.Ecli, StringComparison.OrdinalIgnoreCase))
            {
                groupMetadata = GetEcliGroupMetadata(solrDocument, groupData, expandedResult, searchFc);
            }
            return groupMetadata;
        }

        /// <summary>
        /// Gets the ecli group metadata.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="groupData">The group data.</param>
        /// <param name="expandedResult">The expanded result.</param>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>
        /// Returns Group metadata
        /// </returns>
        private GroupMetadata GetEcliGroupMetadata(SolrDocument solrDocument, Tuple<string, string> groupData, ExpandedResult expandedResult, string searchFc)
        {
            var groupMetadata = new GroupMetadata
            {
                Title = groupData.Item2
            };
            var expandedDocument = expandedResult.Documents.Find(SearchIndex.Source, SourceName.RechtspraakSource).FirstOrDefault();
            if (expandedDocument != null)
            {
                groupMetadata.Title = expandedDocument.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode));
                groupMetadata.PrimaryDocumentId = expandedDocument.GetValue<string>(SearchIndex.Id);
                groupMetadata.Subtitle = !string.IsNullOrWhiteSpace(expandedDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode))) ? expandedDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)) : expandedDocument.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
                groupMetadata.PrimaryDocumentSource = expandedDocument.GetValue<string[]>(SearchIndex.Source)[0];
                groupMetadata.PrimaryDocumentSourceId = expandedDocument.GetValue<int?>(SearchIndex.SourceId);
            }
            else if (solrDocument.Find(SearchIndex.Source, SourceName.RechtspraakSource) != null)
            {
                groupMetadata.Title = solrDocument.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode));
                groupMetadata.PrimaryDocumentId = solrDocument.GetValue<string>(SearchIndex.Id);
                groupMetadata.Subtitle = !string.IsNullOrWhiteSpace(solrDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode))) ? solrDocument.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)) : solrDocument.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
                groupMetadata.PrimaryDocumentSource = solrDocument.GetValue<string[]>(SearchIndex.Source)[0];
                groupMetadata.PrimaryDocumentSourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId);
            }
            else
            {
                var primaryDocument = GetPrimaryDocument(searchFc);
                if (primaryDocument != null)
                {
                    groupMetadata = primaryDocument;
                }
                else
                {
                    groupMetadata.Title = groupData.Item2;
                    groupMetadata.PrimaryDocumentId = solrDocument.GetValue<string>(SearchIndex.Id);
                    groupMetadata.Subtitle = solrDocument.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
                    groupMetadata.PrimaryDocumentSource = solrDocument.GetValue<string[]>(SearchIndex.Source)[0];
                    groupMetadata.PrimaryDocumentSourceId = solrDocument.GetValue<int?>(SearchIndex.SourceId);
                }
            }
            return groupMetadata;
        }

        /// <summary>
        /// Gets the primary document.
        /// </summary>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>
        /// Returns Group metadata
        /// </returns>
        private GroupMetadata GetPrimaryDocument(string searchFc)
        {
            if (_groupMetadata == null)
            {
                _groupMetadata = new List<GroupMetadata>();
                if (ExpandedResults != null && ExpandedResults.Count > 0)
                {
                    var groups = ExpandedResults.Where(x => !string.IsNullOrWhiteSpace(x.Name) && x.Name.StartsWith($"{DocumentGroupType.Ecli}#", StringComparison.OrdinalIgnoreCase)).Select(x => x.Name).ToList();
                    if (groups.Count > 0)
                    {
                        _ecliPrimaryDocumentFinder.CompanyId = CompanyId;
                        _ecliPrimaryDocumentFinder.UserId = UserId;
                        var data = _ecliPrimaryDocumentFinder.Find(groups);
                        Transactions.AddRange(_ecliPrimaryDocumentFinder.Transactions);
                        _groupMetadata.AddRange(data);
                    }
                }
            }
            return _groupMetadata.Count > 0 ? _groupMetadata.FirstOrDefault(x => string.Equals(x.GroupKey, searchFc, StringComparison.OrdinalIgnoreCase)) : null;
        }

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        private string GetUrl(SolrDocument solrDocument)
        {
            var url = !string.IsNullOrWhiteSpace(SearchType) && string.Equals(SearchType, Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase) && string.Equals(solrDocument.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault(), DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase)
                ? DocumentUtility.GetSourcePermalink(solrDocument.GetValue<string>(SearchIndex.Id))
                : DocumentUtility.GetDocumentUrl(solrDocument.GetValue<string>(SearchIndex.Id));
            if (IncludeSearchTypeInUrl && (!string.IsNullOrWhiteSpace(SearchType) || !string.IsNullOrWhiteSpace(SearchFrom)))
            {
                var queryStringGenerator = new QueryStringGenerator
                {
                    OpenFrom = !string.IsNullOrWhiteSpace(SearchFrom) ? SearchFrom : SearchType
                };
                url += queryStringGenerator.Generate();
            }
            return url;
        }

        /// <summary>
        /// Determines whether apply book grouping or not.
        /// </summary>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>Returns true if apply book grouping; otherwise false;</returns>
        private bool IsApplyBookGrouping(string searchFc)
        {
            return !string.IsNullOrWhiteSpace(searchFc) && ExpandedResults != null && ExpandedResults.Any(e => string.Equals(e.Name, searchFc, StringComparison.Ordinal));
        }

        /// <summary>
        /// Gets the book subtitle.
        /// </summary>
        /// <param name="documentType">Type of the document.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns subtitle
        /// </returns>
        private static string GetBookSubtitle(string documentType, string publisher)
        {
            var subtitle = !string.IsNullOrWhiteSpace(documentType) ? documentType : string.Empty;
            if (!string.IsNullOrWhiteSpace(publisher))
            {
                subtitle = subtitle + (!string.IsNullOrWhiteSpace(subtitle) ? " - " : string.Empty) + publisher;
            }
            return subtitle;
        }

        /// <summary>
        /// Gets the original URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns original URL
        /// </returns>
        private static string GetOriginalUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && !DocumentUtility.IsProtectedContentUrl(url) ? url : null;
        }

        /// <summary>
        /// Adds the document links.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="documents">The documents.</param>
        private void AddDocumentLinks(ICollection<SolrDocument> solrDocuments, ICollection<Model.BusinessModel.SearchV2.Document> documents)
        {
            if (!PreventDocumentLinks)
            {
                var timer = Stopwatch.StartNew();
                AddVersionLinkSpecialFeature(solrDocuments, documents);
                timer.Stop();
                Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SpecialFeatureProcessing, ParentTransactionType = SearchTransactionType.DocumentParsing, Duration = timer.ElapsedMilliseconds, Level = 2 });
            }
        }

        /// <summary>
        /// Adds the special feature links.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="documents">The documents.</param>
        private void AddVersionLinkSpecialFeature(ICollection<SolrDocument> solrDocuments, IEnumerable<Model.BusinessModel.SearchV2.Document> documents)
        {
            _specialFeatureProvider.Reset();
            _specialFeatureProvider.LinkDisplayType = DocumentLinkDisplayType.Result;
            _specialFeatureProvider.ExtendedResult = ExtendedResult;
            _specialFeatureProvider.SolrDocuments.AddRange(solrDocuments);
            _specialFeatureProvider.UserId = UserId;
            var documentVersionLinkSpecialFeatures = _specialFeatureProvider.GetVersionLinkSpecialFeatures();
            if (documentVersionLinkSpecialFeatures.HasItem())
            {
                foreach (var document in documents.Where(x => !string.IsNullOrWhiteSpace(x.Id) && documentVersionLinkSpecialFeatures.Keys.Any(k => !string.IsNullOrWhiteSpace(k)) && documentVersionLinkSpecialFeatures.Keys.Contains(x.Id)))
                {
                    if (documentVersionLinkSpecialFeatures[document.Id] != null)
                    {
                        var versionLinkSpecialFeature = Mapper.Map<ICollection<SpecialFeatureLink>, ICollection<Model.BusinessModel.Documents.SpecialFeatureLink>>(documentVersionLinkSpecialFeatures[document.Id]);
                        document.SpecialFeatureLinks.AddRange(versionLinkSpecialFeature);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the document ranking.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="solrDocument">The solr document.</param>
        private static void SetRanking(Model.BusinessModel.SearchV2.Document document, SolrDocument solrDocument)
        {
            var documentTextQueryWeight = solrDocument.GetValue<float?>(SearchIndex.TextQueryWeightFunction);
            var documentDateBoostWeight = solrDocument.GetValue<float?>(SearchIndex.DateBoostFunction);
            var documentBibliometricBoostWeight = solrDocument.GetValue<float?>(SearchIndex.BibliometricBoostFunction);
            var totalBoostWeight = new List<float?> { documentTextQueryWeight, documentDateBoostWeight, documentBibliometricBoostWeight }.Sum() ?? 0;
            if (totalBoostWeight > 0)
            {
                var textQueryWeight = GetBoostFunctionWeight(totalBoostWeight, documentTextQueryWeight);
                var dateBoostWeight = GetBoostFunctionWeight(totalBoostWeight, documentDateBoostWeight);
                var bibliometricBoostWeight = GetBoostFunctionWeight(totalBoostWeight, documentBibliometricBoostWeight);
                var actualBoostFunctionWeights = new Dictionary<string, float>
                {
                   {Ranking.TextQueryWeightFunction, textQueryWeight},
                   {Ranking.DateBoostFunction, dateBoostWeight},
                   {Ranking.BibliometricBoostFunction, bibliometricBoostWeight}
                };
                var sortedBoostFunctionWeights = GetSortedBoostFunctionWeights(actualBoostFunctionWeights);
                document.TextQueryWeight = sortedBoostFunctionWeights[Ranking.TextQueryWeightFunction];
                document.DateBoostWeight = sortedBoostFunctionWeights[Ranking.DateBoostFunction];
                document.BibliometricBoostWeight = sortedBoostFunctionWeights[Ranking.BibliometricBoostFunction];
                var sum = sortedBoostFunctionWeights.Sum(x => x.Value);
                if (sum != 100)
                {
                    var remainder = 100 - sum;
                    foreach (var weight in sortedBoostFunctionWeights)
                    {
                        if (remainder == 0) break;
                        var boostWeightKey = weight.Key;
                        var boostWeightValue = weight.Value;
                        boostWeightValue++;
                        remainder--;
                        if (boostWeightKey.Equals(SearchIndex.TextQueryWeightFunction))
                        {
                            document.TextQueryWeight = boostWeightValue;
                        }
                        else if (boostWeightKey.Equals(SearchIndex.DateBoostFunction))
                        {
                            document.DateBoostWeight = boostWeightValue;
                        }
                        else if (boostWeightKey.Equals(SearchIndex.BibliometricBoostFunction))
                        {
                            document.BibliometricBoostWeight = boostWeightValue;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the boost function weight.
        /// </summary>
        /// <param name="totalBoostWeight">The total boost weight.</param>
        /// <param name="currentBoostWeight">The current boost weight.</param>
        /// <returns>
        /// Returns boost function weight
        /// </returns>
        private static float GetBoostFunctionWeight(float totalBoostWeight, float? currentBoostWeight)
        {
            var calculatedBoostWeight = 0F;
            if (currentBoostWeight.HasValue && currentBoostWeight.Value > 0)
            {
                calculatedBoostWeight = currentBoostWeight.Value * 100 / totalBoostWeight;
            }
            return calculatedBoostWeight;
        }

        /// <summary>
        /// Gets the boost function weight.
        /// </summary>
        /// <param name="boostWeightData">The boost weight.</param>
        /// <returns>
        /// Returns dictionary boost function weight
        /// </returns>
        private static Dictionary<string, int> GetSortedBoostFunctionWeights(Dictionary<string, float> boostWeightData)
        {
            var sortBoostWeight = boostWeightData.OrderByDescending(x => GetReminder(x.Value)).ToDictionary(x => x.Key, x => x.Value);
            var boostWeightDictionary = new Dictionary<string, int>();
            foreach (var boostWeight in sortBoostWeight)
            {
                var calculatedBoostWeight = Convert.ToInt32(Math.Floor((decimal)boostWeight.Value), CultureInfo.InvariantCulture);
                boostWeightDictionary.Add(boostWeight.Key, calculatedBoostWeight);
            }
            return boostWeightDictionary;
        }

        /// <summary>
        /// Gets the boost function weight.
        /// </summary>
        /// <param name="boostWeight">The boost weight.</param>
        /// <returns>
        /// Returns fractional part of boost function weight
        /// </returns>
        private static int GetReminder(float? boostWeight)
        {
            if (boostWeight.HasValue && boostWeight > 0)
            {
                var integerPart = (int)boostWeight;
                var fractional = (Math.Round((double)(boostWeight * 100)) / 100) - integerPart;
                var fractionalExtractedPart = (int)(fractional * 100);
                return fractionalExtractedPart;
            }
            return 0;
        }

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        private void Cleanup()
        {
            _groupMetadata = null;
            Transactions.Clear();
        }

        /// <summary>
        /// Determines whether preferred document is exist in the specified group items.
        /// </summary>
        /// <param name="groupItems">The group items.</param>
        /// <returns>Returns true; if exist otherwise false.</returns>
        private static bool? IsPreferredDocumentExist(ICollection<Model.BusinessModel.SearchV2.Document> groupItems)
        {
            return groupItems != null && groupItems.Any(x => x.IsPreferred.HasValue && x.IsPreferred.Value);
        }


        #endregion
    }
}
