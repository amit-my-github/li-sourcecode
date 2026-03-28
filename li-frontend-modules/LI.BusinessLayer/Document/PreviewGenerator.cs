using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Preview generator class
    /// </summary>
    public class PreviewGenerator : BusinessBase, IPreviewGenerator
    {
        #region Member variables

        /// <summary>
        /// The dossier usage provider
        /// </summary>
        private readonly IDossierUsageProvider _dossierUsageProvider;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;
        
        /// <summary>
        /// The special feature provider
        /// </summary>
        private readonly ISpecialFeatureProvider _specialFeatureProvider;

        /// <summary>
        /// The date fields
        /// </summary>
        private List<string> _dateFields;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PreviewGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierUsageProvider">The dossier usage provider.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="specialFeatureProvider">The special feature provider.</param>
        public PreviewGenerator(string subSiteCode, IDossierUsageProvider dossierUsageProvider, IFallbackStatusProvider fallbackStatusProvider, ISpecialFeatureProvider specialFeatureProvider)
        {
            _dossierUsageProvider = dossierUsageProvider;
            _fallbackStatusProvider = fallbackStatusProvider;
            _specialFeatureProvider = specialFeatureProvider;
            MetaFields = new List<KeyValuePair<string, string>>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the meta fields.
        /// </summary>
        /// <value>
        /// The meta fields.
        /// </value>
        public ICollection<KeyValuePair<string, string>> MetaFields { get; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is group document call.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is group document call; otherwise, <c>false</c>.
        /// </value>
        public bool IsGroupDocumentCall { get; set; }

        /// <summary>
        /// Gets or sets the type of the document group.
        /// </summary>
        /// <value>
        /// The type of the document group.
        /// </value>
        public string DocumentGroupType { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _dossierUsageProvider.SubSiteCode = subSiteCode;
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _specialFeatureProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierUsageProvider.UiCultureCode = uiCultureCode;
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _specialFeatureProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the specified document.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns preview data
        /// </returns>
        public PreviewResponse Generate(SolrDocument document)
        {
            _dateFields = ConfigurationParameter.DateFields.ToUniqueList("|") as List<string>;
            var preview = new PreviewResponse
            {
                Title = !string.IsNullOrWhiteSpace(document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode))) ? document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode)) : document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)),
                Summary = IsGroupDocumentCall ? string.Empty : document.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)),
                Metadata = GetMetadata(document)
            };
            var documentSources = document.GetValue<string[]>(SearchIndex.Source);
            preview.Url = (documentSources != null && documentSources.Contains(SourceName.RechtspraakSource)) ? document.GetValue<string>(SearchIndex.Url) : null;
            var url = DocumentUtility.GetDocumentUrl(document.GetValue<string>(SearchIndex.Id));
            preview.PermalinkUrl = url;
            _fallbackStatusProvider.Publisher = document.GetValue<string>(SearchIndex.Publisher);
            _fallbackStatusProvider.Sources.Clear();
            _fallbackStatusProvider.Sources.AddRange(documentSources);
            if (_fallbackStatusProvider.IsLawBrowserSource())
            {
                var queryStringGenerator = new QueryStringGenerator { OpenFrom = SearchType, Fallback = false };
                preview.WithoutFallbackUrl = url + queryStringGenerator.Generate();
                preview.IsLawBrowserDocument = true;
            }
            var highlightingQueryStringGenerator = new QueryStringGenerator { OpenFrom = SearchType, Highlight = false };
            preview.WithoutHighlightingUrl = url + highlightingQueryStringGenerator.Generate();
            SetDossierStuff(preview);
            SetSpecialFeatureLinks(document, preview);
            var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
            if (datePublication.HasValue)
            {
                _fallbackStatusProvider.PublicationDate = datePublication.Value.ToUniversalTime();
            }
            preview.IsFallbackOn = _fallbackStatusProvider.GetStatus();
            preview.IsBook = SourceUtility.IsBook(document.GetValue<string>(SearchIndex.SourceType));
            return preview;
        }

        /// <summary>
        /// Sets the special feature links.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="preview">The preview.</param>
        private void SetSpecialFeatureLinks(SolrDocument document, PreviewResponse preview)
        {
            if (!IsGroupDocumentCall)
            {
                _specialFeatureProvider.Reset();
                _specialFeatureProvider.LinkDisplayType = DocumentLinkDisplayType.Preview;
                _specialFeatureProvider.SolrDocuments.Add(document);
                _specialFeatureProvider.UserId = UserId;
                var specialFeatures = _specialFeatureProvider.GetSpecialFeatures();
                var documentSpecialFeature = specialFeatures.HasItem() ? specialFeatures.FirstOrDefault(x => string.Equals(document.GetValue<string>(SearchIndex.Id), x.Key, StringComparison.Ordinal) && x.Value.HasItem()).Value : null;
                preview.SpecialFeatureLinks.Clear();
                preview.SpecialFeatureLinks.AddRange(Mapper.Map<List<Search.Data.SpecialFeatureLink>, List<SpecialFeatureLink>>(documentSpecialFeature?.ToList()));
            }
        }

        /// <summary>
        /// Sets the dossier stuff.
        /// </summary>
        /// <param name="preview">The preview.</param>
        private void SetDossierStuff(PreviewResponse preview)
        {
            if (!IsGroupDocumentCall)
            {
                preview.RelatedDossiers = _dossierUsageProvider.GetRelatedDossiers(UserId, DocumentId);
                if (DossierId.HasValue && DossierId.Value > 0)
                {
                    preview.Tags = _dossierUsageProvider.GetAssociatedTags(DossierId.Value, DocumentId);
                    preview.DossierDocumentId = _dossierUsageProvider.GetDossierDocIdByDocumentId(DossierId.Value, DocumentId);
                    if (preview.RelatedDossiers.HasItem())
                    {
                        var openedDossierId = preview.RelatedDossiers.FirstOrDefault(x => x.Id == DossierId.Value);
                        if (openedDossierId != null)
                        {
                            preview.RelatedDossiers.Remove(openedDossierId);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the metadata.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns document metadata
        /// </returns>
        private ICollection<PreviewMetadata> GetMetadata(SolrDocument document)
        {
            var metaData = new List<PreviewMetadata>();
            foreach (var metaField in MetaFields)
            {
                var documentField = document.Find(metaField.Key);
                if (documentField == null) continue;
                if (_dateFields.Contains(metaField.Key) && documentField.FieldType == typeof(DateTime?))
                {
                    AddDateTypeMetadata(metaData, documentField, metaField);
                }
                else if (string.Equals(metaField.Key, SearchIndex.Annotated, StringComparison.Ordinal))
                {
                    AddAnnotatedMetadata(metaData, documentField, metaField);
                }
                else if (NavigationUtility.IsHierarchicalFacet(metaField.Key))
                {
                    AddHierarchicalMetadata(metaData, document, metaField);
                }
                else if (documentField.IsMultivalued && documentField.FieldType == typeof(string[]))
                {
                    AddMultivaluedMetadata(metaData, documentField, metaField);
                }
                else if (!documentField.IsMultivalued && !string.IsNullOrWhiteSpace(documentField.Value.ToString()) && DocumentUtility.IsValidDocumentMetadata(documentField.Value.ToString()))
                {
                    metaData.Add(new PreviewMetadata { Key = metaField.Key, Label = metaField.Value, Value = documentField.Value.ToString() });
                }
            }
            return metaData;
        }

        /// <summary>
        /// Adds the multivalued metadata.
        /// </summary>
        /// <param name="metaData">The meta data.</param>
        /// <param name="documentField">The document field.</param>
        /// <param name="metaField">The meta field.</param>
        private static void AddMultivaluedMetadata(List<PreviewMetadata> metaData, DocumentField documentField, KeyValuePair<string, string> metaField)
        {
            var value = ((string[]) documentField.Value).Where(x => !string.IsNullOrWhiteSpace(x) && DocumentUtility.IsValidDocumentMetadata(x)).Select(x => x).ToArray();
            if (value.HasItem())
            {
                metaData.Add(documentField.Name.Equals(SearchIndex.SearchNumbers) ? new PreviewMetadata {Key = SearchIndex.SearchNumbers, Label = metaField.Value, Value = string.Join("," + " ", value)} : new PreviewMetadata {Key = metaField.Key, Label = metaField.Value, Value = string.Join(";", value)});
            }
        }

        /// <summary>
        /// Adds the hierarchical metadata.
        /// </summary>
        /// <param name="metaData">The meta data.</param>
        /// <param name="document">The document.</param>
        /// <param name="metaField">The meta field.</param>
        private static void AddHierarchicalMetadata(List<PreviewMetadata> metaData, SolrDocument document, KeyValuePair<string, string> metaField)
        {
            var hierarchyBreadcrumb = SourceUtility.GetHierarchyBreadcrumb(document.GetValue<string[]>(metaField.Key));
            if (hierarchyBreadcrumb.HasItem())
            {
                metaData.Add(new PreviewMetadata {Key = metaField.Key, Label = metaField.Value, Value = string.Join(" > ", hierarchyBreadcrumb)});
            }
        }

        /// <summary>
        /// Adds the annotated metadata.
        /// </summary>
        /// <param name="metaData">The meta data.</param>
        /// <param name="documentField">The document field.</param>
        /// <param name="metaField">The meta field.</param>
        private void AddAnnotatedMetadata(List<PreviewMetadata> metaData, DocumentField documentField, KeyValuePair<string, string> metaField)
        {
            var value = (bool?) documentField.Value;
            if (value.HasValue)
            {
                metaData.Add(new PreviewMetadata {Key = metaField.Key, Label = metaField.Value, Value = AnnotatedFieldDisplayMapping.GetMapping(value.Value.ToString(CultureInfo.InvariantCulture), UiCultureCode)});
            }
        }

        /// <summary>
        /// Adds the date type metadata.
        /// </summary>
        /// <param name="metaData">The meta data.</param>
        /// <param name="documentField">The document field.</param>
        /// <param name="metaField">The meta field.</param>
        private void AddDateTypeMetadata(List<PreviewMetadata> metaData, DocumentField documentField, KeyValuePair<string, string> metaField)
        {
            var value = (DateTime?) documentField.Value;
            if (value.HasValue)
            {
                metaData.Add(new PreviewMetadata {Key = metaField.Key, Label = metaField.Value, Value = CultureHelper.GetShortDate(UiCultureCode, value.Value.ToUniversalTime())});
            }
        }

        #endregion
    }
}
