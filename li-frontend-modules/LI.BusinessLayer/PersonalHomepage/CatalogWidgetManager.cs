using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Catalog widget manager class
    /// </summary>
    public class CatalogWidgetManager : BusinessBase, ICatalogWidgetManager
    {
        #region Member variables

        /// <summary>
        /// The log
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The catalog widget unit of work
        /// </summary>
        private readonly ICatalogWidgetUnitOfWork _catalogWidgetUnitOfWork;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogWidgetManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="catalogWidgetUnitOfWork">The catalog widget unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public CatalogWidgetManager(string subSiteCode, ILogger log, ISubSiteInformation subSiteInformation, ICatalogWidgetUnitOfWork catalogWidgetUnitOfWork, ISolrSearcher solrSearcher)
        {
            _log = log;
            _subSiteInformation = subSiteInformation;
            _catalogWidgetUnitOfWork = catalogWidgetUnitOfWork;
            _solrSearcher = solrSearcher;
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
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the catalog added on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Add catalog on homepage response
        /// </returns>
        public AddCatalogOnHomepageResponse CheckCatalogAddOnHomepage(HomepageCatalogRequest request)
        {
            var response = new AddCatalogOnHomepageResponse();
            if (request != null)
            {
                var maximumLimit = CheckMaxLimitStatusToAddCatalogOnHomepage(request.UserId);
                if (maximumLimit == ResponseStatus.MaxLimitReached)
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                    return response;
                }
                var catalogDetails = GetHomepageCatalogData(request.CompanyId, request.DocumentId);
                if (catalogDetails != null)
                {
                    response.IsCatalogAddedOnHomepages = new IsItemAddOnHomepageResponse
                    {
                        Id = Convert.ToInt32(catalogDetails.DocumentId, CultureInfo.InvariantCulture),
                        Name = catalogDetails.Title,
                        Status = ResponseStatus.Confirm
                    };
                }
            }
            return response;
        }

        /// <summary>
        /// Saves the catalog on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string SaveCatalogOnHomepage(HomepageCatalogRequest request)
        {
            if (request == null)
            {
                return ResponseStatus.Invalid;
            }
            var catalogDetail = Mapper.Map<HomepageCatalogRequest, HomepageLibraryCatalog>(request);
            var maximumLimit = CheckMaxLimitStatusToAddCatalogOnHomepage(request.UserId);
            if (maximumLimit == ResponseStatus.MaxLimitReached)
            {
                return ResponseStatus.MaxLimitReached;
            }
            _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.AddCatalogOnHomepage(catalogDetail);
            var applicationUsageLogData = new ApplicationUsageLog
            {
                EventId = EventType.PhpAddNewItem,
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                Department = request.Department,
                FunctionArea = request.FunctionArea,
                DocumentId = request.DocumentId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype></phpdetails>", ItemType.Catalog),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogData);

            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the homepage catalogs.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        public ICollection<HomepageCatalogResponse> GetHomepageCatalogs(HomepageCatalogRequest request)
        {
            var catalogResponse = new List<HomepageCatalogResponse>();
            if (request == null)
            {
                return new List<HomepageCatalogResponse>();
            }
            var catalogDocumentInfo = _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.GetHomepageCatalogs(request.UserId);
            if (catalogDocumentInfo != null && catalogDocumentInfo.Count > 0)
            {
                var catalogDocumentIds = _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.GetHomepageCatalogDocumentIds(request.UserId);
                var companyId = _catalogWidgetUnitOfWork.CompanyRepository.GetCompanyId(request.UserId);
                var documentIds = GetDocumentIds(catalogDocumentIds);
                var catalogInformation = _catalogWidgetUnitOfWork.LibraryCatalogRepository.GetHomepageCatalogDetails(companyId, documentIds);
                if (catalogInformation != null && catalogInformation.Count > 0)
                {
                    catalogResponse = GetHomepageCatalogDetails(catalogInformation, catalogDocumentInfo).ToList();
                }
            }
            return catalogResponse.Count > 0 ? GetHomepageCatalogs(catalogResponse) : new List<HomepageCatalogResponse>();
        }

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="homepageRequest">The homepage request.</param>
        /// <returns>
        /// Returns the status of catalog.
        /// </returns>
        public string ChangePinnedCatalogStatusOfPersonalHomepage(PinnedUnpinnedCatalogFromHomepageRequest homepageRequest)
        {
            if (homepageRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            if (!homepageRequest.IsPinned)
            {
                var maximumLimit = CheckMaxLimitStatusToAddCatalogOnHomepage(homepageRequest.UserId);
                if (maximumLimit == ResponseStatus.MaxLimitReached)
                {
                    return ResponseStatus.MaxLimitReached;
                }
            }
            else
            {
                homepageRequest.IsDeleted = true;
            }
            var homepageLibraryCatalog = Mapper.Map<PinnedUnpinnedCatalogFromHomepageRequest, HomepageLibraryCatalog>(homepageRequest);
            _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.ChangePinnedCatalogStatusOfPersonalHomepage(homepageLibraryCatalog);
            LogApplicationUsage(homepageRequest);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageRequest">The remove catalog from homepage request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageRequest removeCatalogFromHomepageRequest)
        {
            if (removeCatalogFromHomepageRequest != null && removeCatalogFromHomepageRequest.UserId > 0 && !string.IsNullOrWhiteSpace(removeCatalogFromHomepageRequest.DocumentId))
            {
                var appUserDetails = _catalogWidgetUnitOfWork.AppUserRepository.GetBasicInformation(removeCatalogFromHomepageRequest.UserId);
                var homepageCatalogId = _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.GetHomepagePinnedCatalogId(removeCatalogFromHomepageRequest.UserId, removeCatalogFromHomepageRequest.DocumentId);
                if (homepageCatalogId > 0)
                {
                    var pinnedUnpinnedCatalogFromHomepageRequest = new PinnedUnpinnedCatalogFromHomepageRequest
                    {
                        CompanyId = appUserDetails.CompID,
                        Department = appUserDetails.Department,
                        FunctionArea = appUserDetails.FunctionArea,
                        DocumentId = removeCatalogFromHomepageRequest.DocumentId,
                        IsPinned = true,
                        UserId = removeCatalogFromHomepageRequest.UserId
                    };
                    return ChangePinnedCatalogStatusOfPersonalHomepage(pinnedUnpinnedCatalogFromHomepageRequest);
                }
            }
            return null;
        }

        /// <summary>
        /// Checks the maximum limit status to add source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status for source
        /// </returns>
        private string CheckMaxLimitStatusToAddCatalogOnHomepage(int userId)
        {
            var addedCatalogOnHomepageCount = _catalogWidgetUnitOfWork.HomepageLibraryCatalogRepository.GetAddedCatalogOnHomepageCount(userId);
            return addedCatalogOnHomepageCount < ConfigurationParameter.MaxPinnedCatalogsOnHomepage ? ResponseStatus.Success : ResponseStatus.MaxLimitReached;
        }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns collection of documentIds.
        /// </returns>
        private ICollection<string> GetDocumentIds(ICollection<string> documentIds)
        {
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.Id) },
                    Limit = -1
                },
                Fields = new[] { SearchIndex.Id },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog),
                    new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds){ Operator = QueryOperator.Or },
                }
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result != null && result.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.Id)) ? result.FacetFields[SearchIndex.Id].Select(item => item.Key).ToList() : new List<string>();
        }

        /// <summary>
        /// Gets the homepage catalog details.
        /// </summary>
        /// <param name="catalogInformation">The catalog information.</param>
        /// <param name="homepageLibraryCatalog">The homepage library catalog.</param>
        /// <returns>
        /// Returns collection of homepage catalog details.
        /// </returns>
        private static ICollection<HomepageCatalogResponse> GetHomepageCatalogDetails(ICollection<LibraryCatalogDTO> catalogInformation, ICollection<HomepageLibraryCatalogDTO> homepageLibraryCatalog)
        {
            var catalogs = Mapper.Map<ICollection<LibraryCatalogDTO>, ICollection<HomepageCatalogResponse>>(catalogInformation);
            foreach (var catalog in catalogs)
            {
                var homepageLibraryCatalogData = homepageLibraryCatalog.FirstOrDefault(x => x.DocumentId == catalog.DocumentId);
                if (homepageLibraryCatalogData != null)
                {
                    catalog.IsPinned = homepageLibraryCatalogData.IsPinned;
                }
            }
            return catalogs;
        }

        /// <summary>
        /// Gets the homepage catalogs.
        /// </summary>
        /// <param name="catalogs">The catalogs.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        private static ICollection<HomepageCatalogResponse> GetHomepageCatalogs(ICollection<HomepageCatalogResponse> catalogs)
        {
            var allCatalogs = new List<HomepageCatalogResponse>();
            var pinnedItems = catalogs.Where(item => item.IsPinned).OrderBy(item => item.Title).ToList();
            allCatalogs.AddRange(pinnedItems);
            return allCatalogs;
        }

        /// <summary>
        /// Logs the application usage.
        /// </summary>
        /// <param name="catalogFromHomepageRequest">The catalog from homepage request.</param>
        private void LogApplicationUsage(PinnedUnpinnedCatalogFromHomepageRequest catalogFromHomepageRequest)
        {
            var applicationUsageLogData = new ApplicationUsageLog
            {
                EventId = EventType.PhpRemoveItem,
                UserId = catalogFromHomepageRequest.UserId,
                CompanyId = catalogFromHomepageRequest.CompanyId,
                DocumentId = catalogFromHomepageRequest.DocumentId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype></phpdetails>", ItemType.Catalog),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogData);
        }

        /// <summary>
        /// Gets the homepage catalog data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Homepage catalog data
        /// </returns>
        private HomepageCatalogDetails GetHomepageCatalogData(int companyId, string documentId)
        {
            var catalogDetails = new HomepageCatalogDetails();
            var catalogDocument = _catalogWidgetUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogByDocumentId(documentId, companyId);
            if (catalogDocument != null)
            {
                catalogDetails.DocumentId = catalogDocument.DocumentId;
                catalogDetails.DocumentTypes = catalogDocument.DocumentType;
                catalogDetails.Title = catalogDocument.Title;
                catalogDetails.Publisher = catalogDocument.Publisher;
            }
            return catalogDetails;
        }

        #endregion
    }
}
