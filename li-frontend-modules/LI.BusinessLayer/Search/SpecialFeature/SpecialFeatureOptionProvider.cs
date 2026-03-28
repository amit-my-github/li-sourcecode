using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature option provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureOptionProvider" />
    public class SpecialFeatureOptionProvider : BusinessBase, ISpecialFeatureOptionProvider
    {

        #region Member variables

        /// <summary>
        /// The special feature data provider
        /// </summary>
        private readonly ISpecialFeatureDataProvider _specialFeatureDataProvider;

        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;
        
        /// <summary>
        /// The special feature alternative publication provider
        /// </summary>
        private readonly IAlternativePublicationProvider _alternativePublicationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureDataProvider">The special feature data provider.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        /// <param name="alternativePublicationProvider">The alternative publication provider.</param>
        public SpecialFeatureOptionProvider(string subSiteCode, ISpecialFeatureDataProvider specialFeatureDataProvider, ISpecialFeatureProvider specialFeatureProvider, IAlternativePublicationProvider alternativePublicationProvider)
        {
            _specialFeatureDataProvider = specialFeatureDataProvider;
            _specialFeatureProvider = specialFeatureProvider;
            _alternativePublicationProvider = alternativePublicationProvider;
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
            _specialFeatureProvider.SubSiteCode = subSiteCode;
            _specialFeatureDataProvider.SubSiteCode = subSiteCode;
            _alternativePublicationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
            _specialFeatureDataProvider.UiCultureCode = uiCultureCode;
            _alternativePublicationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <param name="request">The special feature option request.</param>
        /// <returns>
        /// Returns document special features.
        /// </returns>
        public ICollection<DocumentSpecialFeature> GetSpecialFeatures(SpecialFeatureOptionRequest request)
        {
            var specialFeatures = new List<DocumentSpecialFeature>();
            if (request != null && request.UserId > 0 && request.DocumentIds.HasItem())
            {
                var solrDocuments = _specialFeatureDataProvider.GetSpecialFeatureDocuments(request);
                var documentSpecialFeatures = GetDocumentSpecialFeatures(request, solrDocuments);
                AddAlternativePublication(solrDocuments, documentSpecialFeatures);
                specialFeatures.AddRange(documentSpecialFeatures);
            }
            return specialFeatures;
        }

        /// <summary>
        /// Gets the document special features.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <returns>Returns document special features.</returns>
        private ICollection<DocumentSpecialFeature> GetDocumentSpecialFeatures(SpecialFeatureOptionRequest request, ICollection<SolrDocument> solrDocuments)
        {
            var documentSpecialFeatures = new List<DocumentSpecialFeature>();
            if (solrDocuments.HasItem())
            {
                _specialFeatureProvider.Reset();
                _specialFeatureProvider.LinkDisplayType = request.ShowOnlySearchableSpecialFeature ? DocumentLinkDisplayType.All : DocumentLinkDisplayType.Result;
                _specialFeatureProvider.LinkAction = request.ShowOnlySearchableSpecialFeature ? SpecialFeatureLinkAction.Search : null;
                _specialFeatureProvider.SolrDocuments.AddRange(solrDocuments);
                _specialFeatureProvider.UserId = request.UserId;
                var specialFeatures = _specialFeatureProvider.GetSpecialFeatures();
                if (specialFeatures.HasItem())
                {
                    foreach (var specialFeature in specialFeatures.Where(x => x.Value != null && x.Value.Count > 0))
                    {
                        var documentSpecialFeature = new DocumentSpecialFeature {DocumentId = specialFeature.Key};
                        documentSpecialFeature.SpecialFeatures.AddRange(Mapper.Map<List<Data.SpecialFeatureLink>, List<SpecialFeatureLink>>(specialFeature.Value.ToList()));
                        documentSpecialFeatures.Add(documentSpecialFeature);
                    }
                }
            }
            return documentSpecialFeatures;
        }

        /// <summary>
        /// Adds the alternative publication.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="documents">The documents.</param>
        private void AddAlternativePublication(ICollection<SolrDocument> solrDocuments, ICollection<DocumentSpecialFeature> documents)
        {
            if (documents.HasItem())
            {
                var productiveSpecialFeatures = new List<string> { SpecialFeatureLinkType.Ecli, SpecialFeatureLinkType.Mentions };
                var alternativePublicationDocuments = documents.Where(x => x.SpecialFeatures.HasItem() && x.SpecialFeatures.Any(y => productiveSpecialFeatures.Contains(y.Name))).ToList();
                if (alternativePublicationDocuments.HasItem())
                {
                    foreach (var document in alternativePublicationDocuments)
                    {
                        var specialFeatures = solrDocuments.FirstOrDefault(x => string.Equals(x.GetValue<string>(SearchIndex.Id), document.DocumentId, StringComparison.OrdinalIgnoreCase)).GetValue<string[]>(SearchIndex.SpecialFeatures);
                        if (document.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)))
                        {
                            ProcessAlternativePublication(specialFeatures, document, SpecialFeatureLinkType.Ecli);
                        }
                        if (document.SpecialFeatures.Any(x => string.Equals(x.Name, SpecialFeatureLinkType.Mentions, StringComparison.OrdinalIgnoreCase)))
                        {
                            ProcessAlternativePublication(specialFeatures, document, SpecialFeatureLinkType.Mentions);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes the non productive special feature.
        /// </summary>
        /// <param name="documentSpecialFeature">The document special feature.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        private static void RemoveNonProductiveSpecialFeature(DocumentSpecialFeature documentSpecialFeature, string specialFeatureName)
        {
            var ecliSpecialFeature = documentSpecialFeature.SpecialFeatures.FirstOrDefault(x => string.Equals(x.Name, specialFeatureName, StringComparison.OrdinalIgnoreCase));
            if (ecliSpecialFeature != null)
            {
                documentSpecialFeature.SpecialFeatures.Remove(ecliSpecialFeature);
            }
        }

        /// <summary>
        /// Processes the alternative publication.
        /// </summary>
        /// <param name="specialFeatures">The special features.</param>
        /// <param name="document">The document.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        private void ProcessAlternativePublication(ICollection<string> specialFeatures, DocumentSpecialFeature document, string specialFeatureName)
        {
            var searchNumberQuery = SpecialFeatureLinkGenerator.GetFilterQuery(specialFeatures, specialFeatureName);
            if (!string.IsNullOrWhiteSpace(searchNumberQuery))
            {
                _alternativePublicationProvider.Reset();
                _alternativePublicationProvider.ExcludedDocumentId = document.DocumentId;
                _alternativePublicationProvider.SearchNumberQuery = searchNumberQuery;
                var response = _alternativePublicationProvider.GetPublications();
                if (response?.AlternativePublications == null || !response.AlternativePublications.HasItem())
                {
                    RemoveNonProductiveSpecialFeature(document, specialFeatureName);
                }
            }
            else
            {
                RemoveNonProductiveSpecialFeature(document, specialFeatureName);
            }
        }

        #endregion

    }
}
