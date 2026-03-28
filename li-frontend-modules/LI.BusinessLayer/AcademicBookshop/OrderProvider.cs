using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Resources.Localization;
using System;
using System.Data;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Order provider class
    /// </summary>
    public class OrderProvider : BusinessBase, IOrderProvider
    {
        #region Member variables

        /// <summary>
        /// The bookshop payment callback tracker repository
        /// </summary>
        private readonly IBookshopPaymentCallbackTrackerRepository _bookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopPaymentCallbackTrackerRepository">The bookshop payment callback tracker repository.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        public OrderProvider(string subSiteCode, IBookshopPaymentCallbackTrackerRepository bookshopPaymentCallbackTrackerRepository, IBookshopOrderRepository bookshopOrderRepository)
        {
            _bookshopPaymentCallbackTrackerRepository = bookshopPaymentCallbackTrackerRepository;
            _bookshopOrderRepository = bookshopOrderRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validates the order confirmation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of order confirmation request</returns>
        public string ValidateOrderConfirmation(OrderConfirmationRequest request)
        {
            var status = OperationStatus.InvalidRequest;
            if (request != null && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.TrackerId) && !string.IsNullOrWhiteSpace(request.Status))
            {
                var orderPaymentCallbackTracker = _bookshopPaymentCallbackTrackerRepository.GetOrderTracking(request.UserId, request.TrackerId);
                if (orderPaymentCallbackTracker != null)
                {
                    if (orderPaymentCallbackTracker.AcknowledgedOn.HasValue)
                    {
                        status = OperationStatus.OrderAlreadyAcknowledged;
                    }
                    else
                    {
                        if (orderPaymentCallbackTracker.CreatedOn >= DateTime.Now.AddMinutes(-1 * IntershopActivity.OrderConfirmationExpiredAfterMinutes))
                        {
                            _bookshopPaymentCallbackTrackerRepository.UpdateOrderAcknowledgment(orderPaymentCallbackTracker.Id, request.Status);
                            status = OperationStatus.Success;
                        }
                        else
                        {
                            status = OperationStatus.OrderTrackingTimeExpired;
                        }
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <returns>
        /// Returns shop transaction report data
        /// </returns>
        public BookshopReportData GetBookshopTransactionReportData(BookshopTransactionReportRequest bookshopReportRequest)
        {
            var bookshopReportData = new BookshopReportData();
            if (bookshopReportRequest != null)
            {
                _bookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var endOffSet = GetEndOffset(bookshopReportRequest.StartOffset, bookshopReportRequest.PageSize);
                var reportRequest = Mapper.Map<BookshopTransactionReportRequest, LI.Data.Repository.AcademicBookshop.BookshopReportRequest>(bookshopReportRequest);
                var bookshopTransactionDetails = _bookshopOrderRepository.GetBookshopTransactionDetails(reportRequest, bookshopReportRequest.StartOffset, endOffSet);
                if (bookshopTransactionDetails.HasData())
                {
                    foreach (DataRow dataRow in bookshopTransactionDetails.Tables[0].Rows)
                    {
                        var orderStatus = string.Empty;
                        switch (dataRow.Field<string>("OrderStatus"))
                        {
                            case BookshopOrderStatus.SuccessWithPaymentConfirmationPending:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmationPending, UiCultureCode);
                                break;
                            case BookshopOrderStatus.SuccessWithPaymentConfirmed:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmed, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Pending:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Pending, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Cancel:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Canceled, UiCultureCode);
                                break;
                            case BookshopOrderStatus.AccessRevoked:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.OrderStatusAccessRevoked, UiCultureCode);
                                break;
                            case BookshopOrderStatus.Fail:
                                orderStatus = TextResourceManager.GetResource(TextResourceKeys.Failed, UiCultureCode);
                                break;
                        }
                        var shopTransactionDetail = new BookshopTransactionDetails
                        {
                            UserId = dataRow.Field<int>("UserId"),
                            FormattedOrderDate = CultureHelper.GetShortDate(UiCultureCode, dataRow.Field<DateTime>("OrderDate")),
                            CompanyName = dataRow.Field<string>("CompanyName"),
                            FullName = dataRow.Field<string>("FullName"),
                            EmailAddress = dataRow.Field<string>("EmailAddress"),
                            CustomerOrderReference = dataRow.Field<string>("CustomerOrderReference"),
                            BookTitle = dataRow.Field<string>("ProductName"),
                            Publisher = dataRow.Field<string>("Publisher"),
                            Isbn = dataRow.Field<string>("ProductId"),
                            BookPrice = CultureHelper.FormatNumber(UiCultureCode, dataRow.Field<decimal>("ProductPrice"), 2),
                            OrderTotal = CultureHelper.FormatNumber(UiCultureCode, dataRow.Field<decimal>("OrderTotal"), 2),
                            OrderStatus = orderStatus,
                            OrderCurrency = dataRow.Field<string>("OrderCurrency")
                        };
                        bookshopReportData.BookshopTransactionDetails.Add(shopTransactionDetail);
                    }
                    if (bookshopTransactionDetails.Tables.Count > 0 && bookshopTransactionDetails.Tables[1].Rows.Count > 0)
                    {
                        bookshopReportData.TotalRows = bookshopTransactionDetails.Tables[1].Rows[0].Field<int>("TotalRows");
                    }
                }
            }
            return bookshopReportData;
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

        #endregion

    }
}
