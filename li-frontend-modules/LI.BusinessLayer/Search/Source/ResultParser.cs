using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Search;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Result parser class
    /// </summary>
    public class ResultParser : BusinessBase, IResultParser
    {
        #region Member variables

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        /// <summary>
        /// The source provider.
        /// </summary>
        private readonly ISourceProvider _sourceProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        /// <param name="sourceProvider">The source provider.</param>
        public ResultParser(string subSiteCode, INavigationParser navigationParser, IFeatureAccessProvider featureAccessProvider, ISourceProvider sourceProvider)
        {
            Navigation = new List<NavigationGroup>();
            Sources = new List<SourceItem>();
            _navigationParser = navigationParser;
            _featureAccessProvider = featureAccessProvider;
            _sourceProvider = sourceProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<NavigationGroup> Navigation { get; private set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<SourceItem> Sources { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _navigationParser.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
            _sourceProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationParser.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
            _sourceProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        public void Parse(SolrResult result, int? userId)
        {
            Sources.Clear();
            Navigation.Clear();
            if (result == null) return;
            Count = result.NumberFound;
            ParseDocuments(result);
            ParseNavigation(result, userId);
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        public void ParseNavigation(SolrResult result, int? userId)
        {
            Navigation.Clear();
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.Add(CustomNavigations.SourceHighlightAnnotation, 0);
                _navigationParser.GroupSortingPriority.Add(CustomNavigations.SourceCollection, 1);
                _navigationParser.GroupSortingPriority.Add(LanguageField.GetSourceHfField(UiCultureCode), 2);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.Series, 3);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.LawArea, 4);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.LawAreaDutchBelgium, 4);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.LawAreaFrenchBelgium, 4);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.Publisher, 5);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.IsbnIssn, 6);
                _navigationParser.GroupSortingPriority.Add(SearchIndex.Authors, 7);
            }
            var navigationParseResult = _navigationParser.Parse(result, userId);
            if (userId.HasValue && _featureAccessProvider.IsEnable(userId.Value, FeatureCode.ShowDocumentHighlightedAnnotation))
            {
                ParseFacetQuery(navigationParseResult?.NavigationGroups, result);
                SetDisplayTextFromSolr(navigationParseResult);
            }
            if (navigationParseResult?.NavigationGroups != null && navigationParseResult.NavigationGroups.Count > 0)
            {
                Navigation.AddRange(navigationParseResult.NavigationGroups.OrderBy(n => n.SortingPriority).Select(n => n).ToList());
            }
        }

        /// <summary>
        /// Parses the documents.
        /// </summary>
        /// <param name="result">The result.</param>
        private void ParseDocuments(SolrResult result)
        {
            if (result.Documents == null || result.Documents.Count == 0) return;
            foreach (var document in result.Documents)
            {
                AddSource(document);
            }
        }

        /// <summary>
        /// Adds the source.
        /// </summary>
        /// <param name="document">The document.</param>
        private void AddSource(SolrDocument document)
        {
            var sourceId = document.GetValue<int?>(SearchIndex.SourceId);
            var displayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
            var documentCultureCode = LanguageHelper.GetCultureCode(document, UiCultureCode);
            var sourceType = document.GetValue<string>(SearchIndex.SourceType);
            var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
            var authors = document.GetValue<string[]>(SearchIndex.Authors);
            var source = new SourceItem
            {
                Id = sourceId ?? 0,
                Title = document.GetValue<string>(LanguageField.GetPrimaryTitleField(documentCultureCode)),
                DisplayCode = displayCode,
                PublisherName = document.GetValue<string>(SearchIndex.Publisher),
                DocumentId = document.GetValue<string>(SearchIndex.Id),
                Summary = document.GetValue<string>(LanguageField.GetSummaryTextField(documentCultureCode)),
                LawAreas = document.GetValue<string[]>(LanguageField.GetLawAreaField(documentCultureCode)),
                IssueYear = document.GetValue<string>(SearchIndex.IssueYear),
                IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn),
                Authors = authors,
                SourceType = sourceType,
                PublicationYear = datePublication?.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture),
                ResultDocumentType = string.Equals(document.GetValue<string[]>(SearchIndex.DocumentVisibility)?.FirstOrDefault(), DocumentVisibility.Catalog, StringComparison.OrdinalIgnoreCase) ? ResultDocumentType.Catalog : ResultDocumentType.Source
            };
            if (authors.HasItem())
            {
                source.AuthorText = string.Join("; ", authors);
            } 
            var hasOriginalSourceUrl = !string.IsNullOrWhiteSpace(SpecialFeatureLinkGenerator.GetValue(document.GetValue<string[]>(SearchIndex.SpecialFeatures), SpecialFeatureLinkType.SourceExtern));
            var url = document.GetValue<string>(SearchIndex.Url);
            var sourceTypes = SourceUtility.GetSourceTypes(document.GetValue<string[]>(LanguageField.GetSourceHfField(documentCultureCode)));
            if (sourceTypes.HasItem())
            {
                source.SourceTypes.AddRange(sourceTypes);
            }
            if (string.Equals(sourceType, SourceType.Journal, StringComparison.Ordinal))
            {
                var issueNumber = document.GetValue<string>(SearchIndex.IssueNumber);
                if (!string.IsNullOrWhiteSpace(issueNumber) && datePublication.HasValue)
                {
                    source.IssueNumber = issueNumber;
                    source.FormattedIssueNumber = IssueNumber.Format(issueNumber);
                    source.PublicationDate = datePublication.Value.ToUniversalTime();
                    source.FormattedPublicationDate = CultureHelper.GetShortDate(UiCultureCode, datePublication.Value.ToUniversalTime());
                }
            }

            if (string.Equals(source.ResultDocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase))
            {
                source.PermalinkUrl = DocumentUtility.GetDocumentUrl(document.GetValue<string>(SearchIndex.Id));
            }

            if (!hasOriginalSourceUrl && SourceUtility.IsSearchableSource(url))
            {
                source.AllowSearch = true;
            }
            else
            {
                source.ShowDocument = true;
            }

            Sources.Add(source);
        }

        /// <summary>
        /// Sets the display text from solr.
        /// </summary>
        /// <param name="navigationParseResult">The navigation Parse Result.</param>
        private void SetDisplayTextFromSolr(NavigationParseResult navigationParseResult)
        {
            var navigationItems = navigationParseResult.NavigationGroups.FirstOrDefault(x => x.Field == CustomNavigations.SourceHighlightAnnotation)?.NavigationItems;
            if (navigationItems != null && navigationItems.Count > 0)
            {
                var sourceIds = navigationItems.Select(x => Convert.ToInt32(x.Value, CultureInfo.InvariantCulture)).ToList();
                var solrDocuments = _sourceProvider.GetSourceDetails(sourceIds);
                if (solrDocuments != null && solrDocuments.Count > 0)
                {
                    foreach (var item in navigationItems)
                    {
                        var document = solrDocuments.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == Convert.ToInt32(item.Value, CultureInfo.InvariantCulture));
                        if (document != null)
                        {
                            var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(source))
                            {
                                item.DisplayText = source;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Parses the facet query.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetQuery(ICollection<NavigationGroup> navigationGroups, SolrResult result)
        {
            if (result != null && result.FacetQueries.HasItem())
            {
                var sourceHighlightAnnotationFacetData = result.FacetQueries.Where(item => item.Key.StartsWith(CustomNavigations.SourceHighlightAnnotation, StringComparison.OrdinalIgnoreCase) && item.Value > 0).Select(item => item).ToList();
                if (sourceHighlightAnnotationFacetData.HasItem())
                {
                    var navigationGroup = new NavigationGroup
                    {
                        Field = CustomNavigations.SourceHighlightAnnotation,
                        SortingPriority = GetGroupSortingPriority(CustomNavigations.SourceHighlightAnnotation),
                        NavigationItems = new List<NavigationItem>()
                    };
                    foreach (var item in sourceHighlightAnnotationFacetData)
                    {
                        var data = item.Key.ToList("|");
                        if (data.Count == 2)
                        {
                            navigationGroup.NavigationItems.Add(new NavigationItem
                            {
                                Value = data[1],
                                Count = item.Value,
                            });
                        }
                    }
                    if (navigationGroup.NavigationItems.Count > 0)
                    {
                        navigationGroups.Add(navigationGroup);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the group sorting priority.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        private double GetGroupSortingPriority(string value)
        {
            var priority = 9999999;
            if (!string.IsNullOrWhiteSpace(value) && _navigationParser.GroupSortingPriority != null && _navigationParser.GroupSortingPriority.ContainsKey(value))
            {
                priority = _navigationParser.GroupSortingPriority[value];
            }
            return priority;
        }

        #endregion
    }
}
