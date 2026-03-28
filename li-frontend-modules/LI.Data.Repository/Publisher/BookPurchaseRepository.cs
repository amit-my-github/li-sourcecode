using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using LI.Data.Repository.Publisher.Request;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Publisher
{

	/// <summary>
	/// Book purchase repository class
	/// </summary>
	public class BookPurchaseRepository : IBookPurchaseRepository
	{
		#region Properties

		/// <summary>
		/// Gets or sets the connection string.
		/// </summary>
		/// <value>
		/// The connection string.
		/// </value>
		public string ConnectionString { get; set; }

		#endregion

		#region Methods

		/// <summary>
		/// Gets the book by company.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <returns>
		/// Returns book which is assigned or purchased
		/// </returns>
		public DataSet GetBookByCompany(int id, int? sourceId)
		{
			var query = new StringBuilder();
			query.Append("SELECT BookLicense.Id,BookLicense.CompanyId,BookLicense.License,BookLicense.SourceId,Paid_Book.Price,Paid_Book.AddedFrom,Paid_Book.PurchasedDate,Paid_Book.Reference FROM BookLicense INNER JOIN ( ");
			query.Append("SELECT SourceId,Price,PurchasedDate,AddedFrom,Reference,ROW_NUMBER() OVER(PARTITION BY BookPurchase.SourceId ORDER BY BookPurchase.PurchasedDate DESC) AS [Rank] ");
			query.Append("FROM BookPurchase WHERE CompanyId=@CompanyId AND License > 0 ) AS Paid_Book ");
			query.Append("ON BookLicense.SourceId = Paid_Book.SourceId AND Paid_Book.[Rank]=1 Where CompanyId=@CompanyId AND BookLicense.MarkDeleted=0");
			if (sourceId.HasValue)
			{
				query.Append(" AND BookLicense.SourceId = @SourceId ");
			}
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyId", id);
				if (sourceId.HasValue)
				{
					objDb.AddParameter("@SourceId", sourceId, DbType.Int32);
				}
				return objDb.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the book by company.
		/// </summary>
		/// <param name="sourceIds">The source ids.</param>
		/// <param name="startRow">The start row.</param>
		/// <param name="endRow">The end row.</param>        
		/// <param name="publisher">The publisher.</param>
		/// <param name="isExport">if set to true then is export.</param>
		/// <param name="companyIds"></param>
		/// <param name="fetchAddedFrom">if set to true, then fetch added from.</param>
		/// <returns>
		/// Returns books which were purchased by companies
		/// </returns>
		public DataSet GetBookByCompany(ICollection<int?> sourceIds, int? startRow, int? endRow, string publisher, bool isExport, ICollection<int> companyIds, bool fetchAddedFrom)
		{
			var query = new StringBuilder();
			var param = string.Empty;
			var param1 = string.Empty;
			query.Append("WITH Data_CTE AS ( ");
			query.Append("SELECT DISTINCT BookPurchase.SourceId,BookLicense.License,BookPurchase.Price,Company.Name,Company.CompId ");
			if (fetchAddedFrom)
			{
				query.Append(",BookPurchase.AddedFrom ");
			}
			query.Append("FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId= BookPurchase.SourceId AND BookLicense.CompanyId= BookPurchase.CompanyId ");
			query.Append("INNER JOIN Company ON BookLicense.CompanyId= Company.CompID ");
			query.Append("WHERE BookLicense.Markdeleted=0 AND Company.MarkDeleted='N' ");
			query.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
			if (!string.IsNullOrWhiteSpace(publisher))
			{
				query.Append("AND BookPurchase.Publisher=@Publisher ");
			}
			query.Append("AND BookLicense.CompanyId IN (SELECT DISTINCT CompanyAccess.CompID FROM AccessCodes INNER JOIN CompanyAccess ON  AccessCodes.AccessCodeID = CompanyAccess.AccessCodeID WHERE AccessCodes.IsFree=0 AND AccessCodes.AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
			if (sourceIds != null && sourceIds.Count > 0)
			{
				query.Append("AND BookPurchase.SourceId IN ({0}) ");
			}
			if (companyIds != null && companyIds.Count > 0)
			{
				query.Append("AND Company.CompId IN ({1}) ");
			}
			query.Append("),Count_CTE AS (  SELECT COUNT(*) AS TotalRows FROM Data_CTE ) ");
			query.Append(",CrossJoin_CTE AS (SELECT *,ROW_NUMBER() OVER(ORDER BY Data_CTE.Name,Data_CTE.SourceId) AS RowFilter FROM Data_CTE CROSS JOIN Count_CTE ) ");
			query.Append("SELECT * FROM CrossJoin_CTE ");
			if (!isExport && startRow != null && endRow != null)
			{
				query.Append("WHERE RowFilter BETWEEN @Start AND @End ");
			}
			query.Append("ORDER BY Name,SourceId");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				if (!isExport && startRow != null && endRow != null)
				{
					objDb.AddParameter("@Start", startRow);
					objDb.AddParameter("@End", endRow);
				}
				if (!string.IsNullOrWhiteSpace(publisher))
				{
					objDb.AddParameter("@Publisher", publisher, DbType.AnsiString);
				}
				if (sourceIds != null && sourceIds.Count > 0)
				{
					param = objDb.AddParameters("s", sourceIds);
				}
				if (companyIds != null && companyIds.Count > 0)
				{
					param1 = objDb.AddParameters("c", (List<int>)companyIds);
				}
				return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param, param1));
			}
		}

		/// <summary>
		/// Adds the book purchase.
		/// </summary>
		/// <param name="books">The book purchases.</param>
		public void SaveBooks(ICollection<BookPurchase> books)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				if (books != null)
				{
					foreach (var bookPurchase in books)
					{
						ctx.BookPurchases.Add(bookPurchase);
					}
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Saves the book.
		/// </summary>
		/// <param name="book">The book.</param>
		/// <returns>
		/// Returns book purchase id.
		/// </returns>
		public long SaveBook(BookPurchase book)
		{
			long id = 0;
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				if (book != null)
				{
					ctx.BookPurchases.Add(book);
					ctx.SaveChanges();
					id = book.Id;
				}
			}
			return id;
		}

		/// <summary>
		/// Gets the books.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <returns>
		/// Returns allocated books
		/// </returns>
		public DataSet GetBooksLicense(int companyId, int? sourceId)
		{
			var query = new StringBuilder();
			query.Append("SELECT BL.CompanyId, COMP.Name AS CompanyName, BL.License, ISNULL(BL.DateModified, BL.DateAdded) AS DateModified, BL.AddedBy, BL.SourceId, BP.Price, BP.PurchasedDate, BP.AddedFrom, BP.Reference, AU.FullName, AU.Email ");
			query.Append("FROM BookLicense AS BL INNER JOIN BookPurchase AS BP ON BL.CompanyId = BP.CompanyId AND BL.SourceId = BP.SourceId AND (((BL.DateAdded IS NULL) AND(BP.PurchasedDate IS NULL)) OR((CAST(CONVERT(VARCHAR(10), BL.DateAdded, 101) AS datetime)) = (CAST(CONVERT(VARCHAR(10), BP.PurchasedDate, 101) AS datetime)))) ");
			query.Append("LEFT OUTER JOIN AppUser AS AU ON BL.AddedBy = AU.UserID  ");
			query.Append("LEFT OUTER JOIN Company AS COMP ON BL.CompanyId = COMP.CompID WHERE BL.MarkDeleted <> 1 AND BP.License > 0 AND BP.Remarks <> 'REMOVE' ");
			query.Append("AND BL.CompanyId = @CompanyId ");
			if (sourceId != null)
			{
				query.Append("AND BL.SourceId = @SourceId");
			}
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyId", companyId);
				if (sourceId != null)
				{
					objDb.AddParameter("@SourceId", sourceId);
				}
				return objDb.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyId(ICollection<int> companyIds)
		{
			const string sqlQuery = "DELETE FROM BookPurchase WHERE CompanyId IN ({0})";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Gets the order reference.
		/// </summary>
		/// <param name="sourceId">The source identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns order reference
		/// </returns>
		public string GetOrderReference(int? sourceId, int companyId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.BookPurchases.OrderByDescending(x => x.PurchasedDate).Take(1).FirstOrDefault(x => x.CompanyId == companyId && x.SourceId == sourceId && x.License > 0)?.Reference;

			}
		}

		/// <summary>
		/// Gets the purchased book history by publisher.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <param name="publisher">The publisher.</param>
		/// <returns>
		/// Returns purchased book collection
		/// </returns>
		public DataSet GetBooksByPublisher(int month, int year, string publisher)
		{
			var query = new StringBuilder();
			query.Append("SELECT PurchasedDate,SourceId,Price,License,ISNULL(Reference,'-') AS Reference,company.SAPIdSoldTo,company.SAPIdBilling,company.SAPIdContactPerson,ISNULL(Name,'-') AS Name,company.SAPId,ISNULL(ConPerName,'-') AS ConPerName,AppUser.Email,ISNULL(company.InvoicePostCode,'-') AS Postcode,ISNULL(company.InvoiceCity,'-') AS City,'' As Isbn,'' As PublicationNumber,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,");
			query.Append("License * Price AS TotalAmount,(License * Price - ISNULL(SUM(LibraryCreditTransaction.Amount),0)) AS NetAmount,'' As Source ");
			query.Append("FROM BookPurchase LEFT OUTER JOIN company ON BookPurchase.CompanyId = company.CompID LEFT JOIN  AppUser ON AppUser.UserID=BookPurchase.AddedBy ");
			query.Append("LEFT JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.BookPurchaseId = BookPurchase.Id ");
			query.Append("LEFT JOIN LibraryCreditTransaction ON LibraryCreditTransaction.id = BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId ");
			query.Append("WHERE Publisher = @Publisher AND AddedFrom = '" + DigibiebAddedFromType.Shopping + "' AND License > 0 AND MONTH(PurchasedDate) = @Month AND YEAR(PurchasedDate) = @Year AND Price >= @MinimumBookPrice AND (company.IsInternalCompany IS NULL OR company.IsInternalCompany <> 1) ");
			query.Append("GROUP BY PurchasedDate,SourceId,Price,License,Reference,company.SAPIdSoldTo,company.SAPIdBilling,company.SAPIdContactPerson,Name,company.SAPId,ConPerName,AppUser.Email,company.InvoicePostCode,company.InvoiceCity,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,BookPurchase.CompanyId,BookPurchase.Publisher ");
			query.Append("ORDER BY CompanyId,Publisher,SourceId ; ");
			query.Append("SELECT PurchasedDate,SourceId,Price,License,company.SAPIdSoldTo,company.SAPIdBilling,company.SAPIdContactPerson,ISNULL(Name,'-') AS Name,company.SAPId,ISNULL(ConPerName,'-') AS ConPerName,AppUser.Email,ISNULL(InvoicePostCode,'-') AS Postcode,ISNULL(InvoiceCity,'-') AS City,'' As Isbn,'' As PublicationNumber,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,");
			query.Append("License * Price AS TotalAmount,ISNULL(SUM(LibraryCreditTransaction.Amount),0) AS CreditUsed,(License * Price - ISNULL(SUM(LibraryCreditTransaction.Amount),0)) AS NetAmount,'' As Source ");
			query.Append("FROM BookPurchase LEFT OUTER JOIN company ON BookPurchase.CompanyId = company.CompID LEFT JOIN  AppUser ON AppUser.UserID=BookPurchase.AddedBy ");
			query.Append("LEFT JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.BookPurchaseId = BookPurchase.Id ");
			query.Append("LEFT JOIN LibraryCreditTransaction ON LibraryCreditTransaction.id = BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId ");
			query.Append("WHERE Publisher = @Publisher AND AddedFrom = '" + DigibiebAddedFromType.ShoppingCredit + "' AND License > 0 AND MONTH(PurchasedDate) = @Month AND YEAR(PurchasedDate) = @Year AND Price >= @MinimumBookPrice AND (company.IsInternalCompany IS NULL OR company.IsInternalCompany <> 1) ");
			query.Append("GROUP BY PurchasedDate,SourceId,Price,License,company.SAPIdSoldTo,company.SAPIdBilling,Name,company.SAPIdContactPerson,company.SAPId,ConPerName,AppUser.Email,company.InvoicePostCode,company.InvoiceCity,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,BookPurchase.CompanyId,BookPurchase.Publisher ");
			query.Append("ORDER BY CompanyId,Publisher,SourceId ; ");
			query.Append("SELECT PurchasedDate,SourceId,Price,License,company.SAPIdSoldTo,company.SAPIdBilling,company.SAPIdContactPerson,ISNULL(Name,'-') AS Name,company.SAPId,ISNULL(ConPerName,'-') AS ConPerName,ISNULL(InvoicePostCode,'-') AS Postcode,ISNULL(InvoiceCity,'-') AS City,'' As Isbn,'' As PublicationNumber,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,");
			query.Append("License * Price AS TotalAmount,(License * Price - ISNULL(SUM(LibraryCreditTransaction.Amount),0)) AS NetAmount,'' As Source ");
			query.Append("FROM BookPurchase LEFT OUTER JOIN company ON BookPurchase.CompanyId = company.CompID LEFT JOIN  AppUser ON AppUser.UserID=BookPurchase.AddedBy ");
			query.Append("LEFT JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.BookPurchaseId = BookPurchase.Id ");
			query.Append("LEFT JOIN LibraryCreditTransaction ON LibraryCreditTransaction.id = BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId ");
			query.Append("WHERE Publisher = @Publisher AND AddedFrom = '" + DigibiebAddedFromType.AccessAllIn + "' AND License > 0 AND MONTH(PurchasedDate) = @Month AND YEAR(PurchasedDate) = @Year AND Price >= @MinimumBookPrice AND (company.IsInternalCompany IS NULL OR company.IsInternalCompany <> 1) ");
			query.Append("GROUP BY PurchasedDate,SourceId,Price,License,company.SAPIdSoldTo,company.SAPIdBilling,company.SAPIdContactPerson,Name,company.SAPId,ConPerName,company.InvoicePostCode,company.InvoiceCity,company.InvoiceAddress,company.PhoneNo,AddedFrom,company.InvoiceEmailAddress,BookPurchase.CompanyId,BookPurchase.Publisher ");
			query.Append("ORDER BY CompanyId,Publisher,SourceId ;");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@Publisher", publisher, DbType.AnsiString);
				objDb.AddParameter("@Month", month);
				objDb.AddParameter("@Year", year);
				objDb.AddParameter("@MinimumBookPrice ", BookPrice.MinimumPrice);
				return objDb.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the publishers.
		/// </summary>
		/// <returns>
		/// Returns publishers
		/// </returns>
		public ICollection<string> GetPublishers()
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.BookPurchases.Where(x => x.AddedFrom == DigibiebAddedFromType.ShoppingCredit || x.AddedFrom == DigibiebAddedFromType.Shopping || (x.AddedFrom == DigibiebAddedFromType.AccessAllIn && x.Price > 0)).Select(x => x.Publisher).Distinct().ToList();
			}
		}

		/// <summary>
		/// Gets the book transaction history for publisher.
		/// </summary>
		/// <param name="companyName">Name of the company.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <param name="publisher">The publisher.</param>
		/// <param name="start">The start.</param>
		/// <param name="end">The end.</param>
		/// <returns>
		/// Returns book transaction history
		/// </returns>
		public DataSet GetBookTransactionHistoryForPublisher(string companyName, int? sourceId, string publisher, int start, int end)
		{
			var query = new StringBuilder();
			query.Append("WIth Cte_BookTransaction AS ( SELECT PurchasedDate,License,AddedFrom,AppUser.FullName,AppUser.Email,Reference,Price,Company.Name, ");
			query.Append("(SELECT ISNULL(SUM(Amount),0) FROM LibraryCreditTransaction ");
			query.Append("INNER JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId = LibraryCreditTransaction.Id ");
			query.Append("WHERE BookPurchaseId = BookPurchase.Id) AS CreditUsed ");
			query.Append("FROM  BookPurchase LEFT OUTER JOIN AppUser ON ");
			query.Append("BookPurchase.AddedBy = AppUser.UserId LEFT OUTER JOIN Company ON BookPurchase.CompanyId=Company.CompID ");
			query.Append("WHERE BookPurchase.SourceId=@SourceId AND BookPurchase.Publisher=@Publisher AND Company.Name=@CompanyName ");
			query.Append("),Count_CTE AS (  SELECT COUNT(*) AS TotalRows FROM Cte_BookTransaction )");
			query.Append(",CrossJoin_CTE AS (SELECT * ,ROW_NUMBER() OVER(ORDER BY  Name ASC,PurchasedDate DESC) AS RowNum FROM Cte_BookTransaction CROSS JOIN Count_CTE ) ");
			query.Append(" SELECT * FROM CrossJoin_CTE WHERE RowNum BETWEEN @Start AND @End ORDER BY Name ASC,PurchasedDate DESC");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyName", companyName, DbType.AnsiString);
				objDb.AddParameter("@Publisher", publisher, DbType.AnsiString);
				objDb.AddParameter("@SourceId", sourceId, DbType.Int32);
				objDb.AddParameter("@Start", start);
				objDb.AddParameter("@End", end);
				return objDb.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the book transaction history.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <param name="startOffset">The start offset</param>
		/// <param name="endOffset">The end offset</param>
		/// <returns>
		/// Returns book transaction history
		/// </returns>
		public DataSet GetBookTransactionHistory(int companyId, int? sourceId, int startOffset, int endOffset)
		{
			var query = new StringBuilder();
			query.Append("WITH Data_CTE AS(");
			query.Append("SELECT PurchasedDate,License,AddedFrom,AppUser.FullName,AppUser.Email,Reference,Price, ");
			query.Append("(SELECT ISNULL(SUM(Amount),0) FROM LibraryCreditTransaction ");
			query.Append("INNER JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId = LibraryCreditTransaction.Id ");
			query.Append("WHERE BookPurchaseId = BookPurchase.Id) AS CreditUsed FROM  BookPurchase LEFT OUTER JOIN AppUser ON BookPurchase.AddedBy = AppUser.UserId ");
			query.Append("WHERE BookPurchase.SourceId=@SourceId and CompanyId=@CompanyId");
			query.Append("),Count_CTE AS (  SELECT COUNT(*) AS TotalRows FROM Data_CTE )");
			query.Append(",CrossJoin_CTE AS (SELECT * , ROW_NUMBER() OVER(ORDER BY  PurchasedDate DESC) AS RowNum FROM Data_CTE CROSS JOIN Count_CTE ) ");
			query.Append("SELECT * FROM CrossJoin_CTE WHERE RowNum BETWEEN " + startOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.ToString(CultureInfo.InvariantCulture));
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyId", companyId);
				objDb.AddParameter("@SourceId", sourceId, DbType.Int32);
				return objDb.ExecuteDataSet(query.ToString());
			}
		}

		/// <summary>
		/// Gets the book purchased statistic.
		/// </summary>
		/// <param name="publisher">The publisher.</param>
		/// <param name="sourceIds">The source ids.</param>
		/// <returns>
		/// Returns total count of book purchased by different companies
		/// </returns>
		public DataSet GetBookPurchasedStatistic(string publisher, ICollection<int?> sourceIds)
		{
			var query = new StringBuilder();
			var param = string.Empty;
			query.Append("SELECT Company.Name,Company.CompID,COUNT(DISTINCT BookLicense.SourceId) AS BookCount FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId=BookPurchase.SourceId AND BookLicense.CompanyId=BookPurchase.CompanyId ");
			query.Append("INNER JOIN Company ON BookLicense.CompanyId=Company.CompID ");
			query.Append("WHERE BookLicense.Markdeleted=0 AND Company.MarkDeleted='N' AND BookPurchase.Publisher=@Publisher ");
			query.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
			query.Append("AND BookLicense.CompanyId IN (SELECT DISTINCT CompanyAccess.CompID FROM AccessCodes INNER JOIN CompanyAccess ON  AccessCodes.AccessCodeID = CompanyAccess.AccessCodeID WHERE AccessCodes.IsFree=0 AND AccessCodes.AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
			if (sourceIds != null && sourceIds.Count > 0)
			{
				query.Append("AND BookPurchase.SourceId IN ({0}) ");
			}
			query.Append("GROUP BY Company.Name,Company.CompID ");
			query.Append("ORDER BY Company.Name ");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@Publisher", publisher);
				if (sourceIds != null && sourceIds.Count > 0)
				{
					param = objDb.AddParameters("s", sourceIds);
				}
				return objDb.ExecuteDataSet(!string.IsNullOrWhiteSpace(param) ? string.Format(CultureInfo.InvariantCulture, query.ToString(), param) : query.ToString());
			}
		}

		/// <summary>
		/// Gets the book by company.
		/// </summary>
		/// <param name="companyId">The company id.</param>
		/// <param name="publisher">The publisher.</param>
		/// <returns>
		/// Returns books Ids
		/// </returns>
		/// <exception cref="NotImplementedException"></exception>
		public ICollection<int?> GetBookIds(int companyId, string publisher)
		{
			var query = new StringBuilder();
			List<int?> sourceIds = null;
			query.Append("WITH Data_CTE AS ( ");
			query.Append("SELECT DISTINCT BookPurchase.SourceId ");
			query.Append("FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId= BookPurchase.SourceId AND BookLicense.CompanyId= BookPurchase.CompanyId ");
			query.Append("INNER JOIN Company ON BookLicense.CompanyId= Company.CompID ");
			query.Append("WHERE BookLicense.Markdeleted=0 AND Company.MarkDeleted='N' ");
			query.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
			query.Append("AND BookPurchase.Publisher=@Publisher AND BookLicense.CompanyId IN (SELECT DISTINCT CompanyAccess.CompID FROM AccessCodes INNER JOIN CompanyAccess ON  AccessCodes.AccessCodeID = CompanyAccess.AccessCodeID WHERE AccessCodes.IsFree=0 AND AccessCodes.AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
			query.Append("AND BookLicense.CompanyId = @CompanyId");
			query.Append("),Count_CTE AS (  SELECT COUNT(*) AS TotalRows FROM Data_CTE ) ");
			query.Append(",CrossJoin_CTE AS (SELECT *,ROW_NUMBER() OVER(ORDER BY Data_CTE.SourceId) AS RowFilter FROM Data_CTE CROSS JOIN Count_CTE ) ");
			query.Append("SELECT * FROM CrossJoin_CTE ");
			query.Append("ORDER BY SourceId");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyId", companyId);
				objDb.AddParameter("@Publisher", publisher, DbType.AnsiString);
				var dataSet = objDb.ExecuteDataSet(query.ToString());
				if (dataSet.HasData())
				{
					sourceIds = dataSet.Tables[0].AsEnumerable().Select(x => x.Field<int?>("SourceId")).ToList();
				}
			}
			return sourceIds;
		}

		/// <summary>
		/// Updates the added from.
		/// </summary>
		/// <param name="id">The identifier.</param>
		public void UpdateAddedFrom(long id)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var bookPurchase = ctx.BookPurchases.FirstOrDefault(x => x.Id == id);
				if (bookPurchase != null)
				{
					bookPurchase.AddedFrom = DigibiebAddedFromType.ShoppingCredit;
					ctx.SaveChanges();
				}
			}
		}

		/// <summary>
		/// Gets the book purchase information by company.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns book purchase information
		/// </returns>
		public ICollection<BookPurchaseDTO> GetBookPurchaseInformationByCompany(int companyId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.BookPurchases.Where(x => x.CompanyId == companyId && x.Remarks == DigibiebAccessCodeActionType.Assign).Select(x => new BookPurchaseDTO { SourceId = x.SourceId, AddedFrom = x.AddedFrom, PurchasedDate = x.PurchasedDate }).ToList();
			}
		}

		/// <summary>
		/// Gets the company statistic.
		/// </summary>
		/// <param name="sourceIds">The source ids.</param>
		/// <returns>
		/// Returns the company statistic.
		/// </returns>
		public DataSet GetCompanyStatistic(ICollection<int?> sourceIds)
		{
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var query = new StringBuilder();
				var param = string.Empty;
				query.Append("SELECT Company.Name,Company.CompID,COUNT(DISTINCT BookLicense.SourceId) AS BookCount FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId=BookPurchase.SourceId AND BookLicense.CompanyId=BookPurchase.CompanyId ");
				query.Append("INNER JOIN Company ON BookLicense.CompanyId=Company.CompID ");
				query.Append("WHERE BookLicense.Markdeleted=0 AND Company.MarkDeleted='N' AND BookPurchase.Remarks != '" + DigibiebAccessCodeActionType.Remove + "' ");
				query.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
				query.Append("AND BookLicense.CompanyId IN (SELECT DISTINCT CompanyAccess.CompID FROM AccessCodes INNER JOIN CompanyAccess ON  AccessCodes.AccessCodeID = CompanyAccess.AccessCodeID WHERE AccessCodes.IsFree=0 AND AccessCodes.AccessCode LIKE '" + DigibiebAccessCode.DigibiebAccessCodePrefix.EscapeSqlLikeWildcardCharacter() + "%') ");
				if (sourceIds != null && sourceIds.Count > 0)
				{
					query.Append("AND BookLicense.SourceId IN ({0}) ");
					param = objDb.AddParameters("s", sourceIds);
				}
				query.Append("GROUP BY Company.Name,Company.CompID ");
				query.Append("ORDER BY Company.Name ");
				return objDb.ExecuteDataSet(!string.IsNullOrWhiteSpace(param) ? string.Format(CultureInfo.InvariantCulture, query.ToString(), param) : query.ToString());
			}
		}

		/// <summary>
		/// Gets the access code by source identifier.
		/// </summary>
		/// <param name="accessCode">The access code.</param>
		/// <returns>
		/// Returns access code id
		/// </returns>
		public int? GetAccessCodeId(string accessCode)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.AccessCodes.Where(x => x.AccessCode1 == accessCode).Select(x => x.AccessCodeID).FirstOrDefault();

			}
		}

		/// <summary>
		/// Gets the books license source ids by company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns allocated books  
		/// </returns>
		public DataSet GetBooksLicenseSourceIdsByCompanyId(int companyId)
		{
			var query = new StringBuilder();
			query.Append("SELECT BL.SourceId, BP.AddedFrom ");
			query.Append("FROM BookLicense AS BL INNER JOIN BookPurchase AS BP ON BL.CompanyId = BP.CompanyId AND BL.SourceId = BP.SourceId AND (((BL.DateAdded IS NULL) AND(BP.PurchasedDate IS NULL)) OR((CAST(CONVERT(VARCHAR(10), BL.DateAdded, 101) AS datetime)) = (CAST(CONVERT(VARCHAR(10), BP.PurchasedDate, 101) AS datetime)))) ");
			query.Append("WHERE BL.MarkDeleted <> 1 AND BP.License > 0 AND BP.Remarks <> 'REMOVE' ");
			query.Append("AND BL.CompanyId = @CompanyId");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@CompanyId", companyId);
				return objDb.ExecuteDataSet(query.ToString());

			}
		}

		/// <summary>
		/// Gets the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="endOffset">The end offset.</param>
		/// <returns>
		/// Returns the library book sales statistics
		/// </returns>
		public DataSet GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request, int? endOffset)
		{
			if (request != null)
			{
				using (var objDb = new DatabaseHelper(ConnectionString))
				{
					var query = new StringBuilder();
					var param = string.Empty;
					var param1 = string.Empty;
					var param2 = string.Empty;
					query.Append("WITH CTE_BookLicense AS ( ");
					query.Append("SELECT Company.Name AS CompanyName ");
					query.Append(",COUNT(DISTINCT CASE WHEN [AddedFrom] IN('" + DigibiebAddedFromType.ShoppingCredit + "', '" + DigibiebAddedFromType.Shopping + "') THEN BookLicense.SourceId END) AS TotalBooksPurchasedFromShop ");
					query.Append(",COUNT(DISTINCT CASE WHEN [AddedFrom] IN('" + DigibiebAddedFromType.Access + "') THEN BookLicense.SourceId END) AS TotalLibraryConverterBooks ");
					query.Append(",COUNT(DISTINCT CASE WHEN [AddedFrom] IN('" + DigibiebAddedFromType.AccessAllIn + "') THEN BookLicense.SourceId END) AS TotalAllInBooks ");
					query.Append(",COUNT(DISTINCT CASE WHEN [AddedFrom] IN('" + DigibiebAddedFromType.CollectionAccess + "') THEN BookLicense.SourceId END) AS TotalCollectionAccessBooks ");
					query.Append(",COUNT(DISTINCT CASE WHEN [AddedFrom] IN('" + DigibiebAddedFromType.AnnualPackage + "') THEN BookLicense.SourceId END) AS TotalAnnualPackageBooks ");
					query.Append("FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId=BookPurchase.SourceId AND BookLicense.CompanyId=BookPurchase.CompanyId ");
					query.Append("INNER JOIN Company ON BookLicense.CompanyId=Company.CompID ");
					query.Append("WHERE BookLicense.Markdeleted=0 AND Company.MarkDeleted='N' AND BookPurchase.Remarks <> 'REMOVE' ");
					query.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
					if (request.CompanyIds.HasItem())
					{
						query.Append("AND BookPurchase.CompanyId IN ({0}) ");
						param = objDb.AddParameters("c", request.CompanyIds);
					}
					if (request.Publishers.HasItem())
					{
						query.Append("AND BookPurchase.Publisher IN ({1}) ");
						param1 = objDb.AddParameters("p", request.Publishers, DbType.AnsiString);
					}
					if (request.PublicationTitles.HasItem())
					{
						query.Append("AND BookPurchase.SourceId IN (SELECT PublicationTitles.ID FROM PublicationTitles WHERE PublicationTitles.Name IN ({2})) ");
						param2 = objDb.AddParameters("t", request.PublicationTitles, DbType.AnsiString);
					}
					query.Append("AND CAST(CONVERT(VARCHAR, BookPurchase.PurchasedDate, 101) AS DATETIME) >= @StartDate AND CAST(CONVERT(VARCHAR, BookPurchase.PurchasedDate, 101) AS DATETIME) <= @EndDate ");
					query.Append("GROUP BY Company.Name ) ");
					query.Append(", CTE_Count AS (SELECT COUNT(*) AS TotalRows FROM CTE_BookLicense) ");
					query.Append(", CTE_CrossJoin AS (SELECT * ,ROW_NUMBER() OVER(ORDER BY CompanyName ASC,CompanyName DESC) AS RowNum FROM CTE_BookLicense CROSS JOIN CTE_count ) ");
					query.Append("SELECT * From CTE_CrossJoin ");
					if (endOffset != null)
					{
						query.Append("WHERE RowNum BETWEEN  " + request.StartOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.Value.ToString(CultureInfo.InvariantCulture));
					}
					objDb.AddParameter("@StartDate", request.StartDate);
					objDb.AddParameter("@EndDate", request.EndDate);
					return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param, param1, param2));
				}
			}
			return null;
		}

		/// <summary>
		/// Gets the shop purchases.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns the shop purchases
		/// </returns>
		public DataSet GetShopPurchases(LibraryShopPurchaseReportRequest request)
		{
			if (request != null)
			{
				var previousYearShopPurchases = new DataSet { Locale = CultureInfo.InvariantCulture };
				if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
				{
					previousYearShopPurchases = GetDataForShopPurchases(request, request.StartDate.AddYears(-1), request.EndDate.AddYears(-1));
				}
				var currentYearShopPurchases = GetDataForShopPurchases(request, request.StartDate, request.EndDate);
				var dataset = new DataSet { Locale = CultureInfo.InvariantCulture };
				if (currentYearShopPurchases != null && currentYearShopPurchases.Tables.Count > 0)
				{
					currentYearShopPurchases.Tables[0].TableName = "CurrentYearShopPurchases";
					dataset.Tables.Add(currentYearShopPurchases.Tables[0].Copy());
				}
				if (previousYearShopPurchases != null && previousYearShopPurchases.Tables.Count > 0)
				{
					previousYearShopPurchases.Tables[0].TableName = "PreviousYearShopPurchases";
					dataset.Tables.Add(previousYearShopPurchases.Tables[0].Copy());
				}
				return dataset;
			}
			return null;
		}

		/// <summary>
		/// Gets the data for shop purchases.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="startDate">The start date.</param>
		/// <param name="endDate">The end date.</param>
		/// <returns>
		/// Returns data for shop purchases
		/// </returns>
		private DataSet GetDataForShopPurchases(LibraryShopPurchaseReportRequest request, DateTime startDate, DateTime endDate)
		{
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var query = new StringBuilder();
				var param = string.Empty;
				var param1 = string.Empty;
				var param2 = string.Empty;
				var param3 = string.Empty;
				var param4 = string.Empty;
				var param5 = string.Empty;
				query.Append("SELECT PurchasedDate,BookPurchase.SourceId,Price,BookPurchase.License,ISNULL(Reference,'-') AS Reference, ");
				query.Append("Company.SAPIdSoldTo,Company.SAPIdBilling,Company.SAPIdContactPerson,ISNULL(Company.Name,'-') AS Name, ");
				query.Append("Company.SAPId,ISNULL(ConPerName,'-') AS ConPerName,ISNULL(AppUser.Email,'-') AS Email,ISNULL(Company.InvoicePostCode,'-') AS Postcode,ISNULL(Company.InvoiceCity,'-') AS City, ");
				query.Append("Company.InvoiceAddress,Company.PhoneNo,AddedFrom,Company.InvoiceEmailAddress,BookPurchase.License * Price AS TotalAmount, ");
				query.Append("ISNULL(SUM(LibraryCreditTransaction.Amount),0) AS CreditUsed,(BookPurchase.License * Price - ISNULL(SUM(LibraryCreditTransaction.Amount),0)) AS NetAmount,Publisher,CustomerSegment.Name AS Segment ");
				query.Append("FROM BookLicense INNER JOIN BookPurchase ON BookLicense.SourceId = BookPurchase.SourceId AND BookLicense.CompanyId = BookPurchase.CompanyId ");
				query.Append("LEFT JOIN Company ON BookPurchase.CompanyId = Company.CompID ");
				query.Append("LEFT JOIN AppUser ON AppUser.UserID = BookPurchase.AddedBy ");
				query.Append("LEFT JOIN CustomerSegment ON Company.CustomerSegmentId = CustomerSegment.Id ");
				query.Append("LEFT JOIN CustomerSegmentUnit ON CustomerSegment.CustomerSegmentUnitId = CustomerSegmentUnit.Id ");
				query.Append("LEFT JOIN BookPurchaseCreditTransactionMapping ON BookPurchaseCreditTransactionMapping.BookPurchaseId = BookPurchase.Id ");
				query.Append("LEFT JOIN LibraryCreditTransaction ON LibraryCreditTransaction.Id = BookPurchaseCreditTransactionMapping.LibraryCreditTransactionId ");
				query.Append("WHERE BookPurchase.License > 0 AND BookLicense.MarkDeleted <> 1 AND BookPurchase.Remarks <> 'REMOVE' AND Price >= @MinimumBookPrice ");
				if (request.CompanyIds.HasItem())
				{
					query.Append("AND BookPurchase.CompanyId IN ({0}) ");
					param = objDb.AddParameters("c", request.CompanyIds);
				}
				if (request.CustomerSegmentIds.HasItem())
				{
					query.Append("AND Company.CustomerSegmentId IN ({1}) ");
					param1 = objDb.AddParameters("c", request.CustomerSegmentIds);
				}
				if (request.CustomerSegmentUnitIds.HasItem())
				{
					query.Append("AND CustomerSegment.CustomerSegmentUnitId IN ({2}) ");
					param2 = objDb.AddParameters("c", request.CustomerSegmentUnitIds);
				}
				if (request.Publishers.HasItem())
				{
					query.Append("AND BookPurchase.Publisher IN ({3}) ");
					param3 = objDb.AddParameters("p", request.Publishers, DbType.AnsiString);
				}
				if (request.PublicationTitles.HasItem())
				{
					query.Append("AND BookPurchase.SourceId IN (SELECT PublicationTitles.ID FROM PublicationTitles WHERE PublicationTitles.Name IN ({4})) ");
					param4 = objDb.AddParameters("t", request.PublicationTitles, DbType.AnsiString);
				}
				if (request.OrderTypes.HasItem())
				{
					query.Append("AND BookPurchase.AddedFrom IN ({5}) ");
					param5 = objDb.AddParameters("o", request.OrderTypes, DbType.AnsiString);
				}
				query.Append("AND CAST(CONVERT(VARCHAR, BookPurchase.PurchasedDate, 101) AS DATETIME) >= @StartDate AND CAST(CONVERT(VARCHAR, BookPurchase.PurchasedDate, 101) AS DATETIME) <= @EndDate ");
				query.Append("GROUP BY PurchasedDate,BookPurchase.SourceId,Price,BookPurchase.License,Reference,Company.SAPIdSoldTo,Company.SAPIdBilling,Company.SAPIdContactPerson, ");
				query.Append("Company.Name,Company.SAPId,ConPerName,AppUser.Email,Company.InvoicePostCode,Company.InvoiceCity,Company.InvoiceAddress,Company.PhoneNo, ");
				query.Append("AddedFrom,Company.InvoiceEmailAddress,BookPurchase.CompanyId,BookPurchase.Publisher,CustomerSegment.Name ");
				query.Append("ORDER BY BookPurchase.CompanyId,Publisher,BookPurchase.SourceId ");
				objDb.AddParameter("@StartDate", startDate);
				objDb.AddParameter("@EndDate", endDate);
				objDb.AddParameter("@MinimumBookPrice ", BookPrice.MinimumPrice);
				return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query.ToString(), param, param1, param2, param3, param4, param5));
			}
		}

		#endregion
	}
}
