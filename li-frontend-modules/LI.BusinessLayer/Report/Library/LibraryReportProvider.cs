using AutoMapper;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports.Library;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.BusinessLayer.Report.Library
{
	/// <summary>
	/// Library report provider class
	/// </summary>
	public class LibraryReportProvider : BusinessBase, ILibraryReportProvider
	{
		#region Member variables

		/// <summary>
		/// The chart result parser
		/// </summary>
		private readonly ILibraryReportChartDataProvider _chart;

		/// <summary>
		/// The company list provider.
		/// </summary>
		private readonly ICompanyListProvider _companyListProvider;

		/// <summary>
		/// The book purchase repository
		/// </summary>
		private readonly IBookPurchaseRepository _bookPurchaseRepository;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="LibraryReportProvider" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="chart">The chart.</param>
		/// <param name="companyListProvider">The company list provider.</param>
		/// <param name="bookPurchaseRepository">The book purchase repository.</param>
		public LibraryReportProvider(string subSiteCode, ILibraryReportChartDataProvider chart, ICompanyListProvider companyListProvider, IBookPurchaseRepository bookPurchaseRepository)
		{
			_chart = chart;
			_companyListProvider = companyListProvider;
			_bookPurchaseRepository = bookPurchaseRepository;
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
			_chart.SubSiteCode = subSiteCode;
			_companyListProvider.SubSiteCode = subSiteCode;
		}

		/// <summary>
		/// Called when UI culture code changed.
		/// </summary>
		/// <param name="uiCultureCode">The UI culture code.</param>
		public override void OnUiCultureCodeChange(string uiCultureCode)
		{
			base.OnUiCultureCodeChange(uiCultureCode);
			_chart.UiCultureCode = uiCultureCode;
			_companyListProvider.UiCultureCode = uiCultureCode;
		}

		/// <summary>
		/// Gets the chart data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Library report data
		/// </returns>
		public LibraryReportData GetChart(LibraryReportRequest request)
		{
			LibraryReportData libraryReportData = null;
			if (request != null)
			{
				SetCompanyIdsAndReportPeriod(request);
				libraryReportData = _chart.GetChartData(request);
			}
			return libraryReportData;
		}

		/// <summary>
		/// Gets the shop purchases chart.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Library report data
		/// </returns>
		public LibraryReportData GetShopPurchasesChart(LibraryReportRequest request)
		{
			LibraryReportData libraryReportData = null;
			if (request != null)
			{
				SetCompanyIdsAndReportPeriod(request);
				libraryReportData = _chart.GetShopPurchasesChartData(request);
			}
			return libraryReportData;
		}

		/// <summary>
		/// Gets the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns library book sales statistics
		/// </returns>
		public LibraryBookSalesStatisticsData GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
		{
			var reportData = new LibraryBookSalesStatisticsData();
			if (request != null)
			{
				_bookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				var endOffset = request.StartOffset != 0 ? request.PageSize + request.StartOffset - 1 : request.PageSize + request.StartOffset;
				SetSalesStatisticsCompanyIds(request);
				var reportRequest = Mapper.Map<LibraryBookSalesStatisticsReportRequest, Data.Repository.Publisher.Request.LibraryBookSalesStatisticsReportRequest>(request);
				var data = _bookPurchaseRepository.GetLibraryBookSalesStatistics(reportRequest, endOffset);
				if (data.HasData())
				{
					var libraryBookSalesStatistics = data.Tables[0].AsEnumerable().Select(x => new LibraryBookSalesStatistics
					{
						TotalBooksPurchasedFromShop = x.Field<int>("TotalBooksPurchasedFromShop"),
						TotalLibraryConverterBooks = x.Field<int>("TotalLibraryConverterBooks"),
						TotalAllInBooks = x.Field<int>("TotalAllInBooks"),
						TotalAnnualPackageBooks = x.Field<int>("TotalAnnualPackageBooks"),
						TotalCollectionAccessBooks = x.Field<int>("TotalCollectionAccessBooks"),
						CompanyName = x.Field<string>("CompanyName")
					}).ToList();
					reportData.LibraryBookSalesStatistics.AddRange(libraryBookSalesStatistics);
					reportData.TotalRecords = data.Tables[0].Rows[0].Field<int>("TotalRows");
				}
			}
			return reportData;
		}

		/// <summary>
		/// Sets the company ids and report period.
		/// </summary>
		/// <param name="request">The request.</param>
		private void SetCompanyIdsAndReportPeriod(LibraryReportRequest request)
		{
			request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
			SetCompanyIds(request);
		}

		/// <summary>
		/// Sets the company ids.
		/// </summary>
		/// <param name="request">The request.</param>
		private void SetCompanyIds(LibraryReportRequest request)
		{
			if (!request.CompanyIds.Any())
			{
				var companyIds = GetCompanyIds();
				if (companyIds.HasItem())
				{
					request.CompanyIds.AddRange(companyIds);
				}
			}
		}

		/// <summary>
		/// Sets the sales statistics company ids.
		/// </summary>
		/// <param name="request">The request.</param>
		private void SetSalesStatisticsCompanyIds(LibraryBookSalesStatisticsReportRequest request)
		{
			if (!request.CompanyIds.Any())
			{
				var companyIds = GetCompanyIds();
				if (companyIds.HasItem())
				{
					request.CompanyIds.AddRange(companyIds);
				}
			}
		}

		/// <summary>
		/// Gets the company ids.
		/// </summary>
		/// <returns>
		/// Returns i collection
		/// </returns>
		private ICollection<int> GetCompanyIds()
		{
			var companyIds = new List<int>();
			var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
			if (companyData.HasItem())
			{
				companyIds.AddRange(companyData.Select(item => item.CompanyId).ToList());
			}
			return companyIds;
		}

		#endregion
	}
}
