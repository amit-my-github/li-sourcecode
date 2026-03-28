using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop order repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBookshopOrderRepository" />
    public class BookshopOrderRepository : RepositoryBase, IBookshopOrderRepository
    {
        #region Methods

        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Get bookshop order details</returns>
        public BookshopOrder GetOrder(int userId, long bookshopOrderId)
        {
            BookshopOrder bookshopOrder = null;
            if (userId > 0 && bookshopOrderId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    bookshopOrder = ctx.BookshopOrders.FirstOrDefault(x => x.Id == bookshopOrderId && x.UserId == userId);
                }
            }
            return bookshopOrder;
        }

        /// <summary>
        /// Gets the order status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <returns>Return bookshop order status</returns>
        public string GetOrderStatus(int userId, long bookshopOrderId)
        {
            var orderStatus = string.Empty;
            if (userId > 0 && bookshopOrderId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    orderStatus = ctx.BookshopOrders.Where(x => x.Id == bookshopOrderId && x.UserId == userId).Select(x => x.Status).FirstOrDefault();
                }
            }
            return orderStatus;
        }

        /// <summary>
        /// Adds the specified bookshop order.
        /// </summary>
        /// <param name="bookshopOrder">The bookshop order.</param>
        /// <returns>Return bookshop order identifier</returns>
        public long Add(BookshopOrder bookshopOrder)
        {
            var bookshopOrderId = 0L;
            if (bookshopOrder != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    bookshopOrder.OrderDate = DateTime.Now;
                    ctx.BookshopOrders.Add(bookshopOrder);
                    ctx.SaveChanges();
                    bookshopOrderId = bookshopOrder.Id;
                }
            }
            return bookshopOrderId;
        }

        /// <summary>
        /// Gets the orders.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="publisherFilters">The publisher filters.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <returns>
        /// Returns order history details
        /// </returns>
        public DataSet GetOrdersHistory(int userId, ICollection<string> publisherFilters, string searchText, int startRow, int endRow)
        {
            DataSet result;
            using (var dbExecutor = new DatabaseHelper(ConnectionString))
            {
                string param = null;
                var query = new StringBuilder();
                var whereClause = new StringBuilder();
                whereClause.Append(" WHERE UserId=@UserId ");
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    whereClause.Append(" AND (BookshopOrder.CustomerOrderReference  LIKE @SearchText OR BookshopOrderItem.ProductId LIKE @SearchText OR  BookshopOrderItem.Authors LIKE @SearchText OR BookshopOrderItem.ProductName LIKE @SearchText ) ");
                }
                if (publisherFilters.HasItem())
                {
                    whereClause.Append(" AND BookshopOrderItem.Publisher IN ({0}) ");
                }
                query.Append(" SELECT Count(DISTINCT BookshopOrder.Id) AS Counts ");
                query.Append(" FROM BookshopOrder INNER JOIN BookshopOrderItem ON BookshopOrder.Id=BookshopOrderItem.BookshopOrderId ");
                query.Append(whereClause);
                query.Append("; ");
                query.Append(" With CTE AS (SELECT BookshopOrderItem.Publisher,COUNT(Distinct BookshopOrderItem.Publisher) AS Counts ");
                query.Append(" FROM BookshopOrder INNER JOIN BookshopOrderItem ON BookshopOrder.Id=BookshopOrderItem.BookshopOrderId ");
                query.Append(whereClause);
                query.Append(" GROUP BY  BookshopOrder.Id ,BookshopOrderItem.Publisher) ");
                query.Append(" SELECT CTE.Publisher,Sum(CTE.Counts)AS Counts FROM CTE GROUP BY  CTE.Publisher ORDER BY CTE.Publisher ASC; ");
                query.Append("  WITH OrdersHistory AS ( SELECT BookshopOrder.Id AS OrderId,(Select Count(DISTINCT BookshopOrderItem.Id) from BookshopOrderItem where BookshopOrderItem.BookshopOrderId =BookshopOrder.Id ) AS ItemsCounts,BookshopOrder.OrderCurrency,BookshopOrder.CustomerOrderReference,BookshopOrder.Status,BookshopOrder.OrderDate,BookshopOrder.OrderTotal,BookshopOrder.Discount,ROW_NUMBER() OVER(ORDER BY BookshopOrder.OrderDate DESC) AS MostRecent FROM BookshopOrder WHERE BookshopOrder.Id IN (  ");
                query.Append("SELECT DISTINCT BookshopOrder.Id FROM BookshopOrder INNER JOIN BookshopOrderItem ON BookshopOrder.Id=BookshopOrderItem.BookshopOrderId ");
                query.Append(whereClause);
                query.Append(" )) SELECT * FROM OrdersHistory WHERE MostRecent BETWEEN @Start AND @End; ");
                dbExecutor.AddParameter("@UserId", userId);
                if (startRow >= 0 && endRow > 0)
                {
                    dbExecutor.AddParameter("@Start", startRow);
                    dbExecutor.AddParameter("@End", endRow);
                }
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    dbExecutor.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (publisherFilters.HasItem())
                {
                    param = dbExecutor.AddParameters("p", publisherFilters, DbType.AnsiString);
                }
                result = dbExecutor.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
            }

            return result;
        }

        /// <summary>
        /// Gets the order.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="orderId">The order identifier.</param>
        /// <returns>
        /// Returns order and order items details
        /// </returns>
        public BookshopOrder GetOrderItems(int userId, long orderId)
        {
            BookshopOrder bookshopOrder = null;
            if (userId > 0 && orderId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var query = ctx.BookshopOrders.Where(x => x.UserId == userId && x.Id == orderId).Include(x => x.BookshopOrderItems);
                    bookshopOrder = query.FirstOrDefault();
                }
            }
            return bookshopOrder;
        }

        /// <summary>
        /// Gets the order history identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns order Id</returns>
        public long GetOrderHistoryId(long orderId, int userId)
        {
            long id = 0;
            if (userId > 0 && orderId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    id = ctx.BookshopOrders.Where(x => x.UserId == userId && x.Id == orderId).Select(x => x.Id).First();
                }
            }
            return id;
        }

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="orderPaymentStatus">The order payment status.</param>
        public void UpdateOrderStatus(int userId, long bookshopOrderId, string status, string orderPaymentStatus)
        {
            if (userId > 0 && bookshopOrderId > 0 && !string.IsNullOrWhiteSpace(status))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var bookshopOrder = ctx.BookshopOrders.FirstOrDefault(x => x.UserId == userId && x.Id == bookshopOrderId);
                    if (bookshopOrder != null)
                    {
                        bookshopOrder.IntershopOrderStatus = orderPaymentStatus;
                        bookshopOrder.Status = status;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="bookshopOrderStatus">The bookshop order status.</param>
        /// <param name="intershopOrderStatus">The intershop order status.</param>
        /// <param name="isConfirmedByIntershop">if set to <c>true</c> then order status is confirmed by intershop.</param>
        public void UpdateOrderStatus(long bookshopOrderId, string bookshopOrderStatus, string intershopOrderStatus, bool isConfirmedByIntershop)
        {
            if (bookshopOrderId > 0 && !string.IsNullOrWhiteSpace(bookshopOrderStatus))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var bookshopOrder = ctx.BookshopOrders.FirstOrDefault(x => x.Id == bookshopOrderId);
                    if (bookshopOrder != null)
                    {
                        bookshopOrder.Status = bookshopOrderStatus;
                        bookshopOrder.IntershopOrderStatus = intershopOrderStatus;
                        if (isConfirmedByIntershop)
                        {
                            bookshopOrder.IsConfirmedByIntershop = true;
                            bookshopOrder.IntershopConfirmedOn = DateTime.Now;
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the order status.
        /// </summary>
        /// <param name="bookshopOrderId">The bookshop order identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateOrderStatus(long bookshopOrderId, string status)
        {
            if (bookshopOrderId > 0 && !string.IsNullOrWhiteSpace(status))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var bookshopOrder = ctx.BookshopOrders.FirstOrDefault(x => x.Id == bookshopOrderId);
                    if (bookshopOrder != null)
                    {
                        bookshopOrder.Status = status;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the bookshop transaction details.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="endOffset">The end offset.</param>
        /// <returns>
        /// Returns bookshop transaction details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public DataSet GetBookshopTransactionDetails(BookshopReportRequest bookshopReportRequest, int startOffset, int endOffset)
        {
            var sqlQuery = new StringBuilder();
            var countQuery = new StringBuilder();
            sqlQuery.Append("SELECT OrderCurrency, OrderDate, CompanyName, UserId, FullName, EmailAddress, CustomerOrderReference, ProductName, Publisher, ProductId, ProductPrice, OrderTotal, OrderStatus FROM ");
            sqlQuery.Append("(SELECT OrderCurrency,OrderDate, CompanyName, UserId, FullName, EmailAddress, CustomerOrderReference, ProductName, Publisher, ProductId, ProductPrice, OrderTotal, OrderStatus,ROW_NUMBER() OVER(ORDER BY OrderDate DESC) as RowNum FROM ");
            sqlQuery.Append("(SELECT BO.OrderCurrency, BO.OrderDate, C.Name AS CompanyName, BO.UserId, AU.FullName, IsNull(BO.EmailAddress, AU.Email) AS EmailAddress, BO.CustomerOrderReference, BOI.ProductName, BOI.Publisher, BOI.ProductId, BOI.ActualTotalPrice As ProductPrice, BO.OrderTotal, ");
            sqlQuery.Append("BO.Status AS OrderStatus FROM BookshopOrder AS BO INNER JOIN BookshopOrderItem AS BOI ON BO.Id=BOI.BookshopOrderId LEFT OUTER JOIN AppUser AS AU ON AU.UserID=BO.UserId LEFT OUTER JOIN Company AS C ON C.CompID=AU.CompID WHERE BO.OrderType = '" + BookshopOrderType.IntershopOrder + "' ");
            if (bookshopReportRequest != null && bookshopReportRequest.Statuses?.Count > 0)
            {
                sqlQuery.Append("AND BO.Status IN ({0}) ");
            }
            sqlQuery.Append("AND CAST(DATEDIFF(DAY, 0, OrderDate) AS datetime) >= @StartDate AND CAST(DATEDIFF(DAY, 0, OrderDate) AS datetime) <= @EndDate");
            ApplyFilters(bookshopReportRequest, sqlQuery);
            sqlQuery.Append(") AS b ) AS bookShop ");
            if (endOffset != 0)
            {
                sqlQuery.Append("WHERE bookShop.RowNum BETWEEN  " + startOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                sqlQuery.Append("ORDER BY OrderDate DESC");
            }
            countQuery.Append(" SELECT COUNT(*) AS TotalRows FROM BookshopOrder AS BO INNER JOIN BookshopOrderItem AS BOI ON BO.Id=BOI.BookshopOrderId LEFT OUTER JOIN AppUser AS AU ON AU.UserID=BO.UserId LEFT OUTER JOIN Company AS C ON C.CompID=AU.CompID WHERE BO.OrderType = '" + BookshopOrderType.IntershopOrder + "' ");
            if (bookshopReportRequest != null && bookshopReportRequest.Statuses?.Count > 0)
            {
                countQuery.Append("AND BO.Status IN ({0}) ");
            }
            countQuery.Append("AND  CAST(DATEDIFF(DAY, 0, OrderDate) AS datetime) >= @StartDate AND CAST(DATEDIFF(DAY, 0, OrderDate) AS datetime) <= @EndDate");
            ApplyFilters(bookshopReportRequest, countQuery);
            var transactionData = GetData(bookshopReportRequest, sqlQuery);
            var totalCount = GetData(bookshopReportRequest, countQuery);
            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (transactionData != null && transactionData.Tables.Count > 0)
            {
                transactionData.Tables[0].TableName = "ShopTransaction";
                dsFinal.Tables.Add(transactionData.Tables[0].Copy());
            }
            if (totalCount != null && totalCount.Tables.Count > 0)
            {
                totalCount.Tables[0].TableName = "TotalCount";
                dsFinal.Tables.Add(totalCount.Tables[0].Copy());
            }
            return dsFinal;
        }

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
        public DataSet GetBookshopPurchaseStatistics(DateTime startDate, DateTime endDate, string reportPeriod, ICollection<string> publishers, ICollection<string> bookTitles, ICollection<int> companyIds)
        {
            var query = new StringBuilder();
            query.Append("SET DATEFIRST 1; ");
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Week] AS [ReportPeriod], Count(*) AS TotalCount FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Month] AS [ReportPeriod], Count(*) AS TotalCount FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Quarter] AS [ReportPeriod], Count(*) AS TotalCount FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [ReportPeriod], Count(*) AS TotalCount FROM ");
            }
            query.Append("(SELECT BO.OrderDate, DATEPART(ww, BO.OrderDate) AS [Week], DATEPART(yyyy, BO.OrderDate) AS [Year], DATEPART(qq, BO.OrderDate) AS [Quarter], ");
            query.Append("DATEPART(mm, BO.OrderDate) AS [Month],  C.CompID, BOI.ProductName, BOI.Publisher ");
            query.Append("FROM BookshopOrder AS BO ");
            query.Append("INNER JOIN BookshopOrderItem AS BOI ON BO.Id=BOI.BookshopOrderId ");
            query.Append("INNER JOIN AppUser AS AU ON AU.UserID=BO.UserId ");
            query.Append("INNER JOIN Company AS C ON C.CompID=AU.CompID ");
            query.Append("WHERE BO.OrderType = '" + BookshopOrderType.IntershopOrder + "' AND BO.Status IN ('" + BookshopOrderStatus.SuccessWithPaymentConfirmationPending + "','" + BookshopOrderStatus.SuccessWithPaymentConfirmed + "') AND CAST(BO.OrderDate As Date) >= CAST(@StartDate As Date) AND CAST(BO.OrderDate As Date) <= CAST(@EndDate As Date) ");
            if (publishers?.Count > 0)
            {
                query.Append("AND BOI.Publisher IN ({0}) ");
            }
            if (bookTitles?.Count > 0)
            {
                query.Append("AND BOI.ProductName IN ({1}) ");
            }
            query.Append(companyIds?.Count > 0 ? "AND C.CompID IN ({2}) " : "AND (C.IsInternalCompany IS NULL OR C.IsInternalCompany <> 1) ");
            query.Append(") AS TBL ");
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Week] ORDER By TBL.[Year], TBL.[Week]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Month] ORDER By TBL.[Year], TBL.[Month]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Quarter] ORDER By TBL.[Year], TBL.[Quarter]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year] ORDER By TBL.[Year]");
            }
            DataSet dataSet;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@StartDate", startDate);
                objDb.AddParameter("@EndDate", endDate);
                if (publishers?.Count > 0 || bookTitles?.Count > 0 || companyIds?.Count > 0)
                {
                    var param1 = objDb.AddParameters("a", publishers?.ToList(), DbType.AnsiString);
                    var param2 = objDb.AddParameters("b", bookTitles?.ToList());
                    var param3 = objDb.AddParameters("c", companyIds?.ToList());
                    dataSet = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param1, param2, param3));
                }
                else
                {
                    dataSet = objDb.ExecuteDataSet(query.ToString());
                }
            }
            return dataSet;
        }

        /// <summary>
        /// Gets the pending orders.
        /// </summary>
        /// <param name="bookshopOrderIds">The bookshop order identifiers.</param>
        /// <returns>Returns pending orders</returns>
        public ICollection<BookshopOrder> GetPendingOrders(ICollection<long> bookshopOrderIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.BookshopOrders.Where(x => !x.IsConfirmedByIntershop && x.OrderType == BookshopOrderType.IntershopOrder && (x.Status == BookshopOrderStatus.SuccessWithPaymentConfirmationPending || x.Status == BookshopOrderStatus.Pending));
                if (bookshopOrderIds != null && bookshopOrderIds.Count > 0)
                {
                    query = query.Where(x => bookshopOrderIds.Contains(x.Id));
                }

                return query.Select(x => x).ToList();
            }
        }

        /// <summary>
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
        public DataSet GetBookshopEarningStatistics(DateTime startDate, DateTime endDate, string reportPeriod, ICollection<string> publishers, ICollection<string> bookTitles, ICollection<int> companyIds)
        {
            var query = new StringBuilder();
            query.Append("SET DATEFIRST 1; ");
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Week] AS [ReportPeriod], SUM(ProductPrice) AS  TotalEarnings FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Month] AS [ReportPeriod], SUM(ProductPrice) AS  TotalEarnings FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [Year], TBL.[Quarter] AS [ReportPeriod], SUM(ProductPrice) AS  TotalEarnings FROM ");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT CAST(TBL.[Year] AS VARCHAR) AS [ReportPeriod], SUM(ProductPrice) AS  TotalEarnings FROM ");
            }
            query.Append("(SELECT BO.OrderDate, DATEPART(ww, BO.OrderDate) AS [Week], DATEPART(yyyy, BO.OrderDate) AS [Year], DATEPART(qq, BO.OrderDate) AS [Quarter], ");
            query.Append("DATEPART(mm, BO.OrderDate) AS [Month],  C.CompID, BOI.ProductName, BOI.Publisher, BOI.ActualTotalPrice As ProductPrice ");
            query.Append("FROM BookshopOrder AS BO ");
            query.Append("INNER JOIN BookshopOrderItem AS BOI ON BO.Id=BOI.BookshopOrderId ");
            query.Append("INNER JOIN AppUser AS AU ON AU.UserID=BO.UserId ");
            query.Append("INNER JOIN Company AS C ON C.CompID=AU.CompID ");
            query.Append("WHERE BO.OrderType = '" + BookshopOrderType.IntershopOrder + "' AND BO.Status IN ('" + BookshopOrderStatus.SuccessWithPaymentConfirmationPending + "','" + BookshopOrderStatus.SuccessWithPaymentConfirmed + "') AND CAST(BO.OrderDate As Date) >= CAST(@StartDate As Date) AND CAST(BO.OrderDate As Date) <= CAST(@EndDate As Date) ");
            if (publishers?.Count > 0)
            {
                query.Append("AND BOI.Publisher IN ({0}) ");
            }
            if (bookTitles?.Count > 0)
            {
                query.Append("AND BOI.ProductName IN ({1}) ");
            }
            query.Append(companyIds?.Count > 0 ? "AND C.CompID IN ({2}) " : "AND (C.IsInternalCompany IS NULL OR C.IsInternalCompany <> 1) ");
            query.Append(") AS TBL ");
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Week] ORDER By TBL.[Year], TBL.[Week]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Month] ORDER By TBL.[Year], TBL.[Month]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year], TBL.[Quarter] ORDER By TBL.[Year], TBL.[Quarter]");
            }
            else if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("GROUP BY TBL.[Year] ORDER By TBL.[Year]");
            }
            DataSet dataSet;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@StartDate", startDate);
                objDb.AddParameter("@EndDate", endDate);
                if (publishers?.Count > 0 || bookTitles?.Count > 0 || companyIds?.Count > 0)
                {
                    var param1 = objDb.AddParameters("a", publishers?.ToList(), DbType.AnsiString);
                    var param2 = objDb.AddParameters("b", bookTitles?.ToList());
                    var param3 = objDb.AddParameters("c", companyIds?.ToList());
                    dataSet = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param1, param2, param3));
                }
                else
                {
                    dataSet = objDb.ExecuteDataSet(query.ToString());
                }
            }
            return dataSet;
        }

        /// <summary>
        /// Applies the filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        private static void ApplyFilters(BookshopReportRequest request, StringBuilder sqlQuery)
        {
            if (request.UserId > 0)
            {
                sqlQuery.Append(" AND BO.UserId=@UserId");
            }
            if (!string.IsNullOrWhiteSpace(request.BookTitle))
            {
                sqlQuery.Append(" AND BOI.ProductName=@ProductName");
            }
            if (!string.IsNullOrWhiteSpace(request.Isbn))
            {
                sqlQuery.Append(" AND BOI.ProductId=@ProductId");
            }
            if (!string.IsNullOrWhiteSpace(request.TransactionId))
            {
                sqlQuery.Append(" AND BO.CustomerOrderReference=@CustomerOrderReference");
            }
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <returns>
        /// Returns data
        /// </returns>
        private DataSet GetData(BookshopReportRequest request, StringBuilder sqlQuery)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@StartDate", request.StartDate);
                objDb.AddParameter("@EndDate", request.EndDate);
                if (request.UserId > 0)
                {
                    objDb.AddParameter("@UserId", request.UserId);
                }
                if (!string.IsNullOrWhiteSpace(request.BookTitle))
                {
                    objDb.AddParameter("@ProductName", request.BookTitle);
                }
                if (!string.IsNullOrWhiteSpace(request.Isbn))
                {
                    objDb.AddParameter("@ProductId", request.Isbn, DbType.AnsiString);
                }
                if (!string.IsNullOrWhiteSpace(request.TransactionId))
                {
                    objDb.AddParameter("@CustomerOrderReference", request.TransactionId, DbType.AnsiString);
                }

                if (request.Statuses?.Count > 0)
                {
                    var param1 = objDb.AddParameters("a", request.Statuses.ToList(), DbType.AnsiString);
                    return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param1));
                }
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        public ICollection<string> GetPublishers(int month, int year)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopOrders.Join(ctx.BookshopOrderItems, order => order.Id, orderItem => orderItem.BookshopOrderId, (order, orderItem) => new { Order = order, OrderItem = orderItem })
                    .Where(item => ((item.Order.Status == BookshopOrderStatus.SuccessWithPaymentConfirmed && item.Order.OrderType == BookshopOrderType.IntershopOrder) || (item.Order.Status == BookshopOrderStatus.SuccessWithFreeAccess && item.Order.OrderType == BookshopOrderType.FreeAccess)) && item.Order.OrderDate.Month == month && item.Order.OrderDate.Year == year).Select(item => item.OrderItem.Publisher).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the books by publisher.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the books.
        /// </returns>
        public DataSet GetBooksByPublisher(int month, int year, ICollection<string> publishers)
        {
            if (publishers.HasItem())
            {
                var purchasedBooksQuery = new StringBuilder();
                purchasedBooksQuery.Append("SELECT BookshopOrderItem.RegularPrice,BookshopOrderItem.ActualPrice,BookshopOrderItem.ActualTotalPrice,1 AS Quantity");
                var purchasedBooks = GetBooksData(month, year, publishers, purchasedBooksQuery, BookshopOrderType.IntershopOrder, BookshopOrderStatus.SuccessWithPaymentConfirmed);

                var openAccessBooksQuery = new StringBuilder();
                openAccessBooksQuery.Append("SELECT BookshopOrder.UniversityUserType AS UniversityUserType");
                var openAccessBooks = GetBooksData(month, year, publishers, openAccessBooksQuery, BookshopOrderType.FreeAccess, BookshopOrderStatus.SuccessWithFreeAccess);

                var dataset = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                if (purchasedBooks != null && purchasedBooks.Tables.Count > 0)
                {
                    purchasedBooks.Tables[0].TableName = "PurchasedBooks";
                    dataset.Tables.Add(purchasedBooks.Tables[0].Copy());
                }
                if (openAccessBooks != null && openAccessBooks.Tables.Count > 0)
                {
                    openAccessBooks.Tables[0].TableName = "OpenAccessBooks";
                    dataset.Tables.Add(openAccessBooks.Tables[0].Copy());
                }
                return dataset;
            }
            return null;
        }

        /// <summary>
        /// Gets the books data.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="query">The query.</param>
        /// <param name="orderType">Type of the order.</param>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns the books data
        /// </returns>
        private DataSet GetBooksData(int month, int year, ICollection<string> publishers, StringBuilder query, string orderType, string status)
        {
            query.Append(",BookshopOrder.OrderDate,BookshopOrder.EmailAddress,BookshopOrder.CustomerOrderReference,BookshopOrderItem.DocumentId,BookshopOrderItem.ProductId AS Isbn");
            query.Append(",BookshopOrderItem.ProductName AS Source,BookshopOrderItem.Publisher,Company.Name AS CompanyName,AppUser.FullName AS UserName ");
            query.Append("FROM BookshopOrder INNER JOIN BookshopOrderItem ON BookshopOrder.Id = BookshopOrderItem.BookshopOrderId ");
            query.Append("LEFT JOIN  AppUser ON AppUser.UserID = BookshopOrder.UserId ");
            query.Append("LEFT JOIN Company ON Company.CompID = AppUser.CompID ");
            query.Append("WHERE BookshopOrderItem.Publisher IN ({0}) AND MONTH(BookshopOrder.OrderDate) = @Month AND YEAR(BookshopOrder.OrderDate) = @Year AND BookshopOrder.OrderType = @OrderType AND BookshopOrder.Status = @Status ");
            query.Append("ORDER BY BookshopOrder.OrderDate ");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                var param = db.AddParameters("p", publishers, DbType.AnsiString);
                db.AddParameter("@Month", month);
                db.AddParameter("@Year", year);
                db.AddParameter("@OrderType", orderType, DbType.AnsiString);
                db.AddParameter("@Status", status, DbType.AnsiString);
                return db.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns books
        /// </returns>
        public ICollection<BookshopOrderItemDto> GetOpenAccessBooks(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BookshopOrders.Join(ctx.BookshopOrderItems, order => order.Id, orderItem => orderItem.BookshopOrderId, (order, orderItem) => new { Order = order, OrderItem = orderItem })
                    .Where(item => item.Order.Status == BookshopOrderStatus.SuccessWithFreeAccess && item.Order.OrderType == BookshopOrderType.FreeAccess && item.Order.UserId == userId).Select(item => new BookshopOrderItemDto { BookshopOrderId = item.OrderItem.BookshopOrderId, ProductId = item.OrderItem.ProductId, CustomerOrderReference = item.Order.CustomerOrderReference }).ToList();
            }
        }

        #endregion
    }
}
