using LI.BusinessLayer.Search.Navigation;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Navigation request processor class
    /// </summary>
    public class NavigationRequestProcessor : BusinessBase, INavigationRequestProcessor
    {
        #region Member variables

        /// <summary>
        /// The internal content prefix
        /// </summary>
        public const string InternalContentPrefix = "Internal";

        /// <summary>
        /// The navigation selection parser
        /// </summary>
        private readonly INavigationSelectionParser _navigationSelectionParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationRequestProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationSelectionParser">The navigation selection parser.</param>
        public NavigationRequestProcessor(string subSiteCode, INavigationSelectionParser navigationSelectionParser)
        {
            Navigations = new List<string>();
            AutoClickNavigations = new List<string>();
            ExcludedFilters = new List<string>();
            Filters = new List<ISolrQuery>();
            ExcludedFilterQueries = new List<ISolrQuery>();
            Facets = new List<ISolrFacet>();
            FacetQueries = new List<SolrFacetQuery>();
            _navigationSelectionParser = navigationSelectionParser;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigation request data.
        /// </summary>
        /// <value>
        /// The navigation request data.
        /// </value>
        public ICollection<string> Navigations { get; }

        /// <summary>
        /// Gets or sets the automatic click navigations.
        /// </summary>
        /// <value>
        /// The automatic click navigations.
        /// </value>
        public ICollection<string> AutoClickNavigations { get; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<ISolrQuery> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        public ICollection<ISolrQuery> ExcludedFilterQueries { get; private set; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        public ICollection<ISolrFacet> Facets { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        public bool PreventFaceting { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; }

        /// <summary>
        /// Gets or sets a value indicating whether to show authors facet.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show authors facet; otherwise, <c>false</c>.
        /// </value>
        public bool ShowAuthorsFacet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show parliament dossier facet.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament dossier facet; otherwise, <c>false</c>.
        /// </value>
        public bool ShowParliamentDossierFacet { get; set; }

        /// <summary>
        /// Gets the facet queries.
        /// </summary>
        /// <value>
        /// The facet queries.
        /// </value>
        public ICollection<SolrFacetQuery> FacetQueries { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _navigationSelectionParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationSelectionParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            Filters = new List<ISolrQuery>();
            ExcludedFilterQueries = new List<ISolrQuery>();
            Facets = new List<ISolrFacet>();
            _navigationSelectionParser.Navigations.Clear();
            _navigationSelectionParser.Navigations.AddRange(Navigations);
            _navigationSelectionParser.UserId = UserId;
            _navigationSelectionParser.AutoClickNavigations.Clear();
            _navigationSelectionParser.AutoClickNavigations.AddRange(AutoClickNavigations);
            _navigationSelectionParser.Parse();
            Filters.AddRange(_navigationSelectionParser.Filters);
            if (!PreventFaceting)
            {
                SetFacets();
            }
            ParseExcludedFilters();
        }

        /// <summary>
        /// Sets the facets.
        /// </summary>
        private void SetFacets()
        {
            SetHierarchicalFacets(_navigationSelectionParser.HierarchicalFacets);
            AddNonHierarchicalFacet(LanguageField.GetLawAreaField(UiCultureCode));
            AddNonHierarchicalFacet(SearchIndex.Publisher);
            if (ShowAuthorsFacet)
            {
                AddNonHierarchicalFacet(SearchIndex.Authors);
            }

            if (ShowParliamentDossierFacet)
            {
                AddNonHierarchicalFacet(SearchIndex.ParlDossierNumber);
            }
            SetPublicationYearFacet();
            AddFacetQueries();
        }

        /// <summary>
        /// Sets the hierarchical facets.
        /// </summary>
        /// <param name="hierarchicalFacets">The hierarchical facets.</param>
        private void SetHierarchicalFacets(ICollection<RawFilter> hierarchicalFacets)
        {
            SetJurisdictionHierarchicalFacet(hierarchicalFacets);
            SetSourceHierarchicalFacet(hierarchicalFacets);
        }

        /// <summary>
        /// Sets the jurisdiction hierarchical facet.
        /// </summary>
        /// <param name="hierarchicalFacets">The hierarchical facets.</param>
        private void SetJurisdictionHierarchicalFacet(ICollection<RawFilter> hierarchicalFacets)
        {
            var jurisdictionHierarchicalFacets = NavigationUtility.GetFacetPrefixes(LanguageField.GetJurisdictionHfField(UiCultureCode), hierarchicalFacets);
            if (jurisdictionHierarchicalFacets != null && jurisdictionHierarchicalFacets.Count > 0)
            {
                for (var i = 0; i < jurisdictionHierarchicalFacets.Count; i++)
                {
                    AddFacet(LanguageField.GetJurisdictionHfField(UiCultureCode), jurisdictionHierarchicalFacets.ElementAt(i), jurisdictionHierarchicalFacets.Count > 1 ? i.ToString(CultureInfo.InvariantCulture) : null);
                }
                var issuingInstitutionFacets = NavigationUtility.GetFacetPrefixes(LanguageField.GetIssuingInstitutionHfField(UiCultureCode), hierarchicalFacets);
                if (issuingInstitutionFacets != null && issuingInstitutionFacets.Count > 0)
                {
                    for (var i = 0; i < issuingInstitutionFacets.Count; i++)
                    {
                        AddFacet(LanguageField.GetIssuingInstitutionHfField(UiCultureCode), issuingInstitutionFacets.ElementAt(i), issuingInstitutionFacets.Count > 1 ? i.ToString(CultureInfo.InvariantCulture) : null);
                    }
                }
                else
                {
                    AddFacet(LanguageField.GetIssuingInstitutionHfField(UiCultureCode), "0|", null);
                }
                AddNonHierarchicalFacet(SearchIndex.Annotated);
                AddFacet(LanguageField.GetDocumentTypesField(UiCultureCode), null, null);
            }
            else
            {
                AddFacet(LanguageField.GetJurisdictionHfField(UiCultureCode), "1|", null);
            }
        }

        /// <summary>
        /// Sets the source hierarchical facet.
        /// </summary>
        /// <param name="hierarchicalFacets">The hierarchical facets.</param>
        private void SetSourceHierarchicalFacet(ICollection<RawFilter> hierarchicalFacets)
        {
            var sourceHierarchicalFacets = NavigationUtility.GetFacetPrefixes(LanguageField.GetSourceHfField(UiCultureCode), hierarchicalFacets);
            if (sourceHierarchicalFacets != null && sourceHierarchicalFacets.Count > 0)
            {
                for (var i = 0; i < sourceHierarchicalFacets.Count; i++)
                {
                    AddFacet(LanguageField.GetSourceHfField(UiCultureCode), sourceHierarchicalFacets.ElementAt(i), sourceHierarchicalFacets.Count > 1 ? i.ToString(CultureInfo.InvariantCulture) : null);
                }
                var filter = NavigationUtility.ParseFilterValue(hierarchicalFacets.First(x => string.Equals(x.Field, LanguageField.GetSourceHfField(UiCultureCode), StringComparison.Ordinal)).Values.First());
                if (filter != null && filter.Level > 0)
                {
                    AddNonHierarchicalFacet(LanguageField.GetTopicField(UiCultureCode));
                    AddNonHierarchicalFacet(LanguageField.GetStatusField(UiCultureCode));
                }
                if (filter != null && (filter.Level > 0 || (filter.Level == 0 && string.Equals(filter.Value, "Tijdschriften", StringComparison.OrdinalIgnoreCase))))
                {
                    var categoriesHfFacets = NavigationUtility.GetFacetPrefixes(LanguageField.GetCategoriesHfField(UiCultureCode), hierarchicalFacets);
                    if (categoriesHfFacets != null && categoriesHfFacets.Count > 0)
                    {
                        for (var i = 0; i < categoriesHfFacets.Count; i++)
                        {
                            AddFacet(LanguageField.GetCategoriesHfField(UiCultureCode), categoriesHfFacets.ElementAt(i), categoriesHfFacets.Count > 1 ? i.ToString(CultureInfo.InvariantCulture) : null);
                        }
                    }
                    else
                    {
                        AddFacet(LanguageField.GetCategoriesHfField(UiCultureCode), "0|", null);
                    }
                }
            }
            else
            {
                AddFacet(LanguageField.GetSourceHfField(UiCultureCode), "0|", null);
                AddFacet(LanguageField.GetSourceHfField(UiCultureCode), NavigationUtility.GetInternalContentValue(1), InternalContentPrefix);
            }
        }

        /// <summary>
        /// Parses the excluded filters.
        /// </summary>
        private void ParseExcludedFilters()
        {
            if (ExcludedFilters == null || ExcludedFilters.Count <= 0) return;
            foreach (var excludedFilter in ExcludedFilters.Where(excludedFilter => NavigationUtility.IsValidFilter(excludedFilter)))
            {
                ExcludedFilterQueries.Add(new SolrQuery(excludedFilter));
            }
        }

        /// <summary>
        /// Adds the facet.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="prefix">The prefix.</param>
        /// <param name="keySuffix">The key suffix.</param>
        private void AddFacet(string field, string prefix, string keySuffix)
        {
            Facets.Add(new SolrJsonFacet(!string.IsNullOrWhiteSpace(keySuffix) ? string.Format(CultureInfo.InvariantCulture, "{0}@{1}", field, keySuffix) : field, JsonFacetType.Terms)
            {
                TermsFacetParameters = new JsonTermsFacetParameters(field)
                {
                    Limit = -1,
                    Prefix = prefix
                }
            });
        }

        /// <summary>
        /// Sets the publication year facet.
        /// </summary>
        private void SetPublicationYearFacet()
        {
            ((List<ISolrFacet>)Facets).AddRange(PublicationYearGroupProvider.GetFacets());
            Facets.Add(new SolrFacetRange(SearchIndex.DatePublication, new SolrDate(new DateTime(1800, 1, 1), true), "NOW")
            {
                MinCount = 1,
                Gap = "+1YEAR"
            });
        }

        /// <summary>
        /// Adds the non hierarchical facet.
        /// </summary>
        /// <param name="field">The field.</param>
        private void AddNonHierarchicalFacet(string field)
        {
            if (!_navigationSelectionParser.SingleSelectionFields.Contains(field))
            {
                AddFacet(field, null, null);
            }
        }

        /// <summary>
        /// Adds the facet queries.
        /// </summary>
        private void AddFacetQueries()
        {
            if (FacetQueries.Count > 0)
            {
                ((List<ISolrFacet>)Facets).AddRange(FacetQueries);
            }
        }

        #endregion
    }
}
