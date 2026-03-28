using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Law area provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILawAreaProvider" />
    public class LawAreaProvider : BusinessBase, ILawAreaProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The excluded law areas
        /// </summary>
        private readonly List<string> _excludedLawAreas = new List<string> { "Onbekend", "Geen", "Aanbestedingsrecht", "Arbeidsrecht", "Bestuursrecht algemeen", "Buitenlandsrecht / Religieus recht", "Burgerlijk procesrecht", "Financieel recht", "Insolventierecht", "Intellectueel eigendomsrecht", "Psychiatrie (gedwongen zorg)", "Rechtspersonen en personenvennootschappen", "Ruimtelijk bestuursrecht / milieurecht / energierecht", "Strafrecht", "Strafrecht / strafvordering", "Telecom / ICT / Mediarecht", "Vermogensrecht", "Vervoer / verkeersrecht", "Bescherming persoonsgegevens, privacy", "Bestuursprocesrecht", "Bijzondere bedingen", "Bodem", "Erfrecht", "Huurrecht", "Internationaal privaatrecht", "Internationaal privaatrecht/IPR", "Internationaal publiekrecht (niet EU)", "Jeugdrecht", "Letselschade", "Migratierecht, vreemdelingenrecht", "Omgevingsrecht", "Onderwijsrecht", "Pacht", "Personen- en familierecht", "Relatierecht", "Staats- en bestuursrecht", "Tuchtrecht", "Verkeersstrafrecht", "Arbeids/Sociaal recht", "Onderwijs / Studiefinanciering" };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawAreaProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LawAreaProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns law areas
        /// </returns>
        public ICollection<string> GetLawAreas()
        {
            var solrConfiguration = new SolrClient.Configuration.SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.LawArea)
                    },
                    MinCount = 1,
                    Limit = -1
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseLawAreasResult(result);
        }

        /// <summary>
        /// Parses the law areas result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        private ICollection<string> ParseLawAreasResult(SolrResult result)
        {
            var lawAreas = new List<string>();
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.LawArea))
            {
                var solrFacetData = result.FacetFields[SearchIndex.LawArea].Where(item => !string.IsNullOrWhiteSpace(item.Key) && !_excludedLawAreas.Contains(item.Key, StringComparer.Ordinal)).ToList();
                if (solrFacetData.Any())
                {
                    lawAreas.AddRange(solrFacetData.Select(x => x.Key).OrderBy(x => x).ToList());
                }
            }
            return lawAreas;
        }

        #endregion
    }
}
