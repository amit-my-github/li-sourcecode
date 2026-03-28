using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of bookshop order repository
    /// </summary>
    public interface IBookshopOrderRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Get bookshop order details</returns>
        BookshopOrder GetOrder(int userId, long bookshopOrderId);

        /// <summary>
        /// Gets the order status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Return bookshop order status</returns>
        string GetOrderStatus(int userId, long bookshopOrderId);

        /// <summary>
        /// Adds the specified bookshop order.
        /// </summary>
        /// <param name="bookshopOrder">The bookshop order.</param>
        /// <returns>Return bookshop order identifier</returns>
        long Add(BookshopOrder bookshopOrder);

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="orderPaymentStatus">The order payment status.</param>
        void UpdateOrderStatus(int userId, long bookshopOrderId, string status, string orderPaymentStatus);

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="bookshopOrderStatus">The bookshop order status.</param>
        /// <param name="intershopOrderStatus">The intershop order status.</param>
        /// <param name="isConfirmedByIntershop">if set to <c>true</c> then order status is confirmed by intershop.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
        void UpdateOrderStatus(long bookshopOrderId, string bookshopOrderStatus, string intershopOrderStatus, bool isConfirmedByIntershop);

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateOrderStatus(long bookshopOrderId, string status);

        /// <summary>
        /// Gets the bookshop transaction details.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <returns>
        /// Returns bookshop transaction details
        /// </returns>
        DataSet GetBookshopTransactionDetails(BookshopReportRequest bookshopReportRequest, int startOffset, int endOffset);

        /// <summary>
        /// Gets the orders history.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="publisherFilters">The publisher filters.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns order history details
        /// </returns>
        DataSet GetOrdersHistory(int userId, ICollection<string> publisherFilters, string searchText, int startRow, int endRow);

        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="orderId">The order identifier.</param>
        /// <returns>
        /// Returns order and order items details
        /// </returns>
        BookshopOrder GetOrderItems(int userId, long orderId);

        /// <summary>
        /// Gets the order history identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns order Id</returns>
        long GetOrderHistoryId(long orderId, int userId);

        /// <summary>
        /// Gets the bookshop purchase statistics.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="bookTitles">The book titles.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns bookshop purchase statistics
        /// </returns>
        DataSet GetBookshopPurchaseStatistics(DateTime startDate, DateTime endDate, string reportPeriod, ICollection<string> publishers, ICollection<string> bookTitles, ICollection<int> companyIds);

        /// <summary>
        /// Gets the pending orders.
        /// </summary>
        /// <param name="bookshopOrderIds">The bookshop order identifiers.</param>
        /// <returns>Returns pending orders</returns>
        ICollection<BookshopOrder> GetPendingOrders(ICollection<long> bookshopOrderIds);

        ///<summary>
        /// Gets the bookshop earning statistics.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="bookTitles">The book titles.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns bookshop earning statistics
        /// </returns>
        DataSet GetBookshopEarningStatistics(DateTime startDate, DateTime endDate, string reportPeriod, ICollection<string> publishers, ICollection<string> bookTitles, ICollection<int> companyIds);

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        ICollection<string> GetPublishers(int month, int year);

        /// <summary>
        /// Gets the books by publisher.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>Returns the books.</returns>
        DataSet GetBooksByPublisher(int month, int year, ICollection<string> publishers);

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns books
        /// </returns>
        ICollection<BookshopOrderItemDto> GetOpenAccessBooks(int userId);        

        #endregion
    }
}