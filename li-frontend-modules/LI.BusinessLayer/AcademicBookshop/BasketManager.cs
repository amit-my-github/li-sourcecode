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
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;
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
using System.Text;


namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Basket manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class BasketManager : BusinessBase, IBasketManager
    {
        #region Member variables

        /// <summary>
        /// The intershop service client
        /// </summary>
        private readonly IIntershopServiceClient _intershopServiceClient;

        /// <summary>
        /// The bookshop order item repository
        /// </summary>
        private readonly IBookshopOrderItemRepository _bookshopOrderItemRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The bookshop basket item repository
        /// </summary>
        private readonly IBookshopBasketItemRepository _bookshopBasketItemRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BasketManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="intershopServiceClient">The intershop service client.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="bookshopOrderItemRepository">The bookshop order item repository.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="bookshopBasketItemRepository">The bookshop basket item repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public BasketManager(string subSiteCode, IIntershopServiceClient intershopServiceClient, ISolrSearcher solrSearcher, IBookshopOrderItemRepository bookshopOrderItemRepository, IAccessCodeRepository accessCodeRepository, ISubSiteInformation subSiteInformation, IBookshopBasketItemRepository bookshopBasketItemRepository, ILogger logger, IAppUserRepository appUserRepository)
        {
            _intershopServiceClient = intershopServiceClient;
            _bookshopOrderItemRepository = bookshopOrderItemRepository;
            _solrSearcher = solrSearcher;
            _accessCodeRepository = accessCodeRepository;
            _subSiteInformation = subSiteInformation;
            _bookshopBasketItemRepository = bookshopBasketItemRepository;
            _logger = logger;
            _appUserRepository = appUserRepository;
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
            _intershopServiceClient.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _intershopServiceClient.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string RemoveProduct(int userId, string productId)
        {
            var status = OperationStatus.InvalidRequest;
            if (userId > 0 && !string.IsNullOrWhiteSpace(productId))
            {
                _intershopServiceClient.UserId = userId;
                var basketItemDetails = _bookshopBasketItemRepository.GetBasketItemDetails(productId, userId);
                status = _intershopServiceClient.RemoveProduct(productId);
                LogMessage(userId, productId, "RemoveProduct", status);
                if (string.Equals(status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    LogRemovedProductDetails(productId, userId, basketItemDetails);
                }
            }

            return status;
        }

        /// <summary>
        /// Adds the product.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <returns>
        /// Return bookshop basket
        /// </returns>
        public string AddProduct(int userId, string productId)
        {
            var status = OperationStatus.InvalidRequest;
            if (userId > 0 && !string.IsNullOrWhiteSpace(productId))
            {
                if (!string.IsNullOrWhiteSpace(_bookshopOrderItemRepository.GetProductId(userId, productId)))
                {
                    return OperationStatus.BookAlreadyPurchased;
                }
                _intershopServiceClient.UserId = userId;
                status = IsAccessCodeExistInDb(productId) ? _intershopServiceClient.AddProduct(productId) : ResponseStatus.NoAccessCodeFoundInDatabase;
                LogMessage(userId, productId, "AddProduct", status);
                var userBasicInfo = _appUserRepository.GetBasicInformation(userId);
                var basketItem = _bookshopBasketItemRepository.GetBasketItemDetails(productId, userId);
                LogEvent(productId, userId, userBasicInfo?.CompID ?? 0, userBasicInfo?.Email, status, basketItem);
            }
            return status;
        }

        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="productId">The product identifier.</param>
        /// <param name="action">The action.</param>
        /// <param name="status">The status.</param>
        private static void LogMessage(int userId, string productId, string action, string status)
        {
            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, OperationStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var message = new StringBuilder();
                message.Append(BookshopLoggingInfo.Bookshop);
                message.Append(BookshopLoggingInfo.UserId + userId.ToString(CultureInfo.InvariantCulture) + " ");
                message.Append(BookshopLoggingInfo.ResponseStatus + status + " ");
                message.Append(BookshopLoggingInfo.ProductId + productId + " ");
                message.Append(BookshopLoggingInfo.Action + action + " ");
                ApplicationLogManager.Logger.Warn(message);
            }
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
                    new SolrRangeQuery<float?>(SearchIndex.BookPrice, BookPrice.MinimumPrice, null),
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
        /// <param name="companyId">The company identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="userEmail">The user email.</param>
        /// <param name="basketItem">The basket item.</param>
        private void LogEvent(string productId, int userId, int companyId, string userEmail, string status, BookshopBasketItem basketItem)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.ProductAddedToCart,
                Timestamp = DateTime.Now,
                UserId = userId,
                CompanyId = companyId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                Publisher = basketItem?.Publisher ?? string.Empty,
                BookTitle = basketItem?.ProductName ?? string.Empty,
                Remarks = status,
                BookPrice = (float) (basketItem?.RegularPrice ?? new decimal(0.0)),
                UserEmailAddress = userEmail
            };
            logRequestData.IsbnIssn.Add(productId);
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Logs the removed product details.
        /// </summary>
        /// <param name="productId">The product identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="basketItem">The basket item.</param>
        private void LogRemovedProductDetails(string productId, int userId, BookshopBasketItem basketItem)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.ProductRemovedFromCart,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                Publisher = basketItem.Publisher,
                BookTitle = basketItem.ProductName
            };
            logRequestData.IsbnIssn.Add(productId);
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}