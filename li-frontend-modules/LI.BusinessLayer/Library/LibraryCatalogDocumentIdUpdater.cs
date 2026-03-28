using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Library.Request;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Library;
using LI.Logging.Log4NetLogger;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog document identifier updater class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogDocumentIdUpdater" />
    public class LibraryCatalogDocumentIdUpdater : BusinessBase, ILibraryCatalogDocumentIdUpdater
    {
        #region Member variables

        /// <summary>
        /// The library catalog repository
        /// </summary>
        private readonly ILibraryCatalogRepository _libraryCatalogRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogDocumentIdUpdater" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogRepository">The library catalog repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LibraryCatalogDocumentIdUpdater(string subSiteCode, ILibraryCatalogRepository libraryCatalogRepository, ISolrSearcher solrSearcher)
        {
            _libraryCatalogRepository = libraryCatalogRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the library catalog document ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string UpdateLibraryCatalogDocumentIds(int companyId)
        {
            var status = ResponseStatus.NoDataFound;
            var companyIds = new List<int>();
            SetCompanyIds(companyId, companyIds);
            if (companyIds.HasItem())
            {
                foreach (var compId in companyIds)
                {
                    var catalogIds = _libraryCatalogRepository.GetLibraryCatalogIds(compId);
                    if (catalogIds.HasItem())
                    {
                        var libraryCatalogDocumentIdUpdateRequest = new List<LibraryCatalogDocumentIdUpdateRequest>();
                        foreach (var catalogId in catalogIds)
                        {
                            var request = new LibraryCatalogDocumentIdUpdateRequest
                            {
                                CatalogId = catalogId,
                                Url = GetLibraryCatalogUrl(catalogId, SubSiteCode)
                            };
                            libraryCatalogDocumentIdUpdateRequest.Add(request);
                        }
                        FillDocumentIds(libraryCatalogDocumentIdUpdateRequest);
                        UpdateLibraryCatalogDocumentIds(libraryCatalogDocumentIdUpdateRequest, compId);
                        var unprocessedCatalogDocumentIds = _libraryCatalogRepository.GetCatalogIdsForUnprocessedCatalogs(compId);
                        if (unprocessedCatalogDocumentIds.HasItem())
                        {
                            _libraryCatalogRepository.DeleteUnprocessedCatalogDocuments(unprocessedCatalogDocumentIds);
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Catalog documents have been marked as deleted for the company. [CompanyId: {0}] [CatalogId(s): {1}]", compId, string.Join(", ", unprocessedCatalogDocumentIds)));
                        }
                        status = ResponseStatus.Success;
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "No catalog document found for the company. [CompanyId: {0}]", compId));
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No company found for processing.");
            }
            return status;
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyIds">The company ids.</param>
        private void SetCompanyIds(int companyId, List<int> companyIds)
        {
            if (companyId > 0)
            {
                companyIds.Add(companyId);
            }
            else
            {
                companyIds.AddRange(_libraryCatalogRepository.GetCompanyIdsForUnprocessedCatalogs());
            }
        }

        /// <summary>
        /// Fills the document ids.
        /// </summary>
        /// <param name="catalogDocuments">The catalog documents.</param>
        private void FillDocumentIds(ICollection<LibraryCatalogDocumentIdUpdateRequest> catalogDocuments)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var documentCount = 0;
            do
            {
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 50,
                    Fields = new[] { SearchIndex.Id, SearchIndex.Url },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog),
                        new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrMultipleValueFieldQuery(SearchIndex.Url, catalogDocuments.Select(x => x.Url)) })
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    foreach (var item in catalogDocuments)
                    {
                        var document = result.Documents.FirstOrDefault(x => string.Equals(item.Url, x.GetValue<string>(SearchIndex.Url), StringComparison.OrdinalIgnoreCase));
                        if (document != null)
                        {
                            item.DocumentId = document.GetValue<string>(SearchIndex.Id);
                        }
                    }
                    if (start == 0)
                    {
                        totalDocuments = result.NumberFound;
                    }
                    documentCount += result.Documents.Count;
                    start += queryBuilder.Rows.Value;
                }
                else
                {
                    break;
                }
            } while (totalDocuments > documentCount);
        }

        /// <summary>
        /// Gets the library catalog URL.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns the library catalog URL.
        /// </returns>
        private static string GetLibraryCatalogUrl(long catalogId, string subSiteCode)
        {
            var template = ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentUrlTemplateLibraryCatalog, subSiteCode, string.Empty);
            return Regex.Replace(template, "@ID@", catalogId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Updates the library catalog document ids.
        /// </summary>
        /// <param name="libraryCatalogDocumentIdUpdateRequest">The library catalog document identifier update request.</param>
        /// <param name="companyId">The company identifier.</param>
        private void UpdateLibraryCatalogDocumentIds(ICollection<LibraryCatalogDocumentIdUpdateRequest> libraryCatalogDocumentIdUpdateRequest, int companyId)
        {
            foreach (var item in libraryCatalogDocumentIdUpdateRequest)
            {
                if (!string.IsNullOrWhiteSpace(item.DocumentId) && item.CatalogId > 0)
                {
                    _libraryCatalogRepository.UpdateLibraryCatalogDocumentId(item.CatalogId, item.DocumentId);
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "DocumentId has been updated for the catalog. [CatalogId: {0}] [DocumentId: {1} [CompanyId: {2}]", item.CatalogId, item.DocumentId, companyId));
                }
            }
        }

        #endregion
    }
}
