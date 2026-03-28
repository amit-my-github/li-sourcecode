using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryCatalogProvider" />
    public class LibraryCatalogProvider : BusinessBase, ILibraryCatalogProvider
    {
        #region Member variables

        /// <summary>
        /// The library catalog unit of work
        /// </summary>
        private readonly ILibraryCatalogUnitOfWork _libraryCatalogUnitOfWork;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogUnitOfWork">The library catalog unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LibraryCatalogProvider(string subSiteCode, ILibraryCatalogUnitOfWork libraryCatalogUnitOfWork, ISolrSearcher solrSearcher)
        {
            _libraryCatalogUnitOfWork = libraryCatalogUnitOfWork;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog detail
        /// </returns>
        public LibraryCatalogDetail GetLibraryCatalog(long id, int companyId)
        {
            var catalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalog(id, companyId);
            if (catalog != null)
            {
                var catalogDetail = Mapper.Map<LibraryCatalogDTO, LibraryCatalogDetail>(catalog);
                var authors = _libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.GetAuthors(id);
                if (authors != null && authors.Count > 0)
                {
                    catalogDetail.Authors.AddRange(authors.Select(x => x.Author).ToList());
                }
                var keywords = _libraryCatalogUnitOfWork.LibraryCatalogKeywordRepository.GetKeywords(id);
                if (keywords != null && keywords.Count > 0)
                {
                    catalogDetail.Keywords.AddRange(keywords.Select(x => x.Keyword).ToList());
                }
                var urlMetadata = _libraryCatalogUnitOfWork.LibraryCatalogUrlRepository.GetUrls(id);
                if (urlMetadata != null && urlMetadata.Count > 0)
                {
                    catalogDetail.LibraryCatalogUrls.AddRange(Mapper.Map<ICollection<LibraryCatalogUrlDTO>, ICollection<LibraryCatalogUrl>>(urlMetadata));
                }
                var lawAreas = _libraryCatalogUnitOfWork.LibraryCatalogLawAreaRepository.GetLawAreas(id);
                if (lawAreas != null && lawAreas.Count > 0)
                {
                    catalogDetail.LawAreas.AddRange(lawAreas.Select(x => x.LawArea).ToList());
                }
                var topics = _libraryCatalogUnitOfWork.LibraryCatalogTopicRepository.GetTopics(id);
                if (topics != null && topics.Count > 0)
                {
                    catalogDetail.Topics.AddRange(topics.Select(x => x.Topic).ToList());
                }
                var bookCodes = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetBookCodes(id);
                catalogDetail.BookCode = string.Join("; ", bookCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
                return catalogDetail;
            }
            return null;
        }

        /// <summary>
        /// Gets the library catalog.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library catalog detail
        /// </returns>
        public LibraryCatalogDetail GetLibraryCatalog(LibraryCatalogExistingRequest request)
        {
            if (request != null)
            {
                var catalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalog(request.Title, request.Isbn, request.Publisher, request.CompanyId, request.BibisCode);
                if (catalog != null)
                {
                    var catalogDetail = Mapper.Map<LibraryCatalogDTO, LibraryCatalogDetail>(catalog);
                    return catalogDetail;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the library catalog cover details.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog cover details
        /// </returns>
        public LibraryCatalogDetail GetLibraryCatalogCoverDetail(string documentId, int? companyId)
        {
            LibraryCatalogDetail catalogCoverDetail = null;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var catalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogCoverDetail(documentId, companyId);
                if (catalog != null)
                {
                    catalogCoverDetail = new LibraryCatalogDetail { Publisher = catalog.Publisher, CoverImageFile = catalog.CoverImageFile };
                }
            }
            return catalogCoverDetail;
        }

        /// <summary>
        /// Gets the document catalog cover image.
        /// </summary>
        /// <param name="catalogId">The catalog id identifier.</param>
        /// <returns>Return the cover image</returns>
        public string GetCatalogDocumentCoverImage(long catalogId)
        {
            return _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetCatalogDocumentCoverImageByCatalogId(catalogId);
        }

        /// <summary>
        /// Determines whether the specified identifier is accessible.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified identifier is accessible; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessible(long id, int companyId)
        {
            return _libraryCatalogUnitOfWork.LibraryCatalogRepository.IsAccessible(id, companyId);
        }

        /// <summary>
        /// Gets the catalog information.
        /// </summary>
        /// <param name="catalogId">The catalog identifier.</param>
        /// <returns>
        /// Returns catalog information
        /// </returns>
        public ICollection<LibraryCatalogInformation> GetCatalogInformation(long catalogId)
        {
            var libraryCatalogs = new List<LibraryCatalogInformation>();
            var libraryCatalogInformation = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetCatalogBookInformation(catalogId);
            if (libraryCatalogInformation.Count > 0)
            {
                foreach (var item in libraryCatalogInformation)
                {
                    var documentCatalogInformation = new LibraryCatalogInformation { Id = item.Id, DocumentId = item.DocumentId, BorrowedOn = item.BorrowedOn, Material = item.Material, Location = item.Location, Place = item.Place, Depot = item.Depot, PlaceCode = item.PlaceCode, BookCode = item.BookCode, BorrowedByUserId = item.BorrowedByUserId, UserName = item.BorrowedByUserId.HasValue ? _libraryCatalogUnitOfWork.AppUserRepository.GetUserName(item.BorrowedByUserId ?? 0) : string.Empty, Email = item.BorrowedByUserId.HasValue ? _libraryCatalogUnitOfWork.AppUserRepository.GetUserEmail(item.BorrowedByUserId ?? 0) : string.Empty };
                    libraryCatalogs.Add(documentCatalogInformation);
                }
            }
            return libraryCatalogs;
        }

        /// <summary>
        /// Gets the library catalog ids associated with document ids.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns dictionary of documentId and associated catalog id.
        /// </returns>
        public IDictionary<string, long> GetDocumentAssociatedCatalogIds(ICollection<string> documentIds, int companyId)
        {
            return documentIds != null && documentIds.Count > 0 && companyId > 0 ? _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogIds(documentIds, companyId) : new Dictionary<string, long>();
        }

        /// <summary>
        /// Gets the cover image files name by document ids.
        /// </summary>
        /// <param name="deleteCatalogsRequest">The delete catalogs request.</param>
        /// <returns>
        /// Returns cover image files name by document ids.
        /// </returns>
        public ICollection<string> GetCoverImageFilesNameByDocumentIds(DeleteCatalogsRequest deleteCatalogsRequest)
        {
            ICollection<string> catalogCoverImageFiles = new List<string>();
            if (deleteCatalogsRequest != null && deleteCatalogsRequest.DocumentIds.HasItem() && deleteCatalogsRequest.UserId > 0)
            {
                var companyId = _libraryCatalogUnitOfWork.AppUserRepository.GetCompanyId(deleteCatalogsRequest.UserId) ?? 0;
                if (companyId > 0)
                {
                    catalogCoverImageFiles.AddRange(_libraryCatalogUnitOfWork.LibraryCatalogRepository.GetCoverImageFilesNameByDocumentIds(deleteCatalogsRequest.DocumentIds, companyId));
                }
            }
            return catalogCoverImageFiles;
        }

        /// <summary>
        /// Libraries the catalog book availability.
        /// </summary>
        /// <param name="libraryCatalogId">The library catalog identifier.</param>
        /// <returns>Return status</returns>
        public string LibraryCatalogBookAvailabilityStatus(long libraryCatalogId)
        {
            var totalBook = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.TotalLibraryCatalogBook(libraryCatalogId);
            var totalBorrowedBook = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.TotalBorrowedLibraryCatalogBook(libraryCatalogId);
            var libraryCatalogBookAvailability = LibraryCatalogBookAvailability.Full;
            if (totalBook == totalBorrowedBook)
            {
                libraryCatalogBookAvailability = LibraryCatalogBookAvailability.Non;
            }
            else if (totalBorrowedBook != 0 && totalBook > totalBorrowedBook)
            {
                libraryCatalogBookAvailability = LibraryCatalogBookAvailability.Partial;
            }
            return libraryCatalogBookAvailability;
        }

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns library catalog details.
        /// </returns>
        public ICollection<LibraryCatalogExportItem> GetLibraryCatalogDetails(LibraryCatalogExportRequest requestData)
        {
            var libraryCatalogExportItem = new List<LibraryCatalogExportItem>();
            if (requestData != null)
            {
                if (requestData.DocumentIds == null || requestData.DocumentIds.Count == 0)
                {
                    ICollection<ISolrQuery> filters = new List<ISolrQuery>();
                    if (requestData.Filters != null && requestData.Filters.Count > 0)
                    {
                        filters = GetFilters(requestData.Filters);
                    }
                    var accessCodes = AccessCodeProvider.GetLibraryCatalogAccessCode(requestData.CompanyId, SubSiteCode);
                    if (!string.IsNullOrWhiteSpace(accessCodes))
                    {
                        var documentIds = GetDocumentIds(filters, requestData, accessCodes, SubSiteCode);
                        requestData.DocumentIds.AddRange(documentIds);
                    }
                }
                var libraryCatalog = _libraryCatalogUnitOfWork.LibraryCatalogRepository.GetLibraryCatalogDetails(requestData.CompanyId, requestData.DocumentIds);
                if (libraryCatalog.Count > 0)
                {
                    GetLibraryCatalogInformation(libraryCatalog, libraryCatalogExportItem);
                }
            }
            return libraryCatalogExportItem;
        }

        /// <summary>
        /// Gets the is allow to automatic generate book code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Is allow to auto generate book code value
        /// </returns>
        public bool GetIsAllowToAutoGenerateBookCode(int userId)
        {
            var userDataForAutoFillBookCode = _libraryCatalogUnitOfWork.AppUserRepository.GetAutoFillBookCodeSettings(userId);
            return userDataForAutoFillBookCode?.IsAllowToGenerateAutomaticBookCode ?? false;
        }

        /// <summary>
        /// Gets the library catalog document identifiers.
        /// </summary>
        /// <param name="bookCode">The book code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return library catalog document identifiers</returns>
        public ICollection<string> GetLibraryCatalogDocumentIds(string bookCode, int companyId)
        {
            ICollection<string> catalogDocumentIds = new List<string>();
            if (!string.IsNullOrWhiteSpace(bookCode) && companyId > 0)
            {
                catalogDocumentIds = _libraryCatalogUnitOfWork.LibraryCatalogInformationRepository.GetLibraryCatalogDocumentIdsByBookCode(bookCode.Trim(), companyId);
            }
            return catalogDocumentIds;
        }

        /// <summary>
        /// Gets the library catalog information.
        /// </summary>
        /// <param name="libraryCatalog">The library catalog.</param>
        /// <param name="libraryCatalogExportItem">The library catalog export item.</param>
        private void GetLibraryCatalogInformation(ICollection<LibraryCatalogDTO> libraryCatalog, ICollection<LibraryCatalogExportItem> libraryCatalogExportItem)
        {
            foreach (var catalog in libraryCatalog)
            {
                var exportData = new LibraryCatalogExportItem { Title = catalog.Title, Publisher = catalog.Publisher, Isbn = catalog.Isbn, DocumentType = catalog.DocumentType, PlaceCode = catalog.LibraryCatalogInformation.PlaceCode, Location = catalog.LibraryCatalogInformation.Location, Place = catalog.LibraryCatalogInformation.Place, Depot = catalog.LibraryCatalogInformation.Depot, BookCode = catalog.LibraryCatalogInformation.BookCode, UserName = catalog.LibraryCatalogInformation.UserName, SeriesName = catalog.SeriesName, SeriesNumber = catalog.SeriesNumber, OtherPublisher = catalog.OtherPublisher, IssueYear = catalog.IssueYear };
                if (catalog.PublicationDate.HasValue)
                {
                    exportData.PublicationDate = CultureHelper.GetLongDateTime(UiCultureCode, catalog.PublicationDate.Value);
                }
                if (catalog.LibraryCatalogInformation.BorrowedOn.HasValue)
                {
                    exportData.CheckOutDate = CultureHelper.GetLongDateTime(UiCultureCode, catalog.LibraryCatalogInformation.BorrowedOn.Value);
                }
                var authorsData = _libraryCatalogUnitOfWork.LibraryCatalogAuthorRepository.GetAuthors(catalog.Id);
                if (authorsData != null)
                {
                    var authors = authorsData.Select(x => x.Author).ToList();
                    if (authors.Count > 0)
                    {
                        exportData.Authors = string.Join(", ", authors);
                    }
                }
                libraryCatalogExportItem.Add(exportData);
            }
        }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="navigationFilters">The navigation filters.</param>
        /// <returns>
        /// Returns the filters.
        /// </returns>
        private static ICollection<ISolrQuery> GetFilters(ICollection<string> navigationFilters)
        {
            var solrFilters = new List<ISolrQuery>();
            var filters = NavigationUtility.ParseNavigation(navigationFilters);
            if (filters != null && filters.Count > 0)
            {
                foreach (var item in filters.Where(item => item.Value != null))
                {
                    var filter = new List<ISolrQuery>();
                    var navigationFilter = NavigationUtility.GetFilter(item.Value);
                    if (navigationFilter != null)
                    {
                        filter.Add(navigationFilter);
                    }
                    if (filter.Count > 0)
                    {
                        solrFilters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.And));
                    }
                }
            }
            return solrFilters;
        }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns collection of document ids.
        /// </returns>
        private ICollection<string> GetDocumentIds(ICollection<ISolrQuery> filters, LibraryCatalogExportRequest requestData, string accessCodes, string subSiteCode)
        {
            var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = requestData.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, subSiteCode);
            var queryBuilder = new QueryBuilder(new SolrQuery(queryConstructor.Query))
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.Id) },
                    Limit = -1,
                    MinCount = 1
                },
                Fields = new[] { SearchIndex.Id },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog)
                },
                ExtraParams = new List<KeyValuePair<string, string>>()
            };
            if (!string.IsNullOrWhiteSpace(accessCodes))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.AccessCode, accessCodes));
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
            queryBuilder.FilterQueries.AddRange(filters);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result != null && result.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(SearchIndex.Id)) ? result.FacetFields[SearchIndex.Id].Select(item => item.Key).ToList() : new List<string>();
        }

        #endregion
    }
}
