using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Resources.Localization;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureProvider" />
    public class SpecialFeatureProvider : BusinessBase, ISpecialFeatureProvider
    {
        #region Member variables

        /// <summary>
        /// The special feature client
        /// </summary>
        private readonly ISpecialFeatureClient _specialFeatureClient;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        /// <summary>
        /// The document special features
        /// </summary>
        private IDictionary<string, ICollection<SpecialFeatureLink>> _documentSpecialFeatures;

        /// <summary>
        /// The top results
        /// </summary>
        private ICollection<Data.TopResult> _topResults;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureClient">The special feature client.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        public SpecialFeatureProvider(string subSiteCode, ISpecialFeatureClient specialFeatureClient, IFeatureAccessProvider featureAccessProvider)
        {
            SolrDocuments = new List<SolrDocument>();
            _specialFeatureClient = specialFeatureClient;
            _featureAccessProvider = featureAccessProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents.
        /// </value>
        public ICollection<SolrDocument> SolrDocuments { get; }

        /// <summary>
        /// Gets or sets a value indicating whether it is with filter query.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it is with filter query; otherwise, <c>false</c>.
        /// </value>
        public bool WithFilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the display type of the link.
        /// </summary>
        /// <value>
        /// The display type of the link.
        /// </value>
        public string LinkDisplayType { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string LinkAction { get; set; }

        /// <summary>
        /// Gets or sets the extended result.
        /// </summary>
        /// <value>
        /// The extended result.
        /// </value>
        public ExtendedResult ExtendedResult { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _specialFeatureClient.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureClient.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            SolrDocuments.Clear();
            WithFilterQuery = false;
            LinkDisplayType = string.Empty;
            ExtendedResult = null;
            LinkAction = null;
            UserId = 0;
            _topResults = null;
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <returns>Returns special features</returns>
        public IDictionary<string, ICollection<SpecialFeatureLink>> GetSpecialFeatures()
        {
            if (SolrDocuments.HasItem())
            {
                GenerateSpecialFeatures();
                if (_documentSpecialFeatures.HasItem())
                {
                    var specialFeatureReferenceRequest = GetSpecialFeatureReferenceRequest();
                    if (specialFeatureReferenceRequest.HasItem())
                    {
                        var documentReferenceLinks = GetSpecialFeature(specialFeatureReferenceRequest);
                        AddNewSpecialFeatureLinks(documentReferenceLinks);
                    }
                    FinalizeSpecialFeatures();
                    return _documentSpecialFeatures;
                }
            }
            return new Dictionary<string, ICollection<SpecialFeatureLink>>();
        }

        /// <summary>
        /// Gets the version link special feature for documents.
        /// </summary>
        /// <returns>
        /// Returns version link special feature for documents.
        /// </returns>
        public IDictionary<string, ICollection<SpecialFeatureLink>> GetVersionLinkSpecialFeatures()
        {
            Dictionary<string, ICollection<SpecialFeatureLink>> versionLinkSpecialFeatureDocuments = null;
            _topResults = GetTopResults();
            var versionLinkDates = GetVersionLinkDates(ExtendedResult);
            if (SolrDocuments.HasItem())
            {
                versionLinkSpecialFeatureDocuments = new Dictionary<string, ICollection<SpecialFeatureLink>>();
                foreach (var solrDocument in SolrDocuments)
                {
                    var documentVersionLinkSpecialFeatures = GetVersionLinkSpecialFeatures(solrDocument, versionLinkDates);
                    if (documentVersionLinkSpecialFeatures != null && documentVersionLinkSpecialFeatures.Count > 0)
                    {
                        versionLinkSpecialFeatureDocuments.Add(solrDocument.GetValue<string>(SearchIndex.Id), documentVersionLinkSpecialFeatures);
                    }
                }
            }
            return versionLinkSpecialFeatureDocuments;
        }

        /// <summary>
        /// Finalizes the special features.
        /// </summary>
        private void FinalizeSpecialFeatures()
        {
            ExcludeSpecialFeatures();
            TuneSpecialFeatureLabel();
            SortSpecialFeatures();
        }

        /// <summary>
        /// Excludes the special features.
        /// </summary>
        private void ExcludeSpecialFeatures()
        {
            var excludedSpecialFeature = GetExcludeSpecialFeature();
            if (!string.IsNullOrWhiteSpace(excludedSpecialFeature))
            {
                foreach (var documentSpecialFeatureValue in _documentSpecialFeatures.Select(x => x.Value))
                {
                    if (documentSpecialFeatureValue != null && documentSpecialFeatureValue.Count > 0)
                    {
                        var refinedSpecialFeatures = documentSpecialFeatureValue.ToList();
                        var affectedSpecialFeatures = refinedSpecialFeatures.RemoveAll(x => string.Equals(excludedSpecialFeature, x.Name, StringComparison.OrdinalIgnoreCase));
                        if (affectedSpecialFeatures > 0)
                        {
                            documentSpecialFeatureValue.Clear();
                            documentSpecialFeatureValue.AddRange(refinedSpecialFeatures);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the exclude special feature.
        /// </summary>
        /// <returns>Return exclude special feature</returns>
        private string GetExcludeSpecialFeature()
        {
            string excludedSpecialFeature = null;
            if (UserId > 0 && !_featureAccessProvider.IsEnable(UserId, FeatureCode.SpecialFeatureMentions))
            {
                excludedSpecialFeature = SpecialFeatureLinkType.Mentions;
            }
            return excludedSpecialFeature;
        }

        /// <summary>
        /// Generates the special features.
        /// </summary>
        private void GenerateSpecialFeatures()
        {
            _documentSpecialFeatures = new Dictionary<string, ICollection<SpecialFeatureLink>>();
            var solrDocuments = SolrDocuments.Where(solrDocument => solrDocument.GetValue<string[]>(SearchIndex.SpecialFeatures).HasItem()).ToList();
            if (solrDocuments.HasItem())
            {
                foreach (var solrDocument in solrDocuments)
                {
                    var specialFeatures = SpecialFeatureLinkGenerator.Generate(solrDocument, LinkDisplayType, LinkAction, WithFilterQuery, UiCultureCode);
                    if (specialFeatures.HasItem())
                    {
                        _documentSpecialFeatures.Add(solrDocument.GetValue<string>(SearchIndex.Id), specialFeatures);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the version link special features.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <param name="versionLinkDates">The version link dates.</param>
        /// <returns>
        /// Returns version link special features
        /// </returns>
        private ICollection<SpecialFeatureLink> GetVersionLinkSpecialFeatures(SolrDocument solrDocument, ICollection<DateTime> versionLinkDates)
        {
            var documentVersionLinks = new List<SpecialFeatureLink>();
            if (IsPreferredResult(solrDocument) && versionLinkDates?.Count > 0)
            {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var versionLinkDate in versionLinkDates)
                {
                    if (ValidateVersionDate(solrDocument, versionLinkDate))
                    {
                        var versionLinkSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.NederlandVersionLink, LinkDisplayType, UiCultureCode);
                        if (versionLinkSpecialFeature != null)
                        {
                            versionLinkSpecialFeature.LabelOnSearchResultPage = string.Format(CultureInfo.InvariantCulture, versionLinkSpecialFeature.LabelOnSearchResultPage, CultureHelper.GetShortDate(UiCultureCode, versionLinkDate));
                            versionLinkSpecialFeature.Url = GetLawVersionDateUrl(solrDocument.GetValue<string>(SearchIndex.Url), versionLinkDate);
                            documentVersionLinks.Add(versionLinkSpecialFeature);
                        }
                    }
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            }
            return documentVersionLinks;
        }

        /// <summary>
        /// Gets the top results.
        /// </summary>
        /// <returns>
        /// Returns top results from extended results
        /// </returns>
        private ICollection<Data.TopResult> GetTopResults()
        {
            return ExtendedResult?.TopResults != null && ExtendedResult.TopResults.Count > 0
                ? ExtendedResult.TopResults.Where(t => !string.IsNullOrWhiteSpace(t.Filter)).Select(t => new Data.TopResult(t.Filter) { Id = t.Id }).ToList()
                : new List<Data.TopResult>();
        }

        /// <summary>
        /// Determines whether the specified document is preferred result or not.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns true if it is preferred result otherwise false.
        /// </returns>
        private bool IsPreferredResult(SolrDocument document)
        {
            return _topResults != null && _topResults.Count > 0 && _topResults.Any(topResult => topResult.IsMatch(document));
        }

        /// <summary>
        /// Validates the version date.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="versionDate">The version date.</param>
        /// <returns>
        /// Returns true if version date is valid
        /// </returns>
        private static bool ValidateVersionDate(SolrDocument document, DateTime versionDate)
        {
            var isValidVersionDate = false;
            var dateEnactmentSolr = document.GetValue<DateTime?>(SearchIndex.DateEnactment);
            var dateWithdrawalSolr = document.GetValue<DateTime?>(SearchIndex.DateWithdrawal);
            DateTime? enactmentDate = null;
            DateTime? withdrawalDate = null;
            if (dateEnactmentSolr.HasValue)
            {
                enactmentDate = dateEnactmentSolr.Value.ToUniversalTime();
            }
            if (dateWithdrawalSolr.HasValue)
            {
                withdrawalDate = dateWithdrawalSolr.Value.ToUniversalTime();
            }
            if (enactmentDate.HasValue && enactmentDate.Value.Subtract(versionDate).TotalDays <= 0 && (!withdrawalDate.HasValue || withdrawalDate.Value.Subtract(versionDate).TotalDays > 0))
            {
                const string minEffectiveDate = ConfigurationParameter.MinEffectiveDate;
                var minEffectiveDateFormatted = DateTime.ParseExact(minEffectiveDate, DateFormat.YearMonthDay, CultureInfo.InvariantCulture);
                if (minEffectiveDateFormatted != DateTime.MinValue && minEffectiveDateFormatted.Subtract(versionDate).TotalDays < 0)
                {
                    isValidVersionDate = true;
                }
            }
            return isValidVersionDate;
        }

        /// <summary>
        /// Gets the law version date URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="versionDate">The version date.</param>
        /// <returns>
        /// Returns version link url
        /// </returns>
        private static string GetLawVersionDateUrl(string url, DateTime versionDate)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                //Don't change date format according to culture as it is used in external URL
                var formattedDate = string.Format(CultureInfo.InvariantCulture, "/geldigheidsdatum_{0}", versionDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
                var formattedDateRegex = new Regex("(?<dateparam>/geldigheidsdatum_\\d{2}-\\d{2}-\\d{4})", RegexOptions.None, TimeSpan.FromSeconds(60));
                var matches = formattedDateRegex.Matches(url);
                if (matches.Count > 0)
                {
                    url = ReplaceUrl(url, matches, formattedDate, "dateparam");
                }
                else
                {
                    var dateRegex = new Regex("(?<date>/\\d{4}-\\d{2}-\\d{2})", RegexOptions.None, TimeSpan.FromSeconds(60));
                    var dateMatches = dateRegex.Matches(url);
                    var newUrl = url.Contains("#") ? url.Substring(0, url.LastIndexOf("#", StringComparison.OrdinalIgnoreCase)) + formattedDate + url.Substring(url.LastIndexOf("#", StringComparison.OrdinalIgnoreCase)) : url + formattedDate;
                    url = dateMatches.Count > 0
                        ? ReplaceUrl(url, dateMatches, formattedDate, "date")
                        : newUrl;
                }
            }
            return url;
        }

        /// <summary>
        /// Replaces the URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="matches">The matches.</param>
        /// <param name="formattedDate">The formatted date.</param>
        /// <param name="dateGroup">The date group.</param>
        /// <returns>
        /// Returns replace url
        /// </returns>
        private static string ReplaceUrl(string url, IEnumerable matches, string formattedDate, string dateGroup)
        {
            foreach (Match mt in matches)
            {
                var param = mt.Groups[dateGroup];
                if (!string.IsNullOrWhiteSpace(param?.Value))
                {
                    url = url.Replace(param.Value, formattedDate);
                }
            }
            return url;
        }

        /// <summary>
        /// Gets the special feature reference request.
        /// </summary>
        /// <returns>Returns special feature reference request objects.</returns>
        private ICollection<SpecialFeatureReferenceRequest> GetSpecialFeatureReferenceRequest()
        {
            var specialFeatureReferenceRequest = new List<SpecialFeatureReferenceRequest>();
            foreach (var specialFeature in _documentSpecialFeatures.Where(x => x.Value.HasItem() && x.Value.Any(y => string.Equals(y.Action, SpecialFeatureLinkAction.Dependency, StringComparison.OrdinalIgnoreCase))))
            {
                var documentSpecialFeatureLinks = specialFeature.Value.Where(x => string.Equals(x.Action, SpecialFeatureLinkAction.Dependency, StringComparison.OrdinalIgnoreCase)).ToList();
                foreach (var specialFeatureLink in documentSpecialFeatureLinks)
                {
                    if (!string.IsNullOrWhiteSpace(specialFeatureLink.KeyParameter) && specialFeatureLink.KeyParameterValues.HasItem())
                    {
                        AddSpecialFeatureInGroup(specialFeatureReferenceRequest, specialFeatureLink, specialFeature.Key);
                    }
                    specialFeature.Value.Remove(specialFeatureLink);
                }
            }
            return specialFeatureReferenceRequest;
        }

        /// <summary>
        /// Adds the special feature in group.
        /// </summary>
        /// <param name="specialFeatureReferenceRequest">The special feature reference request.</param>
        /// <param name="specialFeatureLink">The special feature link.</param>
        /// <param name="documentId">The document identifier.</param>
        private static void AddSpecialFeatureInGroup(ICollection<SpecialFeatureReferenceRequest> specialFeatureReferenceRequest, SpecialFeatureLink specialFeatureLink, string documentId)
        {
            if (!IsAnyMatchingSpecialFeatureReferenceGroupExist(specialFeatureReferenceRequest, specialFeatureLink))
            {
                CreateSpecialFeatureReferenceGroup(specialFeatureReferenceRequest, specialFeatureLink);
            }
            specialFeatureReferenceRequest.FirstOrDefault(x => IsSpecialFeatureReferenceGroupExists(x, specialFeatureLink))?.SpecialFeatureDocumentReference.Add(GetSpecialFeatureRequest(specialFeatureLink, documentId));
        }

        /// <summary>
        /// Determines whether is there matching special feature reference group exists or not.
        /// </summary>
        /// <param name="specialFeatureReferenceRequest">The special feature reference request.</param>
        /// <param name="specialFeatureLink">The special feature link.</param>
        /// <returns>
        ///   <c>true</c> if there is matching special feature reference group exists; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSpecialFeatureReferenceGroupExists(SpecialFeatureReferenceRequest specialFeatureReferenceRequest, SpecialFeatureLink specialFeatureLink)
        {
            return string.Equals(specialFeatureReferenceRequest.SpecialFeatureName, specialFeatureLink.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(specialFeatureReferenceRequest.KeyParameter, specialFeatureLink.KeyParameter, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the special feature request.
        /// </summary>
        /// <param name="specialFeatureLink">The special feature link.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns special feature request.
        /// </returns>
        private static SpecialFeatureRequest GetSpecialFeatureRequest(SpecialFeatureLink specialFeatureLink, string documentId)
        {
            var specialFeatureRequest = new SpecialFeatureRequest { DocumentId = documentId };
            specialFeatureRequest.KeyParameterValues.AddRange(specialFeatureLink.KeyParameterValues);
            return specialFeatureRequest;
        }

        /// <summary>
        /// Determines whether is there any matching special feature reference group exist or not.
        /// </summary>
        /// <param name="specialFeatureReferenceRequest">The special feature reference request.</param>
        /// <param name="specialFeatureLink">The special feature link.</param>
        /// <returns>
        ///   <c>true</c> if there is any matching special feature reference group exist otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAnyMatchingSpecialFeatureReferenceGroupExist(IEnumerable<SpecialFeatureReferenceRequest> specialFeatureReferenceRequest, SpecialFeatureLink specialFeatureLink)
        {
            return specialFeatureReferenceRequest.Any(x => IsSpecialFeatureReferenceGroupExists(x, specialFeatureLink));
        }

        /// <summary>
        /// Creates the special feature reference group.
        /// </summary>
        /// <param name="specialFeatureReferenceRequest">The special feature reference request.</param>
        /// <param name="specialFeatureLink">The special feature link.</param>
        private static void CreateSpecialFeatureReferenceGroup(ICollection<SpecialFeatureReferenceRequest> specialFeatureReferenceRequest, SpecialFeatureLink specialFeatureLink)
        {
            specialFeatureReferenceRequest.Add(new SpecialFeatureReferenceRequest { SpecialFeatureName = specialFeatureLink.Name, KeyParameter = specialFeatureLink.KeyParameter });
        }

        /// <summary>
        /// Gets document-wise new special feature.
        /// </summary>
        /// <param name="specialFeatureReferences">The special feature references.</param>
        /// <returns>Returns document-wise new special feature.</returns>
        private IEnumerable<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>> GetSpecialFeature(ICollection<SpecialFeatureReferenceRequest> specialFeatureReferences)
        {
            var newSpecialFeatureLinks = new List<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>>();
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
            foreach (var specialFeatureReference in specialFeatureReferences)
            {
                if (specialFeatureReference.SpecialFeatureDocumentReference.HasItem())
                {
                    var dictionary = specialFeatureReference.SpecialFeatureDocumentReference.ToDictionary(specialFeature => specialFeature.DocumentId, specialFeature => specialFeature.KeyParameterValues);
                    var requestUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SpecialFeatureRequestUrl, SubSiteCode);
                    var specialFeatureLookupRequest = new SpecialFeatureLookupContent
                    {
                        Field = string.Join("|", specialFeatureReference.SpecialFeatureName, specialFeatureReference.KeyParameter),
                        Value = JsonConvert.SerializeObject(dictionary)
                    };
                    var response = _specialFeatureClient.GetSpecialFeatures(requestUrl, specialFeatureLookupRequest);
                    if (response != null && response.Count > 0)
                    {
                        newSpecialFeatureLinks.Add(response);
                    }
                }
            }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            return newSpecialFeatureLinks;
        }

        /// <summary>
        /// Adds the new special feature links.
        /// </summary>
        /// <param name="documentReferenceLinks">The document reference links.</param>
        private void AddNewSpecialFeatureLinks(IEnumerable<Dictionary<string, ICollection<SpecialFeatureReferenceResponse>>> documentReferenceLinks)
        {
            foreach (var documentReferenceLink in documentReferenceLinks)
            {
                foreach (var referenceLink in documentReferenceLink)
                {
                    if (!string.IsNullOrWhiteSpace(referenceLink.Key) && referenceLink.Value.HasItem() && _documentSpecialFeatures.Keys.Contains(referenceLink.Key))
                    {
                        var specialFeatures = _documentSpecialFeatures.FirstOrDefault(x => string.Equals(x.Key, referenceLink.Key, StringComparison.OrdinalIgnoreCase));
                        foreach (var newSpecialFeatureLink in referenceLink.Value)
                        {
                            if (newSpecialFeatureLink != null)
                            {
                                var specialFeatureReference = SpecialFeatureLinkGenerator.Get(newSpecialFeatureLink.Name, LinkDisplayType, UiCultureCode);
                                if (specialFeatureReference != null)
                                {
                                    if (WithFilterQuery)
                                    {
                                        specialFeatureReference.FilterQuery = newSpecialFeatureLink.FilterQuery;
                                    }
                                    specialFeatures.Value.Add(specialFeatureReference);
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the version link dates.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <returns>
        /// Returns dates for version link
        /// </returns>
        private static ICollection<DateTime> GetVersionLinkDates(ExtendedResult extendedResult)
        {
            var versionLinkDates = new List<DateTime>();
            if (extendedResult?.QueryTerms != null && extendedResult.QueryTerms.Count > 0)
            {
                var dateFilters = extendedResult.QueryTerms.Where(x => string.Equals(x.Id, "DD_DATE", StringComparison.OrdinalIgnoreCase) && x.Concepts != null && x.Concepts.Count > 0).Select(x => x.Concepts.First().Term).Distinct().ToList();
                if (dateFilters.Count > 0)
                {
                    var convertedDates = dateFilters.Select(ConvertToDate).ToList();
                    versionLinkDates.AddRange(convertedDates.Where(x => x.HasValue).Select(x => x.Value).ToList());
                }
            }
            return versionLinkDates;
        }

        /// <summary>
        /// Converts to date.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns date if success; otherwise null
        /// </returns>
        private static DateTime? ConvertToDate(string value)
        {
            return DateTime.TryParseExact(value.ToString(CultureInfo.InvariantCulture), DateFormat.SolrDateConcept, CultureInfo.InvariantCulture, DateTimeStyles.None, out var output) ? (DateTime?)output : null;
        }

        /// <summary>
        /// Sorts the special feature.
        /// </summary>
        private void SortSpecialFeatures()
        {
            foreach (var documentSpecialFeatureValue in _documentSpecialFeatures.Select(x => x.Value))
            {
                var sortedSpecialFeatureLinks = new List<SpecialFeatureLink>();
                sortedSpecialFeatureLinks.AddRange(string.Equals(LinkDisplayType, DocumentLinkDisplayType.Result, StringComparison.OrdinalIgnoreCase) ? documentSpecialFeatureValue.Where(x => !string.Equals(x.Name, SpecialFeatureLinkType.LawReference, StringComparison.OrdinalIgnoreCase)).OrderBy(x => x.SortingPriority).ToList() : documentSpecialFeatureValue.OrderBy(x => x.SortingPriority).ToList());
                documentSpecialFeatureValue.Clear();
                documentSpecialFeatureValue.AddRange(sortedSpecialFeatureLinks);
            }
        }

        /// <summary>
        /// Tunes the law comment label.
        /// </summary>
        private void TuneSpecialFeatureLabel()
        {
            var eligibleSpecialFeatures = new List<string> { SpecialFeatureLinkType.LawComment };
            var isApplyLabelChangeToLawNavigatorSpecialFeature = _featureAccessProvider.IsEnable(UserId, FeatureCode.ApplyInViewLabelChanges);
            if (isApplyLabelChangeToLawNavigatorSpecialFeature)
            {
                eligibleSpecialFeatures.Add(SpecialFeatureLinkType.LawNavigator);
            }
            var eligibleSpecialFeatureDocuments = _documentSpecialFeatures.Where(x => x.Value.Any(y => eligibleSpecialFeatures.ContainsWithoutCase(y.Name))).ToList();
            if (eligibleSpecialFeatureDocuments.Count > 0)
            {
                var lawCommentByArticleLabel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawCommentByArticle, UiCultureCode);
                var specialFeatureLawInViewLabel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureLawInView, UiCultureCode);
                var specialFeatureTooltipLawInViewLabel = TextResourceManager.GetResource(TextResourceKeys.SpecialFeatureTooltipLawInView, UiCultureCode);
                foreach (var specialFeatureDocument in eligibleSpecialFeatureDocuments)
                {
                    if (specialFeatureDocument.Key != null && specialFeatureDocument.Value != null && specialFeatureDocument.Value.Count > 0)
                    {
                        if (isApplyLabelChangeToLawNavigatorSpecialFeature && specialFeatureDocument.Value.Any(y => string.Equals(y.Name, SpecialFeatureLinkType.LawNavigator, StringComparison.OrdinalIgnoreCase)))
                        {
                            var lawNavigatorSpecialFeature = specialFeatureDocument.Value.FirstOrDefault(x => string.Equals(x.Name, SpecialFeatureLinkType.LawNavigator, StringComparison.OrdinalIgnoreCase));
                            SetLawNavigatorLabels(lawNavigatorSpecialFeature, specialFeatureLawInViewLabel, specialFeatureTooltipLawInViewLabel);
                        }
                        if (specialFeatureDocument.Value.Any(y => string.Equals(y.Name, SpecialFeatureLinkType.LawComment, StringComparison.OrdinalIgnoreCase)))
                        {
                            var solrDocument = SolrDocuments.FirstOrDefault(x => string.Equals(specialFeatureDocument.Key, x.GetValue<string>(SearchIndex.Id), StringComparison.OrdinalIgnoreCase));
                            if (solrDocument != null && !IsLaw(solrDocument))
                            {
                                var lawCommentSpecialFeature = specialFeatureDocument.Value.FirstOrDefault(x => string.Equals(x.Name, SpecialFeatureLinkType.LawComment, StringComparison.OrdinalIgnoreCase));
                                SetLawCommentLabels(lawCommentSpecialFeature, lawCommentByArticleLabel);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether the specified document is law.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        ///   <c>true</c> if the specified document is law; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsLaw(SolrDocument document)
        {
            return string.Equals(document.GetValue<string>(SearchIndex.LawDocumentType), LawDocumentType.NLLaw, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(document.GetValue<string>(SearchIndex.LawId));
        }

        /// <summary>
        /// Sets the law navigator labels.
        /// </summary>
        /// <param name="lawNavigatorSpecialFeature">The law navigator special feature.</param>
        /// <param name="specialFeatureLawInViewLabel">The special feature law InView label.</param>
        /// <param name="specialFeatureTooltipLawInViewLabel">The special feature tooltip law InView label.</param>
        private static void SetLawNavigatorLabels(SpecialFeatureLink lawNavigatorSpecialFeature, string specialFeatureLawInViewLabel, string specialFeatureTooltipLawInViewLabel)
        {
            if (lawNavigatorSpecialFeature != null)
            {
                lawNavigatorSpecialFeature.LabelOnFilterPanel = specialFeatureLawInViewLabel;
                lawNavigatorSpecialFeature.LabelOnSearchResultPage = specialFeatureLawInViewLabel;
                lawNavigatorSpecialFeature.Tooltip = specialFeatureTooltipLawInViewLabel;
            }
        }

        /// <summary>
        /// Sets the law comment labels.
        /// </summary>
        /// <param name="lawCommentSpecialFeature">The law comment special feature.</param>
        /// <param name="lawCommentByArticleLabel">The law comment by article label.</param>
        private static void SetLawCommentLabels(SpecialFeatureLink lawCommentSpecialFeature, string lawCommentByArticleLabel)
        {
            if (lawCommentSpecialFeature != null)
            {
                lawCommentSpecialFeature.LabelOnSearchResultPage = lawCommentByArticleLabel;
                lawCommentSpecialFeature.LabelOnFilterPanel = lawCommentByArticleLabel;
            }
        }

        #endregion
    }
}
