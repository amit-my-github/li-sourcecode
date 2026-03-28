using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Query;
using LI.SolrClient.Query.QuerySerializers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Access code filter generator class
    /// </summary>
    public class AccessCodeFilterGenerator : BusinessBase, IAccessCodeFilterGenerator
    {
        #region Member variables

        /// <summary>
        /// The dummy access code
        /// </summary>
        public const string DummyAccessCode = "_NO_ACCESS_";

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        /// <summary>
        /// The access code public source mapping provider
        /// </summary>
        private readonly IAccessCodePublicSourceMappingProvider _accessCodePublicSourceMappingProvider;

        /// <summary>
        /// The access code optimizer
        /// </summary>
        private readonly IAccessCodeOptimizer _accessCodeOptimizer;

        /// <summary>
        /// The query serializer
        /// </summary>
        private readonly ISolrQuerySerializer _querySerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeFilterGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        /// <param name="accessCodePublicSourceMappingProvider">The access code public source mapping provider.</param>
        /// <param name="accessCodeOptimizer">The access code optimizer.</param>
        /// <param name="querySerializer">The query serializer.</param>
        public AccessCodeFilterGenerator(string subSiteCode, IAccessCodeProvider accessCodeProvider, IAccessCodePublicSourceMappingProvider accessCodePublicSourceMappingProvider, IAccessCodeOptimizer accessCodeOptimizer, ISolrQuerySerializer querySerializer)
        {
            _accessCodeProvider = accessCodeProvider;
            _accessCodePublicSourceMappingProvider = accessCodePublicSourceMappingProvider;
            _accessCodeOptimizer = accessCodeOptimizer;
            _querySerializer = querySerializer;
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
            _accessCodeProvider.SubSiteCode = subSiteCode;
            _accessCodePublicSourceMappingProvider.SubSiteCode = subSiteCode;
            _accessCodeOptimizer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeProvider.UiCultureCode = uiCultureCode;
            _accessCodePublicSourceMappingProvider.UiCultureCode = uiCultureCode;
            _accessCodeOptimizer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the company access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        public AccessCodeSolrFilterCache GenerateCompanyAccessCodeSolrFilter(int companyId, bool fetchAllSubSiteCode)
        {
            var solrFilterCache = new AccessCodeSolrFilterCache
                {
                    Timestamp = DateTime.Now
                };
            var paidAccessCodeQuery = GetAccessCodeQueryForCompany(companyId, fetchAllSubSiteCode);
            var freeAccessCodeQueries = GetFreeAccessCodeQueries(companyId, fetchAllSubSiteCode);
            var excludedAccessCodeQuery = GetExcludedAccessCodeQuery(companyId, fetchAllSubSiteCode);
            solrFilterCache.Filter = GetSolrFilter(freeAccessCodeQueries, paidAccessCodeQuery, excludedAccessCodeQuery);
            return solrFilterCache;
        }

        /// <summary>
        /// Generates the user access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        public AccessCodeSolrFilterCache GenerateUserAccessCodeSolrFilter(int companyId, int userId, bool fetchAllSubSiteCode)
        {
            var solrFilterCache = new AccessCodeSolrFilterCache
            {
                Timestamp = DateTime.Now
            };
            var paidAccessCodeQuery = GetAccessCodeQueryForUser(companyId, userId, fetchAllSubSiteCode);
            var freeAccessCodeQueries = GetFreeAccessCodeQueries(companyId, fetchAllSubSiteCode);
            var excludedAccessCodeQuery = GetExcludedAccessCodeQuery(companyId, fetchAllSubSiteCode);
            solrFilterCache.Filter = GetSolrFilter(freeAccessCodeQueries, paidAccessCodeQuery, excludedAccessCodeQuery);
            return solrFilterCache;
        }

        /// <summary>
        /// Generates the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns Excluded sources solr filter cache
        /// </returns>
        public ExcludedSourcesSolrFilterCache GenerateExcludedSourcesSolrFilter()
        {
            var excludedSourcesSolrFilterCache = new ExcludedSourcesSolrFilterCache
                {
                    Timestamp = DateTime.Now
                };
            var sourcesId = _accessCodeProvider.GetExcludedSourcesId();
            if (sourcesId != null && sourcesId.Count > 0)
            {
                var query = new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourcesId.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()).Not();
                excludedSourcesSolrFilterCache.Filter = _querySerializer.Serialize(query);
            }
            return excludedSourcesSolrFilterCache;
        }

        /// <summary>
        /// Generates the access code solr filter for dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>
        /// Returns access code solr filter for dossier.
        /// </returns>
        public string GenerateAccessCodeSolrFilterForDossier(long dossierId, int userId, string filter)
        {
            var dossierNoteAccessCodes = _accessCodeProvider.GetDossierNoteAccessCodes(dossierId, userId);
            var query = new SolrMultipleCriteriaQuery(new[] {new SolrQuery(filter) as ISolrQuery, new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, dossierNoteAccessCodes)}, QueryOperator.Or);
            return _querySerializer.Serialize(query);
        }

        /// <summary>
        /// Gets the free access code queries.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns queries
        /// </returns>
        private List<ISolrQuery> GetFreeAccessCodeQueries(int companyId, bool fetchAllSubSiteCode)
        {
            var queries = new List<ISolrQuery>();
            var freeAccessCodes = fetchAllSubSiteCode ? _accessCodeProvider.GetAllSubSiteFreeAccessCodes(companyId) : _accessCodeProvider.GetFreeAccessCodes(companyId);
            if (freeAccessCodes.HasItem())
            {
                var mapping = fetchAllSubSiteCode ? _accessCodePublicSourceMappingProvider.GetAllSubSiteAccessCodePublicSourceMapping(companyId) : _accessCodePublicSourceMappingProvider.GetAccessCodePublicSourceMapping(companyId);
                if (mapping != null && mapping.Count > 0)
                {
                    foreach (var freeAccessCode in freeAccessCodes)
                    {
                        if (mapping.ContainsKey(freeAccessCode))
                        {
                            queries.Add(new SolrFieldQuery(SearchIndex.AccessCode, freeAccessCode) && new SolrMultipleValueFieldQuery(SearchIndex.Source, mapping[freeAccessCode]));
                        }
                    }
                }
            }
            return queries;
        }

        /// <summary>
        /// Gets the access code query for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetAccessCodeQueryForCompany(int companyId, bool fetchAllSubSiteCode)
        {
            ISolrQuery query = null;
            var accessCodeDetail = fetchAllSubSiteCode ? _accessCodeProvider.GetAllSubSiteAccessCodesByCompany(companyId) : _accessCodeProvider.GetAccessCodesByCompany(companyId);
            if (accessCodeDetail.AccessCodes != null && accessCodeDetail.AccessCodes.Count > 0)
            {
                query = ConfigurationParameter.OptimizeAccessCodes ? GetOptimizedAccessCodeQuery(companyId, accessCodeDetail.AccessCodes) : new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodeDetail.AccessCodes);
            }
            return query;
        }

        /// <summary>
        /// Gets the access code query for user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetAccessCodeQueryForUser(int companyId, int userId, bool fetchAllSubSiteCode)
        {
            ISolrQuery query = null;
            var accessCodeDetail = fetchAllSubSiteCode ? _accessCodeProvider.GetAllSubSiteAccessCodesByUser(userId, companyId) : _accessCodeProvider.GetAccessCodesByUser(userId, companyId);
            if (accessCodeDetail.AccessCodes != null && accessCodeDetail.AccessCodes.Count > 0)
            {
                query = ConfigurationParameter.OptimizeAccessCodes ? GetOptimizedAccessCodeQuery(companyId, accessCodeDetail.AccessCodes) : new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodeDetail.AccessCodes);
            }
            return query;
        }

        /// <summary>
        /// Gets the excluded access code query.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetExcludedAccessCodeQuery(int companyId, bool fetchAllSubSiteCode)
        {
            ISolrQuery query = null;
            var excludedAccessCodes = fetchAllSubSiteCode ? _accessCodeProvider.GetAllSubSiteExcludedAccessCodesByCompany(companyId) : _accessCodeProvider.GetExcludedAccessCodesByCompany(companyId);
            if (excludedAccessCodes != null && excludedAccessCodes.Count > 0)
            {
                query = new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, excludedAccessCodes).Not();
            }
            return query;
        }

        /// <summary>
        /// Gets the optimized access code query.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private ISolrQuery GetOptimizedAccessCodeQuery(int companyId, ICollection<string> accessCodes)
        {
            return _accessCodeOptimizer.Optimize(companyId, accessCodes);
        }

        /// <summary>
        /// Gets the solr filter.
        /// </summary>
        /// <param name="freeAccessCodeQueries">The free access code queries.</param>
        /// <param name="paidAccessCodeQuery">The paid access code query.</param>
        /// <param name="excludedAccessCodeQuery">The excluded access code query.</param>
        /// <returns>
        /// Returns solr filter
        /// </returns>
        private string GetSolrFilter(List<ISolrQuery> freeAccessCodeQueries, ISolrQuery paidAccessCodeQuery, ISolrQuery excludedAccessCodeQuery)
        {
            var queries = freeAccessCodeQueries;
            if (paidAccessCodeQuery != null)
            {
                queries.Add(paidAccessCodeQuery);
            }
            if (queries.Count == 0)
            {
                queries.Add(new SolrFieldQuery(SearchIndex.AccessCode, DummyAccessCode));
            }
            var solrQuery = new SolrMultipleCriteriaQuery(queries, QueryOperator.Or);
            if (excludedAccessCodeQuery != null)
            {
                solrQuery = new SolrMultipleCriteriaQuery(new[] { solrQuery, excludedAccessCodeQuery }, QueryOperator.And);
            }
            return _querySerializer.Serialize(solrQuery);
        }

        #endregion
    }
}
