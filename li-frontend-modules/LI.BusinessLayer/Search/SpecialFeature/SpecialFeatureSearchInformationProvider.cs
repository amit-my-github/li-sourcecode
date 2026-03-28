using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search information provider.
    /// </summary>
    public class SpecialFeatureSearchInformationProvider : BusinessBase, ISpecialFeatureSearchInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The special feature document information provider
        /// </summary>
        private readonly ISpecialFeatureDocumentInformationProvider _specialFeatureDocumentInformationProvider;

        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;

        /// <summary>
        /// The alternative publication provider
        /// </summary>
        private readonly IAlternativePublicationProvider _alternativePublicationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureSearchInformationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureDocumentInformationProvider">The special feature document information provider.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        /// <param name="alternativePublicationProvider">The alternative publication provider.</param>
        public SpecialFeatureSearchInformationProvider(string subSiteCode, ISpecialFeatureDocumentInformationProvider specialFeatureDocumentInformationProvider, ISpecialFeatureProvider specialFeatureProvider, IAlternativePublicationProvider alternativePublicationProvider)
        {
            _specialFeatureDocumentInformationProvider = specialFeatureDocumentInformationProvider;
            _specialFeatureProvider = specialFeatureProvider;
            _alternativePublicationProvider = alternativePublicationProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the special feature search.
        /// </summary>
        /// <value>
        /// The special feature search.
        /// </value>
        public SpecialFeatureSearch SpecialFeatureSearch { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether prevent metadata.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent metadata; otherwise, <c>false</c>.
        /// </value>
        public bool PreventMetadata { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _specialFeatureDocumentInformationProvider.SubSiteCode = subSiteCode;
            _specialFeatureProvider.SubSiteCode = subSiteCode;
            _alternativePublicationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureDocumentInformationProvider.UiCultureCode = uiCultureCode;
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
            _alternativePublicationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the information.
        /// </summary>
        /// <returns>
        /// Returns cross reference search data
        /// </returns>
        public SpecialFeatureSearchData GetInformation()
        {
            SpecialFeatureSearchData specialFeatureSearchData = null;
            var solrDocument = GetDocument();
            if (solrDocument != null)
            {
                specialFeatureSearchData = GetSpecialFeatureSearchData(solrDocument);
                SetSpecialFeature(specialFeatureSearchData, solrDocument);
                SetOtherInformation(specialFeatureSearchData, solrDocument);
                SetSpecialFeatureQuery(specialFeatureSearchData);
            }
            return specialFeatureSearchData;
        }
        
        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            SpecialFeatureSearch = null;
            UserId = 0;
            CompanyId = 0;
        }
        
        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>Returns solr document.</returns>
        private SolrDocument GetDocument()
        {
            _specialFeatureDocumentInformationProvider.Reset();
            _specialFeatureDocumentInformationProvider.UserId = UserId;
            _specialFeatureDocumentInformationProvider.CompanyId = CompanyId;
            return _specialFeatureDocumentInformationProvider.GetDocumentInformation(SpecialFeatureSearch?.DocumentId);
        }

        /// <summary>
        /// Gets the special feature search data.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Returns special feature search data.</returns>
        private SpecialFeatureSearchData GetSpecialFeatureSearchData(SolrDocument document)
        {
            var specialFeatureSearchData = new SpecialFeatureSearchData
            {
                DocumentId = SpecialFeatureSearch.DocumentId,
                DocumentTitle = document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode)),
                IsLaw = string.Equals(document.GetValue<string>(SearchIndex.LawDocumentType), LawDocumentType.NLLaw, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(document.GetValue<string>(SearchIndex.LawId))
            };
            var parlDossierNumbers = document.GetValue<string[]>(SearchIndex.ParlDossierNumber);
            if (parlDossierNumbers != null)
            {
                var validParliamentDossierNumbers = parlDossierNumbers.Where(item => !string.IsNullOrWhiteSpace(item) && DocumentUtility.IsValidDocumentMetadata(item)).ToList();
                if (validParliamentDossierNumbers.HasItem())
                {
                    specialFeatureSearchData.ParliamentDossierNumbers.AddRange(validParliamentDossierNumbers);
                }
            }
            var queryStringGenerator = new QueryStringGenerator { OpenFrom = "PHResults" };
            specialFeatureSearchData.DocumentUrl = "documents/" + specialFeatureSearchData.DocumentId + queryStringGenerator.Generate();
            return specialFeatureSearchData;
        }

        /// <summary>
        /// Sets the special feature.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        /// <param name="solrDocument">The solr document.</param>
        private void SetSpecialFeature(SpecialFeatureSearchData specialFeatureSearchData, SolrDocument solrDocument)
        {
            var specialFeatures = GetSpecialFeatures(solrDocument);
            if (specialFeatures.HasItem())
            {
                specialFeatureSearchData.SpecialFeatureLinks.Clear();
                specialFeatureSearchData.SpecialFeatureLinks.AddRange(specialFeatures);
            }
            specialFeatureSearchData.CurrentSpecialFeatureLink = GetCurrentSpecialFeatureLink(specialFeatureSearchData);
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="solrDocument">The solr document.</param>
        /// <returns>Returns special features from document.</returns>
        private ICollection<SpecialFeatureLink> GetSpecialFeatures(SolrDocument solrDocument)
        {
            var specialFeatures = new List<SpecialFeatureLink>();
            if (solrDocument != null)
            {
                _specialFeatureProvider.Reset();
                _specialFeatureProvider.SolrDocuments.Add(solrDocument);
                _specialFeatureProvider.WithFilterQuery = true;
                _specialFeatureProvider.LinkDisplayType = DocumentLinkDisplayType.Filter;
                _specialFeatureProvider.UserId = UserId;
                var documentSpecialFeatures = _specialFeatureProvider.GetSpecialFeatures();
                if (documentSpecialFeatures.HasItem())
                {
                    var currentSpecialFeatures = documentSpecialFeatures.FirstOrDefault(x => string.Equals(solrDocument.GetValue<string>(SearchIndex.Id), x.Key, StringComparison.Ordinal) && x.Value.HasItem()).Value;
                    if (currentSpecialFeatures.HasItem())
                    {
                        specialFeatures.AddRange(currentSpecialFeatures);
                    }
                }
            }
            return specialFeatures;
        }

        /// <summary>
        /// Gets the current special feature link.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        /// <returns>Returns current special feature.</returns>
        private SpecialFeatureLink GetCurrentSpecialFeatureLink(SpecialFeatureSearchData specialFeatureSearchData)
        {
            SpecialFeatureLink specialFeature = null;
            if (specialFeatureSearchData.SpecialFeatureLinks != null && specialFeatureSearchData.SpecialFeatureLinks.Count == 1)
            {
                specialFeature = specialFeatureSearchData.SpecialFeatureLinks.First();
            }
            else if(!string.IsNullOrWhiteSpace(SpecialFeatureSearch.SpecialFeatureName) && specialFeatureSearchData.SpecialFeatureLinks != null && specialFeatureSearchData.SpecialFeatureLinks.Count > 0 && specialFeatureSearchData.SpecialFeatureLinks.Any(x => string.Equals(x.Name, SpecialFeatureSearch.SpecialFeatureName, StringComparison.OrdinalIgnoreCase)))
            {
                specialFeature = specialFeatureSearchData.SpecialFeatureLinks.First(x => string.Equals(x.Name, SpecialFeatureSearch.SpecialFeatureName, StringComparison.OrdinalIgnoreCase));
            }
            return specialFeature;
        }

        /// <summary>
        /// Sets the other information.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        /// <param name="solrDocument">The solr document.</param>
        private void SetOtherInformation(SpecialFeatureSearchData specialFeatureSearchData, SolrDocument solrDocument)
        {
            if (!PreventMetadata && string.Equals(specialFeatureSearchData.CurrentSpecialFeatureLink?.Name, SpecialFeatureLinkType.LawHistory, StringComparison.OrdinalIgnoreCase))
            {
                if (!specialFeatureSearchData.IsLaw)
                {
                    var documentIdOfLaw = _specialFeatureDocumentInformationProvider.GetDocumentIdByLawId(solrDocument.GetValue<string>(SearchIndex.LawId));
                    if (!string.IsNullOrWhiteSpace(documentIdOfLaw))
                    {
                        specialFeatureSearchData.ShowLawLink = true;
                        specialFeatureSearchData.DocumentIdOfLaw = documentIdOfLaw;
                        specialFeatureSearchData.SpecialFeatureNameOfLaw = specialFeatureSearchData.CurrentSpecialFeatureLink?.Name;
                    }
                }
                var linkedSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.What, DocumentLinkDisplayType.Result, UiCultureCode);
                if (linkedSpecialFeature != null)
                {
                    specialFeatureSearchData.ShowParliamentSummaryLink = true;
                    specialFeatureSearchData.ParliamentSummaryLinkLabel = linkedSpecialFeature.LabelOnSearchResultPage;
                    specialFeatureSearchData.ParliamentSummarySpecialFeatureName = linkedSpecialFeature.Name;
                }
            }
            if (specialFeatureSearchData.CurrentSpecialFeatureLink != null)
            {
                if (string.Equals(specialFeatureSearchData.CurrentSpecialFeatureLink.Name, SpecialFeatureLinkType.LawHistory, StringComparison.OrdinalIgnoreCase))
                {
                    specialFeatureSearchData.ShowParliamentDossierNumberNavigation = true;
                }
                if (string.Equals(specialFeatureSearchData.CurrentSpecialFeatureLink.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(specialFeatureSearchData.CurrentSpecialFeatureLink.FilterQuery))
                {
                    var alternativePublications = GetAlternativePublication(specialFeatureSearchData.CurrentSpecialFeatureLink.FilterQuery);
                    specialFeatureSearchData.AlternativePublications.AddRange(alternativePublications);
                }
            }
        }

        /// <summary>
        /// Gets the special feature query.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        private void SetSpecialFeatureQuery(SpecialFeatureSearchData specialFeatureSearchData)
        {
            if (SpecialFeatureSearch != null && specialFeatureSearchData != null)
            {
                if (specialFeatureSearchData.CurrentSpecialFeatureLink == null)
                {
                    if (string.IsNullOrWhiteSpace(SpecialFeatureSearch.SpecialFeatureName) && specialFeatureSearchData.SpecialFeatureLinks.HasItem())
                    {
                        var solrQueries = specialFeatureSearchData.SpecialFeatureLinks.Where(x => string.Equals(x.Action, SpecialFeatureLinkAction.Search, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(x.FilterQuery)).Select(x => new SolrQuery(x.FilterQuery)).ToList();
                        if (solrQueries.HasItem())
                        {
                            specialFeatureSearchData.Query = new SolrMultipleCriteriaQuery(solrQueries, QueryOperator.Or);
                        }
                    }
                }
                else if(string.Equals(specialFeatureSearchData.CurrentSpecialFeatureLink.Action, SpecialFeatureLinkAction.Search, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(specialFeatureSearchData.CurrentSpecialFeatureLink.FilterQuery))
                {
                    specialFeatureSearchData.Query = new SolrQuery(specialFeatureSearchData.CurrentSpecialFeatureLink.FilterQuery);
                }
            }
        }

        /// <summary>
        /// Gets the alternative publication.
        /// </summary>
        /// <param name="filterQuery">The filter query.</param>
        /// <returns>
        /// Returns alternative publication
        /// </returns>
        private ICollection<string> GetAlternativePublication(string filterQuery)
        {
            ICollection<string> alternativePublications = new List<string>();
            _alternativePublicationProvider.Reset();
            _alternativePublicationProvider.SearchNumberQuery = filterQuery;
            var response = _alternativePublicationProvider.GetPublications();
            if (response != null && response.AlternativePublications.HasItem())
            {
                alternativePublications.AddRange(response.AlternativePublications.Select(x => x.PublicationNumber).Distinct().ToList());
            }
            return alternativePublications;
        }

        #endregion
    }
}
