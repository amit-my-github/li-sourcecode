using AutoMapper;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Library;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using AppUser = LI.Model.BusinessModel.User.AppUser;
using LibraryBook = LI.BusinessLayer.Search.Library.Data.LibraryBook;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Digibieb access rights management class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DigibiebManagement : BusinessBase, IDigibiebManagement
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The digibieb access rights management
        /// </summary>
        private readonly IDigibiebAccessRightsManagement _digibiebAccessRightsManagement;

        /// <summary>
        /// The digibieb book exporter
        /// </summary>
        private readonly IDigibiebBookExporter _digibiebBookExporter;

        /// <summary>
        /// The digibieb allotted books
        /// </summary>
        private ICollection<Data.Entity.DTO.BookPurchaseDTO> _digibiebAllottedBooks;

        /// <summary>
        /// The locked source
        /// </summary>
        private ICollection<int?> _lockedSource;

        /// <summary>
        /// The books purchased from access right
        /// </summary>
        private ICollection<int?> _booksPurchasedFromAccessRight;

        /// <summary>
        /// The books purchased from shop
        /// </summary>
        private ICollection<int?> _booksPurchasedFromShop;

        /// <summary>
        /// The text search
        /// </summary>
        private string _textSearch;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The annual package books from access right
        /// </summary>
        private ICollection<int?> _annualPackageBooksFromAccessRight;

        /// <summary>
        /// The library book title searcher
        /// </summary>
        private readonly ILibraryBookTitleSearcher _libraryBookTitleSearcher;

        /// <summary>
        /// All in books from access right
        /// </summary>
        private ICollection<int?> _allInBooksFromAccessRight;

        /// <summary>
        /// The collection access
        /// </summary>
        private ICollection<int?> _collectionAccess;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="digibiebAccessRightsManagement">The digibieb access rights management.</param>
        /// <param name="log">The log.</param>
        /// <param name="libraryBookTitleSearcher">The library book title searcher.</param>
        /// <param name="digibiebBookExporter">The digibieb book exporter.</param>
        public DigibiebManagement(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, ISolrSearcher solrSearcher, IDigibiebAccessRightsManagement digibiebAccessRightsManagement, ILogger log, ILibraryBookTitleSearcher libraryBookTitleSearcher, IDigibiebBookExporter digibiebBookExporter)
        {
            _solrSearcher = solrSearcher;
            _log = log;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _digibiebAccessRightsManagement = digibiebAccessRightsManagement;
            _libraryBookTitleSearcher = libraryBookTitleSearcher;
            _digibiebBookExporter = digibiebBookExporter;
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
            _digibiebAccessRightsManagement.SubSiteCode = subSiteCode;
            _digibiebBookExporter.SubSiteCode = subSiteCode;
            _libraryBookTitleSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _digibiebAccessRightsManagement.UiCultureCode = uiCultureCode;
            _digibiebBookExporter.UiCultureCode = uiCultureCode;
            _libraryBookTitleSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the books.
        /// </returns>
        public DigibiebBooklistResponse GetBooks(DigibiebBookListRequest request)
        {
            var response = new DigibiebBooklistResponse();
            if (request != null)
            {
                _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                if (request.IsLiAdmin && (request.IsHideData || request.IsSearchTriggered))
                {
                    GetCompanyStatistic(request.NavigationRequest, response, request.IsSearchTriggered, request.PageNumber, request.IsExport);
                }
                else
                {
                    if (request.CompanyId > 0)
                    {
                        var companyAccessCodes = AssignedAccessCodes(request.CompanyId);
                        if (companyAccessCodes.HasItem())
                        {
                            var digibiebShopFilterTypes = GetDigibiebShopFilterTypes(request);
                            var solrResult = GetBooksInfo(request, false, companyAccessCodes, digibiebShopFilterTypes);
                            if (_lockedSource.HasItem())
                            {
                                response.TotalLockedBook = GetTotalLockedBooks(_lockedSource.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList(), _lockedSource.Count);
                            }
                            ParseSolrResult(companyAccessCodes, digibiebShopFilterTypes, solrResult, response);
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the library shop filter count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the library shop filter count.
        /// </returns>
        public DigibiebBooklistResponse GetLibraryShopFilterCount(DigibiebBookListRequest request)
        {
            var response = new DigibiebBooklistResponse();
            if (request != null && request.CompanyId > 0)
            {
                var companyAccessCodes = AssignedAccessCodes(request.CompanyId);
                if (companyAccessCodes.HasItem())
                {
                    var solrResult = GetBooksInfo(request, true, companyAccessCodes, GetDigibiebShopFilterTypes(request));
                    if (solrResult != null && solrResult.JsonFacet != null && solrResult.JsonFacet.Facets.HasItem())
                    {
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.PurchasedBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.PurchasedBooks].Count.HasValue)
                        {
                            response.TotalBuyableBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.PurchasedBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.NonBuyableBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.NonBuyableBooks].Count.HasValue)
                        {
                            response.TotalNonBuyableBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.NonBuyableBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.AnnualPackageBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.AnnualPackageBooks].Count.HasValue)
                        {
                            response.TotalAnnualPackageBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.AnnualPackageBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.AllInBooks) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.AllInBooks].Count.HasValue)
                        {
                            response.TotalAllInBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.AllInBooks].Count.Value;
                        }
                        if (solrResult.JsonFacet.Facets.ContainsKey(DigibiebShopFilterType.CollectionAccess) && solrResult.JsonFacet.Facets[DigibiebShopFilterType.CollectionAccess].Count.HasValue)
                        {
                            response.TotalCollectionAccessBook = solrResult.JsonFacet.Facets[DigibiebShopFilterType.CollectionAccess].Count.Value;
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Exports the books data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        public byte[] Export(DigibiebBookListRequest request)
        {
            return _digibiebBookExporter.Export(request);
        }

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string RemoveAccessCodes(RemoveDigibiebAccessCodeRequest request)
        {
            var status = ResponseStatus.Success;
            if (request != null && request.AccessCodes.HasItem())
            {
                _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                if (AuthorizedAccessCode(request.CompanyId, request.AccessCodes.Select(x => x.Id).ToList()))
                {
                    var adminInfo = _digibiebUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(request.AdminUserId);
                    var customerCompanyName = _digibiebUnitOfWork.CompanyRepository.GetCompanyNameById(request.CompanyId);
                    var publisherChange = _digibiebAccessRightsManagement.RemoveDigibiebAccessCodes(request.AccessCodes);
                    if (!string.IsNullOrWhiteSpace(publisherChange))
                    {
                        var changesMade = AuditTrail.CompanyAccessToSource + " " + publisherChange;
                        var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade, ChangesMadeByUserId = request.AdminUserId, AdministratorName = adminInfo.FullName, AdministratorCompanyName = adminInfo.CompanyName, CustomerCompanyName = customerCompanyName, CompanyId = request.CompanyId, CustomerCompanyId = request.CompanyId };
                        _digibiebAccessRightsManagement.ExpireAccessCodeByCompany(request.CompanyId);
                        LogAccessCodeChange(log);
                    }
                    if (request.SourceIds.HasItem())
                    {
                        var mapBookLicense = Mapper.Map<ICollection<Model.BusinessModel.Publisher.BookPurchase>, ICollection<BookPurchase>>(request.BookPurchase);
                        _digibiebUnitOfWork.BookPurchaseRepository.SaveBooks(mapBookLicense);
                        _digibiebUnitOfWork.BookLicenseRepository.RemoveLicense(request.CompanyId, request.SourceIds);
                        _digibiebUnitOfWork.BookReadingLockRepository.DeleteBookUserLockBySources(request.SourceIds, request.CompanyId);
                    }
                }
                else
                {
                    status = ResponseStatus.NoAccess;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the users of locked book.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the users of locked book.
        /// </returns>
        public ICollection<AppUser> GetUsersOfLockedBook(int? sourceId, int companyId)
        {
            var users = new List<AppUser>();
            if (sourceId.HasValue && companyId > 0)
            {
                var appUsers = _digibiebUnitOfWork.BookReadingLockRepository.GetLockedBookUsers(sourceId, companyId, DateTime.Now.AddMinutes(-ConfigurationParameter.DigibiebLockPeriodInMinutes));
                if (appUsers.HasItem())
                {
                    users.AddRange(appUsers.Select(user => new AppUser
                    {
                        UserId = user.UserID,
                        Email = user.Email
                    }));
                }
            }
            return users;
        }

        /// <summary>
        /// Releases the lock.
        /// </summary>
        /// <param name="releaseBookUserLock">The release book user lock.</param>
        public void ReleaseLock(ReleaseBookUserLock releaseBookUserLock)
        {
            if (releaseBookUserLock != null)
            {
                _digibiebUnitOfWork.BookReadingLockRepository.UnlockBooks(releaseBookUserLock.UserIds, releaseBookUserLock.SourceId, releaseBookUserLock.CompanyId);
            }
        }

        /// <summary>
        /// Gets the book transaction history.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="startOffset">The start offset</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns book transaction history
        /// </returns>
        public TransactionHistoryOverview GetBookTransactionHistory(int? sourceId, int companyId, int startOffset, int pageSize)
        {
            var endOffset = GetEndOffset(startOffset, pageSize);
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            TransactionHistoryOverview transactionHistoryOverview = new TransactionHistoryOverview();
            var bookTransactionHistory = _digibiebUnitOfWork.BookPurchaseRepository.GetBookTransactionHistory(companyId, sourceId, startOffset, endOffset);
            if (bookTransactionHistory.HasData())
            {
                List<DigibiebBookTransactionHistory> transactionHistory = bookTransactionHistory.Tables[0].AsEnumerable().Select(x => new DigibiebBookTransactionHistory { BookPrice = x.Field<decimal>("Price"), Email = x.Field<string>("Email"), AddedFrom = x.Field<string>("AddedFrom"), License = x.Field<int>("License"), PurchasedDate = x.Field<DateTime>("PurchasedDate"), CustomerName = x.Field<string>("FullName"), Reference = x.Field<string>("Reference"), CreditUsed = x.Field<decimal>("CreditUsed") }).ToList();
                transactionHistoryOverview = new TransactionHistoryOverview() { TotalCount = bookTransactionHistory.Tables[0].Rows[0].Field<int>("TotalRows") };
                transactionHistoryOverview.TransactionHistories.AddRange(transactionHistory);
                var searchRequest = new LibraryBookTitleSearchRequest
                {
                    StartOffset = 0
                };
                searchRequest.SourceIds.Add(sourceId);
                var sources = _libraryBookTitleSearcher.GetLibraryBookTitles(searchRequest, string.Empty);
                if (sources.HasItem())
                {
                    transactionHistoryOverview.Source = sources.ElementAt(0).Source;
                }
            }
            return transactionHistoryOverview;
        }

        /// <summary>
        /// Assigned the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned digibieb access code
        /// </returns>
        private ICollection<Data.Entity.DTO.AccessCodesDTO> AssignedAccessCodes(int companyId)
        {
            return _digibiebUnitOfWork.CompanyAccessRepository.GetLibraryBookAccessCodesByCompany(companyId);
        }

        /// <summary>
        /// Gets the books list.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="response">The response.</param>
        private void GetBooksList(IList<SolrDocument> documents, ICollection<Data.Entity.DTO.AccessCodesDTO> companyAccessCodes, DigibiebBooklistResponse response)
        {
            var books = new List<DigibiebBook>();
            if (companyAccessCodes.HasItem())
            {
                foreach (var document in documents)
                {
                    var book = ConstructLibraryBook(document, companyAccessCodes);
                    if (book != null)
                    {
                        books.Add(book);
                    }
                }
            }
            if (books.HasItem())
            {
                response.Books.AddRange(books.OrderBy(x => x.Source).ThenBy(x => x.Publisher).ToList());
            }
        }

        /// <summary>
        /// Constructs the library book.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <returns>
        /// Return book library object
        /// </returns>
        private DigibiebBook ConstructLibraryBook(SolrDocument document, ICollection<Data.Entity.DTO.AccessCodesDTO> companyAccessCodes)
        {
            var accessCodeItem = companyAccessCodes.FirstOrDefault(x => document.GetValue<string[]>(SearchIndex.AccessCode).Contains(x.AccessCode1));
            DigibiebBook book;
            if (accessCodeItem == null) return null;
            book = new DigibiebBook { Source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault(), SourceId = document.GetValue<int?>(SearchIndex.SourceId) };
            if (book.Source != null && book.SourceId.HasValue)
            {
                book.LockStatus = BookStatus.Open;
                book.AccessCodeId = accessCodeItem.AccessCodeID;
                book.Isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                book.Publisher = document.GetValue<string>(SearchIndex.Publisher);
                book.Title = document.GetValue<string>(SearchIndex.TitleText);
                var license = _digibiebAllottedBooks.HasItem() ? _digibiebAllottedBooks.FirstOrDefault(x => book.SourceId == x.SourceId) : null;
                if (license != null)
                {
                    book.License = license.License;
                    book.AddedFrom = license.AddedFrom;
                    book.Email = license.Email;
                    book.CustomerName = license.CustomerName;
                    book.TransactionType = DigibiebBookExporter.GetTransactionType(license.AddedFrom, UiCultureCode);
                    if (license.PurchaseOn.HasValue)
                    {
                        book.PurchasedDate = license.PurchaseOn.Value;
                        book.OrderDate = CultureHelper.GetLongDateTime(UiCultureCode, license.PurchaseOn.Value);
                    }
                    if (license.BookPrice.HasValue)
                    {
                        book.Price = license.BookPrice.Value;
                        book.BookPrice = CultureHelper.FormatNumber(UiCultureCode, license.BookPrice.Value);
                    }
                    book.Reference = license.Reference;
                    var lockedBook = _lockedSource.HasItem() ? _lockedSource.Where(x => x.HasValue).FirstOrDefault(x => book.SourceId == x.Value) : null;
                    if (lockedBook != null)
                    {
                        book.LockStatus = BookStatus.Locked;
                    }
                }
                var authors = document.GetValue<string[]>(SearchIndex.Authors);
                if (authors.HasItem())
                {
                    book.Author = string.Join(", ", authors);
                }
            }
            return book;
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="applyFacet">The apply facet.</param>
        /// <param name="isApplyFilter">if set to true is apply filter.</param>
        /// <returns>
        /// Returns facets
        /// </returns>
        private ICollection<ISolrFacet> GetFacets(ICollection<string> applyFacet, bool isApplyFilter)
        {
            var facets = new List<ISolrFacet>();
            if (isApplyFilter)
            {
                foreach (var facetItem in applyFacet)
                {
                    if (string.Equals(facetItem, DigibiebShopFilterType.PurchasedBooks, StringComparison.OrdinalIgnoreCase) && _booksPurchasedFromShop.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.PurchasedBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _booksPurchasedFromShop.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    if (string.Equals(facetItem, DigibiebShopFilterType.NonBuyableBooks, StringComparison.OrdinalIgnoreCase) && _booksPurchasedFromAccessRight.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.NonBuyableBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _booksPurchasedFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    if (string.Equals(facetItem, DigibiebShopFilterType.AnnualPackageBooks, StringComparison.OrdinalIgnoreCase) && _annualPackageBooksFromAccessRight.HasItem())
                    {
                        facets.Add(new SolrJsonFacet(DigibiebShopFilterType.AnnualPackageBooks, JsonFacetType.Query)
                        {
                            QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _annualPackageBooksFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                        });
                    }
                    GetOtherFacets(facetItem, facets);
                }
            }
            else
            {
                if (applyFacet.Any(facetItem => string.Equals(facetItem, DigibiebShopFilterType.Publisher, StringComparison.OrdinalIgnoreCase)))
                {
                    facets.Add(new SolrFacetField(SearchIndex.Publisher));
                }
            }
            return facets;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="navigationRequest">The navigation request.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns solr query filter
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private ICollection<ISolrQuery> GetFilters(ICollection<DigibiebNavigationRequest> navigationRequest, ICollection<string> accessCodes)
        {
            var filters = new List<ISolrQuery>();
            if (accessCodes.HasItem())
            {
                filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes));
            }
            if (navigationRequest.HasItem())
            {
                foreach (var request in navigationRequest)
                {
                    if (string.Equals(request.Type, DigibiebShopFilterType.Publisher, StringComparison.OrdinalIgnoreCase))
                    {
                        filters.Add(new SolrFieldQuery(SearchIndex.Publisher, request.Value));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase))
                    {
                        _textSearch = request.Value;
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.LockedBooks, StringComparison.OrdinalIgnoreCase) && _lockedSource.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _lockedSource.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.PurchasedBooks, StringComparison.OrdinalIgnoreCase) && _booksPurchasedFromShop.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _booksPurchasedFromShop.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.NonBuyableBooks, StringComparison.OrdinalIgnoreCase) && _booksPurchasedFromAccessRight.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _booksPurchasedFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.AnnualPackageBooks, StringComparison.OrdinalIgnoreCase) && _annualPackageBooksFromAccessRight.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _annualPackageBooksFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.AllInBooks, StringComparison.OrdinalIgnoreCase) && _allInBooksFromAccessRight.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _allInBooksFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                    if (string.Equals(request.Type, DigibiebShopFilterType.CollectionAccess, StringComparison.OrdinalIgnoreCase) && _collectionAccess.HasItem())
                    {
                        filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _collectionAccess.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()));
                    }
                }
            }
            return filters;
        }

        /// <summary>
        /// Authorized the access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns true if having access else false.
        /// </returns>
        private bool AuthorizedAccessCode(int companyId, ICollection<int> accessCodes)
        {
            var companyAccessCodes = AssignedAccessCodes(companyId);
            if (companyAccessCodes.HasItem())
            {
                var accessCodeIds = companyAccessCodes.Select(x => x.AccessCodeID).Distinct().ToList();
                if (accessCodeIds.HasItem() && accessCodes.HasItem())
                {
                    var validAccessCodes = accessCodes.Distinct().ToList();
                    var invalidAccessCodes = validAccessCodes.Except(accessCodeIds).ToList();
                    if (invalidAccessCodes.HasItem())
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Books details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isApplyFilter">if set to true is apply filter.</param>
        /// <returns>
        /// Returns allocated books  
        /// </returns>
        private void GetAllottedBookLicense(int companyId, bool isApplyFilter)
        {
            _digibiebUnitOfWork.BookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var getBooksLicense = isApplyFilter ? _digibiebUnitOfWork.BookPurchaseRepository.GetBooksLicenseSourceIdsByCompanyId(companyId) : _digibiebUnitOfWork.BookPurchaseRepository.GetBooksLicense(companyId, null);
            if (getBooksLicense.HasData())
            {
                _digibiebAllottedBooks = isApplyFilter
                    ? getBooksLicense.Tables[0].AsEnumerable().Select(x => new Data.Entity.DTO.BookPurchaseDTO
                    {
                        SourceId = x.Field<int?>("SourceId"),
                        AddedFrom = x.Field<string>("AddedFrom")
                    }).ToList()
                    : getBooksLicense.Tables[0].AsEnumerable().Select(x => new Data.Entity.DTO.BookPurchaseDTO
                    {
                        CompanyId = x.Field<int>("CompanyId"),
                        License = x.Field<int>("License"),
                        SourceId = x.Field<int?>("SourceId"),
                        AddedFrom = x.Field<string>("AddedFrom"),
                        Reference = x.Field<string>("Reference"),
                        BookPrice = x.Field<decimal?>("Price"),
                        Email = x.Field<string>("Email"),
                        CustomerName = x.Field<string>("FullName"),
                        PurchaseOn = x.Field<DateTime?>("DateModified")
                    }).ToList();
                GetBooksAddedFromCount();
            }
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="rows">The rows.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="facets">The facets.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSolrResults(int start, int rows, ICollection<ISolrQuery> filters, ICollection<ISolrFacet> facets)
        {
            var queryConstructor = new QueryConstructor();
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            if (!string.IsNullOrWhiteSpace(_textSearch) && !LibraryHelper.IsIsbn(_textSearch))
            {
                queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = _textSearch, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            }
            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
            {
                Start = start,
                Rows = rows,
                OrderBy = new[] { new SortOrder(SearchIndex.SortNumber) },
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.BookPrice, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (filters.HasItem())
            {
                queryBuilder.FilterQueries.AddRange(filters);
            }
            if (facets.HasItem())
            {
                queryBuilder.Facet = new FacetParameters { Facets = new List<ISolrFacet>() };
                queryBuilder.Facet.Facets.AddRange(facets);
                queryBuilder.Facet.MinCount = 1;
                queryBuilder.Facet.Limit = -1;
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                SetExtraParams(queryBuilder, queryConstructor);
            }
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            if (LibraryHelper.IsIsbn(_textSearch))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, _textSearch));
            }
            queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
            {
                new SolrQuery("*")
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", _textSearch));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="applyFacet">The apply facet.</param>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        private void ParseSolrResult(ICollection<Data.Entity.DTO.AccessCodesDTO> companyAccessCodes, ICollection<string> applyFacet, SolrResult solrResult, DigibiebBooklistResponse response)
        {
            if (solrResult?.NumberFound > 0)
            {
                response.TotalCount = solrResult.NumberFound;
                if (solrResult.Documents.HasItem())
                {
                    GetBooksList(solrResult.Documents, companyAccessCodes, response);
                }
                ParseNavigation(solrResult, response);
                if (!applyFacet.Contains(DigibiebShopFilterType.LockedBooks))
                {
                    response.TotalLockedBook = 0;
                }
            }
        }

        /// <summary>
        /// Gets the end offset.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns end offset
        /// </returns>
        private static int GetEndOffset(int startOffset, int pageSize)
        {
            return startOffset != 0 ? pageSize + startOffset - 1 : pageSize + startOffset;
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="log">The log.</param>
        public void LogAccessCodeChange(ApplicationUsageLog log)
        {
            if (log != null)
            {
                var logRequestData = new ApplicationUsageLog
                {
                    Timestamp = DateTime.Now,
                    EventId = log.EventId,
                    ChangesMade = log.ChangesMade,
                    ChangesMadeByUserId = log.ChangesMadeByUserId,
                    UserId = log.UserId,
                    AdministratorName = log.AdministratorName,
                    AdministratorCompanyName = log.AdministratorCompanyName,
                    CustomerCompanyName = log.CustomerCompanyName,
                    CustomerCompanyId = log.CompanyId,
                    SubSiteId = log.SubSiteId
                };
                _log.LogApplicationUsage(logRequestData);
            }

        }

        /// <summary>
        /// Gets the total locked books.
        /// </summary>
        /// <param name="sourceIds">The source ids.</param>
        /// <param name="count">The count.</param>
        /// <returns>Returns the total locked books</returns>
        private int GetTotalLockedBooks(IEnumerable<string> sourceIds, int count)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = count,
                Fields = new[] { SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceIds) {Operator = QueryOperator.Or}
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.NumberFound;
        }

        /// <summary>
        /// Generates the navigation items.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <returns>
        /// Returns navigation items
        /// </returns>
        private static ICollection<DigibiebNavigationItem> GenerateNavigationItems(DataTable purchasedBooks)
        {
            var digibiebNavigationItems = new List<DigibiebNavigationItem>();
            digibiebNavigationItems.AddRange(purchasedBooks.AsEnumerable().Select(x => new DigibiebNavigationItem { Value = x.Field<int>("CompID").ToString(CultureInfo.InvariantCulture), DisplayText = x.Field<string>("Name"), Count = x.Field<int>("BookCount"), NavigationType = string.Empty }));
            return digibiebNavigationItems;
        }

        /// <summary>
        /// Gets the company statistic.
        /// </summary>
        /// <param name="navigationRequest">The navigation request.</param>
        /// <param name="response">The response.</param>
        /// <param name="isSearchTriggered">if set to true then is search triggered.</param>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="isExport">if set to true then is export.</param>
        private void GetCompanyStatistic(ICollection<DigibiebNavigationRequest> navigationRequest, DigibiebBooklistResponse response, bool isSearchTriggered, int pageNumber, bool isExport)
        {
            List<int?> sourceIds = null;
            ICollection<LibraryBook> sources = null;
            var searchRequest = new LibraryBookTitleSearchRequest();
            var isGetCompanyStatistic = true;
            if (navigationRequest.HasItem())
            {
                foreach (var searchText in navigationRequest.Where(x => string.Equals(x.Type, DigibiebShopFilterType.Search, StringComparison.OrdinalIgnoreCase)).Select(x => x.Value))
                {
                    searchRequest.SearchText = searchText;
                    sources = _libraryBookTitleSearcher.GetLibraryBookTitles(searchRequest, string.Empty);
                    if (sources != null)
                    {
                        sourceIds = sources.Select(x => x.SourceId).ToList();
                        response.TotalSourceCount = sourceIds.Count;
                    }
                }
                if (!sourceIds.HasItem())
                {
                    isGetCompanyStatistic = false;
                }
            }
            if (isGetCompanyStatistic)
            {
                var navigationStatistic = _digibiebUnitOfWork.BookPurchaseRepository.GetCompanyStatistic(sourceIds);
                if (navigationStatistic.HasData())
                {
                    var navigationItems = GenerateNavigationItems(navigationStatistic.Tables[0]);
                    if (isSearchTriggered && sources != null && sourceIds.Count.Equals(1))
                    {
                        var companyListItems = new List<int>();
                        companyListItems.AddRange(navigationStatistic.Tables[0].AsEnumerable().Select(x => x.Field<int>("CompID")));
                        var resultBooks = _digibiebUnitOfWork.BookPurchaseRepository.GetBookByCompany(sourceIds, GetOffset(pageNumber), GetRows(pageNumber), null, isExport, companyListItems, false);
                        if (resultBooks.HasData())
                        {
                            ConstructBook(sources, response, resultBooks);
                        }
                    }
                    if (navigationItems.HasItem())
                    {
                        response.NavigationGroup.Add(new DigibiebNavigationGroup { DisplayText = TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode), Field = DigibiebShopFilterType.Company });
                        response.NavigationGroup.ElementAt(0).NavigationItems.AddRange(navigationItems);
                    }
                }
            }
        }

        /// <summary>
        /// Constructs the book.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <param name="response">The response.</param>
        /// <param name="resultBooks">The result books.</param>
        private void ConstructBook(ICollection<LibraryBook> sources, DigibiebBooklistResponse response, DataSet resultBooks)
        {
            if (resultBooks.HasData())
            {
                response.TotalCount = resultBooks.Tables[0].Rows[0].Field<int>("TotalRows");
                response.Books.AddRange(resultBooks.Tables[0].AsEnumerable().Select(x => new DigibiebBook
                {
                    BookPrice = CultureHelper.FormatNumber(UiCultureCode, x.Field<decimal>("Price")),
                    Price = x.Field<decimal>("Price"),
                    License = x.Field<int>("License"),
                    CompanyName = x.Field<string>("Name"),
                    CompanyId = x.Field<int>("CompId"),
                    Publisher = sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.Publisher,
                    Isbn = sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.Isbn,
                    Author = sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.Author,
                    SourceId = sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.SourceId,
                    Source = sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.Source,
                    LockStatus = GetLockedStatus(x.Field<int>("CompId"), sources?.FirstOrDefault(y => y.SourceId == x.Field<int?>("SourceId"))?.SourceId)
                }).ToList());
            }
        }

        /// <summary>
        /// Gets the locked status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetLockedStatus(int companyId, int? sourceId)
        {
            GetAllottedBookLicense(companyId, false);
            var lockedBooks = _digibiebUnitOfWork.BookReadingLockRepository.GetLockedBookByCompany(companyId, DateTime.Now.AddMinutes(-ConfigurationParameter.DigibiebLockPeriodInMinutes));
            _lockedSource = lockedBooks.HasItem() ? lockedBooks.Select(x => x).Distinct().ToList() : null;
            var locks = BookStatus.Open;
            var license = _digibiebAllottedBooks.HasItem() ? _digibiebAllottedBooks.FirstOrDefault(x => sourceId == x.SourceId && companyId == x.CompanyId) : null;
            if (license != null)
            {
                var lockedBook = _lockedSource.HasItem() ? _lockedSource.Where(x => x.HasValue).FirstOrDefault(x => sourceId == x.Value) : null;
                if (lockedBook != null)
                {
                    locks = BookStatus.Locked;
                }
            }
            return locks;
        }

        /// <summary>
        /// Gets the start offset.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns Offset
        /// </returns>
        private static int GetOffset(int currentPage)
        {
            return currentPage > 0 ? ((currentPage - 1) * ConfigurationParameter.PageSizeForAdminModule) + 1 : 1;
        }

        /// <summary>
        /// Gets the rows.
        /// </summary>
        /// <param name="currentPage">The current page.</param>
        /// <returns>
        /// Returns next rows
        /// </returns>
        private static int GetRows(int currentPage)
        {
            return currentPage > 0 ? currentPage * ConfigurationParameter.PageSizeForAdminModule : ConfigurationParameter.PageSizeForAdminModule;
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        private void ParseNavigation(SolrResult solrResult, DigibiebBooklistResponse response)
        {
            if (solrResult.FacetFields != null && solrResult.FacetFields.HasItem() && solrResult.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                response.NavigationGroup.Add(new DigibiebNavigationGroup { DisplayText = TextResourceManager.GetResource(TextResourceKeys.Publisher, UiCultureCode), Field = SearchIndex.Publisher });
                response.NavigationGroup.ElementAt(0).NavigationItems.AddRange(solrResult.FacetFields[SearchIndex.Publisher].OrderBy(x => x.Key).Select(item => new DigibiebNavigationItem { DisplayText = item.Key, Value = item.Key, Count = item.Value }).ToList());
            }
        }

        /// <summary>
        /// Gets the books added from count.
        /// </summary>
        private void GetBooksAddedFromCount()
        {
            _booksPurchasedFromAccessRight = _digibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.Access).Select(x => x.SourceId).Distinct().ToList();
            _booksPurchasedFromShop = _digibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.Shopping || x.AddedFrom == DigibiebAddedFromType.ShoppingCredit).Select(x => x.SourceId).Distinct().ToList();
            _annualPackageBooksFromAccessRight = _digibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.AnnualPackage).Select(x => x.SourceId).Distinct().ToList();
            _allInBooksFromAccessRight = _digibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.AccessAllIn).Select(x => x.SourceId).Distinct().ToList();
            _collectionAccess = _digibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.CollectionAccess).Select(x => x.SourceId).Distinct().ToList();
        }

        /// <summary>
        /// Gets the other facets.
        /// </summary>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="facets">The facets.</param>
        private void GetOtherFacets(string facetItem, ICollection<ISolrFacet> facets)
        {
            if (string.Equals(facetItem, DigibiebShopFilterType.AllInBooks, StringComparison.OrdinalIgnoreCase) && _allInBooksFromAccessRight.HasItem())
            {
                facets.Add(new SolrJsonFacet(DigibiebShopFilterType.AllInBooks, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _allInBooksFromAccessRight.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                });
            }

            if (string.Equals(facetItem, DigibiebShopFilterType.CollectionAccess, StringComparison.OrdinalIgnoreCase) && _collectionAccess.HasItem())
            {
                facets.Add(new SolrJsonFacet(DigibiebShopFilterType.CollectionAccess, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _collectionAccess.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                });
            }
        }

        /// <summary>
        /// Gets the book info.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="isApplyFilter">if set to true is apply filter.</param>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="digibiebShopFilterTypes">The digibieb shop filter types.</param>
        /// <returns>Returns the books</returns>
        private SolrResult GetBooksInfo(DigibiebBookListRequest request, bool isApplyFilter, ICollection<Data.Entity.DTO.AccessCodesDTO> companyAccessCodes, ICollection<string> digibiebShopFilterTypes)
        {
            SolrResult solrResult = null;
            var startOffset = GetOffset(request.PageNumber) - 1;
            GetAllottedBookLicense(request.CompanyId, isApplyFilter);
            var accessCodes = companyAccessCodes.Select(x => x.AccessCode1).Distinct().ToList();
            if (accessCodes.HasItem())
            {
                if (!isApplyFilter)
                {
                    var lockedBooks = _digibiebUnitOfWork.BookReadingLockRepository.GetLockedBookByCompany(request.CompanyId, DateTime.Now.AddMinutes(-ConfigurationParameter.DigibiebLockPeriodInMinutes));
                    _lockedSource = lockedBooks.HasItem() ? lockedBooks.Select(x => x).Distinct().ToList() : null;
                }
                var filters = GetFilters(request.NavigationRequest, accessCodes);
                solrResult = GetSolrResults(startOffset, isApplyFilter ? 0 : ConfigurationParameter.PageSizeForAdminModule, filters, GetFacets(digibiebShopFilterTypes, isApplyFilter));
            }
            return solrResult;
        }

        /// <summary>
        /// Gets the digibieb shop filter types.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the digibieb shop filter types.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private ICollection<string> GetDigibiebShopFilterTypes(DigibiebBookListRequest request)
        {
            var digibiebShopFilterTypes = new List<string> { DigibiebShopFilterType.Publisher, DigibiebShopFilterType.PurchasedBooks, DigibiebShopFilterType.NonBuyableBooks, DigibiebShopFilterType.LockedBooks, DigibiebShopFilterType.AnnualPackageBooks, DigibiebShopFilterType.AllInBooks, DigibiebShopFilterType.CollectionAccess };
            return !request.NavigationRequest.HasItem() ? digibiebShopFilterTypes : digibiebShopFilterTypes.Except(request.NavigationRequest.Select(x => x.Type).ToList()).ToList();
        }

        #endregion
    }
}
