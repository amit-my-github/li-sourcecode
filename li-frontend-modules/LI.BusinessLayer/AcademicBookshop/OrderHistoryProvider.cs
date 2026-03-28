using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using FilterItem = LI.Model.BusinessModel.AcademicBookshop.Navigation.FilterItem;
using NavigationUtility = LI.BusinessLayer.Search.Navigation.NavigationUtility;

namespace LI.BusinessLayer.AcademicBookshop
{

    /// <summary>
    /// Bookshop provider class
    /// </summary>
    public class OrderHistoryProvider : BusinessBase, IOrderHistoryProvider
    {
        #region Member variables

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The publishers filter
        /// </summary>
        private ICollection<string> _publishersFilter;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        public OrderHistoryProvider(string subSiteCode, IBookshopOrderRepository bookshopOrderRepository)
        {
            _bookshopOrderRepository = bookshopOrderRepository;
            _publishersFilter = new List<string>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the orders history.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns orders history information.
        /// </returns>
        public OrderHistoryResponse GetOrdersHistory(OrderHistoryRequest request)
        {
            if (request == null) return null;
            _publishersFilter.Clear();
            var startOffset = GetStartOffset(request.PageNumber);
            var rows = GetRows(request.PageNumber);
            _bookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var filters = NavigationUtility.ParseNavigation(request.SelectedFilters);
            GetFilters(filters);
            var ordersHistory = _bookshopOrderRepository.GetOrdersHistory(request.UserId, _publishersFilter, request.SearchText, startOffset, rows);
            return GetResponse(ordersHistory);
        }

        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns order information
        /// </returns>
        public Order GetOrderItems(OrderRequest request)
        {
            if (request == null) return null;
            var order = new Order();
            var orderInformation = _bookshopOrderRepository.GetOrderItems(request.UserId, request.OrderId);
            if (orderInformation != null)
            {
                order.CustomerOrderReference = orderInformation.CustomerOrderReference;
                order.Status = GetStatus(orderInformation.Status);
                order.OrderDate = orderInformation.OrderDate;
                order.OrderTotal = orderInformation.OrderTotal;
                order.FormattedOrderTotal = CultureHelper.FormatNumber(UiCultureCode, orderInformation.OrderTotal, 2);
                order.OrderCurrency = orderInformation.OrderCurrency;
                order.PaymentProviderName = orderInformation.PaymentProviderName;
                order.Discount = orderInformation.Discount;
                order.FormattedDiscount = CultureHelper.FormatNumber(UiCultureCode, orderInformation.Discount, 2);
                if (orderInformation.BookshopOrderItems.HasItem())
                {
                    foreach (var item in orderInformation.BookshopOrderItems)
                    {
                        order.OrderItems.Add(new OrderItem()
                        {
                            DocumentId = item.DocumentId,
                            Authors = item.Authors,
                            Publisher = item.Publisher,
                            ProductId = item.ProductId,
                            ProductName = item.ProductName,
                            ActualPrice = item.ActualPrice,
                            FormattedActualPrice = CultureHelper.FormatNumber(UiCultureCode, item.ActualPrice, 2),
                            RegularPrice = item.RegularPrice,
                            FormattedRegularPrice = CultureHelper.FormatNumber(UiCultureCode, item.RegularPrice, 2)
                        });
                    }
                }
            }
            return order;
        }

        /// <summary>
        /// Gets the order history identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns order Id</returns>
        public long GetOrderHistoryId(long orderId, int userId)
        {
            return _bookshopOrderRepository.GetOrderHistoryId(orderId, userId);
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Status 
        /// </returns>
        private string GetStatus(string value)
        {
            string status;
            switch (value)
            {
                case BookshopOrderStatus.Pending:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusPending, UiCultureCode);
                    break;
                case BookshopOrderStatus.SuccessWithPaymentConfirmed:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusSuccessPaymentConfirmed, UiCultureCode);
                    break;
                case BookshopOrderStatus.SuccessWithPaymentConfirmationPending:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusPaymentConfirmationPending, UiCultureCode);
                    break;
                case BookshopOrderStatus.Cancel:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusCancel, UiCultureCode);
                    break;
                case BookshopOrderStatus.AccessRevoked:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusAccessRevoked, UiCultureCode);
                    break;
                case BookshopOrderStatus.SuccessWithFreeAccess:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusFreeAccess, UiCultureCode);
                    break;
                default:
                    status = TextResourceManager.GetResource(TextResourceKeys.OrderStatusFail, UiCultureCode);
                    break;
            }
            return status;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Returns filters
        /// </returns>
        private void GetFilters(IDictionary<int, ICollection<RawFilter>> filters)
        {
            if (filters != null && filters.Count > 0)
            {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var item in filters.Where(item => item.Value != null))
                {
                    if (item.Value.Count > 0)
                    {
                        foreach (var rawFilter in item.Value.Where(x => x.Values.Count > 0).ToList())
                        {
                            if (string.Equals(rawFilter.Field, FilterType.Publisher, StringComparison.OrdinalIgnoreCase))
                            {
                                _publishersFilter = rawFilter.Values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v).ToList();
                            }
                        }
                    }
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            }
        }

        /// <summary>
        /// Gets the start offset.
        /// </summary>
        /// <param name="currentPageIndex">Index of the current page.</param>
        /// <returns>
        /// Return start off set
        /// </returns>
        private static int GetStartOffset(int currentPageIndex)
        {
            return currentPageIndex > 1 ? ((currentPageIndex - 1) * ConfigurationParameter.PageSizeForAcademicBookshop) + 1 : 1;
        }

        /// <summary>
        /// Gets the rows.
        /// </summary>
        /// <param name="currentPageIndex">Index of the current page.</param>
        /// <returns>
        /// Returns number of rows
        /// </returns>
        private static int GetRows(int currentPageIndex)
        {
            return currentPageIndex > 1 ? currentPageIndex * ConfigurationParameter.PageSizeForAcademicBookshop : ConfigurationParameter.PageSizeForAcademicBookshop;
        }

        /// <summary>
        /// Gets the response.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns></returns>
        private OrderHistoryResponse GetResponse(DataSet data)
        {
            var response = new OrderHistoryResponse
            {
                TotalCount = GetTotalCount(data),
            };
            var filters = GetNavigationFilters(data, response.TotalCount);
            if (filters.HasItem())
            {
                response.Filters.AddRange(filters);
            }
            var ordersHistory = GetOrders(data);
            if (ordersHistory.HasItem())
            {
                response.Orders.AddRange(ordersHistory);
            }
            return response;
        }

        /// <summary>
        /// Gets the total count.
        /// </summary>
        /// <param name="results">The results.</param>
        /// <returns>
        /// Returns total number of records
        /// </returns>
        private static int GetTotalCount(DataSet results)
        {
            return results.HasData(0) ? results.Tables[0].Rows[0].Field<int>("Counts") : 0;
        }

        /// <summary>
        /// Gets the navigation filters.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="totalResult">The total result.</param>
        /// <returns>
        /// Returns navigation filters
        /// </returns>
        private ICollection<FilterGroup> GetNavigationFilters(DataSet data, int totalResult)
        {
            var filtersGroups = new List<FilterGroup>();
            var publisher = GetPublisherNavigation(data);
            if (publisher != null)
            {
                filtersGroups.Add(publisher);
            }
            filtersGroups = filtersGroups.Where(g => !(g.NavigationItems.Count == 1 && g.NavigationItems.First().Count == totalResult)).OrderBy(g => g.SortingPriority).Select(g => g).ToList();
            return filtersGroups;
        }

        /// <summary>
        /// Gets the publisher navigation.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns publisher filters
        /// </returns>
        private FilterGroup GetPublisherNavigation(DataSet data)
        {
            var publisherGroup = new FilterGroup();
            if (data.HasData(1))
                foreach (DataRow row in data.Tables[1].Rows)
                {
                    publisherGroup.NavigationItems.Add(new FilterItem() { Count = row.Field<int>("Counts"), DisplayText = row.Field<string>("Publisher"), Value = row.Field<string>("Publisher") });
                }
            publisherGroup.DisplayText = TextResourceManager.GetResource(TextResourceKeys.Publisher, UiCultureCode);
            publisherGroup.Field = FilterType.Publisher;
            return publisherGroup;
        }

        /// <summary>
        /// Gets the orders.
        /// </summary>
        /// <param name="results">The results.</param>
        /// <returns>
        /// Returns orders items 
        /// </returns>
        private ICollection<Order> GetOrders(DataSet results)
        {
            var ordersHistory = new List<Order>();
            if (results.HasData(2))
            {
                foreach (DataRow row in results.Tables[2].Rows)
                {
                    var orderHistory = Mapper.Map<DataRow, Order>(row);
                    orderHistory.Status = GetStatus(orderHistory.Status);
                    orderHistory.FormattedOrderTotal = CultureHelper.FormatNumber(UiCultureCode, orderHistory.OrderTotal, 2);
                    orderHistory.FormattedDiscount = CultureHelper.FormatNumber(UiCultureCode, orderHistory.Discount, 2);
                    ordersHistory.Add(orderHistory);
                }
            }
            return ordersHistory;
        }

        #endregion

    }
}