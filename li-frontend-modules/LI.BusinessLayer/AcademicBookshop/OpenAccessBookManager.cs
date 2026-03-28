using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using BookshopOrderItem = LI.Data.Entity.BookshopOrderItem;


namespace LI.BusinessLayer.AcademicBookshop
{

    /// <summary>
    /// Open Access Book Manager Class
    /// </summary>
    public class OpenAccessBookManager : BusinessBase, IOpenAccessBookManager
    {
        #region Member variables

        /// <summary>
        /// The book metadata provider
        /// </summary>
        private readonly IBookMetadataProvider _bookMetadataProvider;

        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopUnitOfWork _bookshopUnitOfWork;

        /// <summary>
        /// The user level access rights helper
        /// </summary>
        private readonly IUserLevelAccessRightsHelper _userLevelAccessRightsHelper;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BasketManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookMetadataProvider">The book metadata provider.</param>
        /// <param name="bookshopUnitOfWork">The bookshop unit of work.</param>
        /// <param name="userLevelAccessRightsHelper">The user level access rights helper.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public OpenAccessBookManager(string subSiteCode, IBookMetadataProvider bookMetadataProvider, IBookshopUnitOfWork bookshopUnitOfWork, IUserLevelAccessRightsHelper userLevelAccessRightsHelper, ISolrSearcher solrSearcher, IAccessCodeRepository accessCodeRepository, ISubSiteInformation subSiteInformation, ILogger logger)
        {
            _bookMetadataProvider = bookMetadataProvider;
            _bookshopUnitOfWork = bookshopUnitOfWork;
            _userLevelAccessRightsHelper = userLevelAccessRightsHelper;
            _solrSearcher = solrSearcher;
            _accessCodeRepository = accessCodeRepository;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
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
            _userLevelAccessRightsHelper.SubSiteCode = subSiteCode;
            _bookMetadataProvider.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;

        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userLevelAccessRightsHelper.UiCultureCode = uiCultureCode;
            _bookMetadataProvider.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;

        }

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return bookshop basket
        /// </returns>
        public string AddOpenAccess(ProductRequest request)
        {
            if (request.UserId > 0 && !string.IsNullOrWhiteSpace(request.ProductId))
            {

                if (string.IsNullOrEmpty(_bookshopUnitOfWork.BookshopOrderItemRepository.GetFreeProductId(request.UserId, request.ProductId)))
                {
                    if (IsAccessCodeExistInDb(request.ProductId))
                    {
                        var userAffiliationData = _bookshopUnitOfWork.AppUserRepository.GetAffiliationTypeOfUser(request.UserId);
                        var universityUserType = string.Empty;
                        var isUniversityUser = false;
                        var isAlumniCompanyUser = false;
                        if (userAffiliationData != null)
                        {
                            isUniversityUser = string.Equals(userAffiliationData.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase);
                            isAlumniCompanyUser = string.Equals(userAffiliationData.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase);
                            if(!string.IsNullOrWhiteSpace(userAffiliationData.AffiliationType))
                            { 
                                universityUserType = UniversityUserAffiliationHelper.GetUniversityUserType(userAffiliationData.AffiliationType, userAffiliationData.UniversityEmployeeType); 
                            }
                        }
                        var openAccessBooks = _bookshopUnitOfWork.OpenAccessBookRepository.GetOpenAccessBooks(universityUserType);
                        _bookMetadataProvider.IsOpenAccessBook = true;
                        var bookInfo = _bookMetadataProvider.GetBooksInformation(new List<string> { request.ProductId });
                        if (bookInfo != null && bookInfo.Count > 0)
                        {
                            var book = bookInfo.First();
                            if (book.Price == (decimal)BookPrice.MinimumAcademicBookshopPrice || BooksProvider.IsFree(book.Isbn, openAccessBooks, universityUserType, isUniversityUser, isAlumniCompanyUser))
                            {
                                var userBasicInfo = _bookshopUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                                var bookshopOrder = new LI.Data.Entity.BookshopOrder
                                {
                                    UserId = request.UserId,
                                    EmailAddress = userBasicInfo.Email,
                                    OrderType = BookshopOrderType.FreeAccess,
                                    CustomerOrderReference = Guid.NewGuid().ToString(),
                                    Status = BookshopOrderStatus.SuccessWithFreeAccess,
                                    OrderCurrency = "€"
                                };
                                if (!string.IsNullOrWhiteSpace(universityUserType))
                                {
                                    bookshopOrder.UniversityUserType = universityUserType;
                                }
                                var bookshopOrderId = _bookshopUnitOfWork.BookshopOrderRepository.Add(bookshopOrder);
                                if (bookshopOrderId > 0)
                                {
                                    var bookshopOrderItem = new BookshopOrderItem
                                    {
                                        BookshopOrderId = bookshopOrderId,
                                        DocumentId = book.DocumentId,
                                        ProductId = book.Isbn,
                                        ProductName = book.PrimaryTitle,
                                        Publisher = book.Publisher,
                                        Authors = book.Authors,
                                        Quantity = 1
                                    };
                                    _bookshopUnitOfWork.BookshopOrderItemRepository.Add(new List<BookshopOrderItem>() { bookshopOrderItem });
                                    _userLevelAccessRightsHelper.AddAccessOfBooks(request.UserId, new List<string> { request.ProductId }, UserLevelAccessAddedFrom.AcademicBookshopFreeAccess);
                                    LogEvent(request.ProductId, request.UserId, userBasicInfo.Email, BookshopResponseStatus.OpenAccessGranted, bookshopOrderItem);
                                }
                                return BookshopResponseStatus.OpenAccessGranted;
                            }
                            else
                            {
                                return BookshopResponseStatus.OpenAccessNotAllowed;
                            }

                        }
                    }
                    else
                    {
                        return ResponseStatus.NoAccessCodeFoundInDatabase;
                    }
                }
                else
                {
                    return BookshopResponseStatus.OpenAccessAlreadyGranted;
                }
            }
            return BookshopResponseStatus.OpenAccessNotAllowed;
        }

        /// <summary>
        /// Gets the open access status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Returns status of free product
        /// </returns>
        public string GetOpenAccessStatus(int userId, string productId)
        {
            if (!string.IsNullOrEmpty(_bookshopUnitOfWork.BookshopOrderItemRepository.GetFreeProductId(userId, productId)))
            {
                return BookshopResponseStatus.OpenAccessAlreadyGranted;
            }
            else
            {
                _bookMetadataProvider.IsOpenAccessBook = true;
                var bookInfo = _bookMetadataProvider.GetBooksInformation(new List<string> { productId });
                if (bookInfo != null && bookInfo.Count == 0)
                {
                    return OperationStatus.BookNotFound;
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the book information from solr.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// true if access code exist in database otherwise return false
        /// </returns>
        private bool IsAccessCodeExistInDb(string productId)
        {
            var isExist = true;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.AccessCode },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrRangeQuery<float?>(SearchIndex.BookPrice, BookPrice.MinimumAcademicBookshopPrice, null),
                    new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, productId) {Operator = QueryOperator.Or}
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0 && result.Documents.HasItem())
            {
                var accessCode = result.Documents[0].GetValue<string[]>(SearchIndex.AccessCode).First(y => y.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase));
                isExist = !string.IsNullOrWhiteSpace(_accessCodeRepository.GetAccessCode(accessCode));
            }
            return isExist;
        }

        /// <summary>
        /// Logs the event.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userEmail">The user email.</param>
        /// <param name="status">The status.</param>
        /// <param name="basketItem">The basket item.</param>
        private void LogEvent(string productId, int userId, string userEmail, string status, BookshopOrderItem basketItem)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.AcademicBookshopFreeAccessAdded,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                Publisher = basketItem?.Publisher ?? string.Empty,
                BookTitle = basketItem?.ProductName ?? string.Empty,
                Remarks = status,
                BookPrice = (float)(basketItem?.RegularPrice ?? new decimal(0.0)),
                UserEmailAddress = userEmail
            };
            logRequestData.IsbnIssn.Add(productId);
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion
    }

}