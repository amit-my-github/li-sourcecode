using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher.Request;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{

	/// <summary>
	/// Interface for the book purchase repository.
	/// </summary>
	public interface IBookPurchaseRepository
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
		/// Gets the book by company.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <returns>
		/// Returns book which is assigned or purchased
		/// </returns>
		DataSet GetBookByCompany(int id, int? sourceId);

		/// <summary>
		/// Gets the book by company.
		/// </summary>
		/// <param name="sourceIds">The source ids.</param>
		/// <param name="startRow">The start row.</param>
		/// <param name="endRow">The end row.</param> 
		/// <param name="publisher">The publisher.</param>
		/// <param name="isExport">if set to true then is export.</param>
		/// <param name="companyIds">The company ids.</param>
		/// <param name="fetchAddedFrom">if set to true, then fetch added from.</param>
		/// <returns>
		/// Returns Data set
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		DataSet GetBookByCompany(ICollection<int?> sourceIds, int? startRow, int? endRow, string publisher, bool isExport, ICollection<int> companyIds, bool fetchAddedFrom);

		/// <summary>
		/// Adds the book purchase.
		/// </summary>
		/// <param name="books">The book purchases.</param>
		void SaveBooks(ICollection<BookPurchase> books);

		/// <summary>
		/// Saves the book.
		/// </summary>
		/// <param name="book">The book.</param>
		/// <returns>
		/// Returns book purchase id.
		/// </returns>
		long SaveBook(BookPurchase book);

		/// <summary>
		/// Gets the books.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="sourceId">The source identifier.</param>
		/// <returns>
		/// Returns allocated books
		/// </returns>
		DataSet GetBooksLicense(int companyId, int? sourceId);

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		void DeleteByCompanyId(ICollection<int> companyIds);

		/// <summary>
		/// Gets the order reference.
		/// </summary>
		/// <param name="sourceId">The source identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns order reference
		/// </returns>
		string GetOrderReference(int? sourceId, int companyId);

		/// <summary>
		/// Gets the purchased book history by publisher.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <param name="publisher">The publisher.</param>
		/// <returns>
		/// Returns books collection
		/// </returns>
		DataSet GetBooksByPublisher(int month, int year, string publisher);

		/// <summary>
		/// Gets the publishers.
		/// </summary>
		/// <returns>
		/// Returns publishers
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		ICollection<string> GetPublishers();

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
		DataSet GetBookTransactionHistory(int companyId, int? sourceId, int startOffset, int endOffset);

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
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "End")]
		DataSet GetBookTransactionHistoryForPublisher(string companyName, int? sourceId, string publisher, int start, int end);

		/// <summary>
		/// Gets the book purchased statistic.
		/// </summary>
		/// <param name="publisher">The publisher.</param>
		/// <param name="sourceIds">The source ids.</param>
		/// <returns>
		/// Returns total count of book purchased by different companies
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		DataSet GetBookPurchasedStatistic(string publisher, ICollection<int?> sourceIds);

		/// <summary>
		/// Gets the book by company.
		/// </summary>
		/// <param name="companyId">The company id.</param>
		/// <param name="publisher">The publisher.</param>
		/// <returns>Returns books Ids</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		ICollection<int?> GetBookIds(int companyId, string publisher);

		/// <summary>
		/// Updates the added from.
		/// </summary>
		/// <param name="id">The identifier.</param>
		void UpdateAddedFrom(long id);

		/// <summary>
		/// Gets the book purchase information by company.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns book purchase information
		/// </returns>
		ICollection<BookPurchaseDTO> GetBookPurchaseInformationByCompany(int companyId);

		/// <summary>
		/// Gets the company statistic.
		/// </summary>
		/// <param name="sourceIds">The source ids.</param>
		/// <returns>Returns the company statistic.</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		DataSet GetCompanyStatistic(ICollection<int?> sourceIds);

		/// <summary>
		/// Gets the access code by source identifier.
		/// </summary>
		/// <param name="accessCode">The access code.</param>
		/// <returns>
		/// Returns access code id
		/// </returns>
		int? GetAccessCodeId(string accessCode);

		/// <summary>
		/// Gets the books license source ids by company identifier.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns allocated books  
		/// </returns>
		DataSet GetBooksLicenseSourceIdsByCompanyId(int companyId);

		/// <summary>
		/// Gets the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="endOffset">The end offset.</param>
		/// <returns>
		/// Returns the library book sales statistics
		/// </returns>
		DataSet GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request, int? endOffset);

		/// <summary>
		/// Gets the shop purchases.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns the shop purchases
		/// </returns>
		DataSet GetShopPurchases(LibraryShopPurchaseReportRequest request);

		#endregion
	}
}
