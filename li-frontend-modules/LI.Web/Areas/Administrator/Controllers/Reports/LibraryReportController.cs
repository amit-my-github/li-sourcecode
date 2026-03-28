using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;
using LibraryReportData = LI.Model.BusinessModel.Reports.Library.LibraryReportData;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
	/// <summary>
	/// Library report controller
	/// </summary>
	/// <seealso cref="BaseController" />
	[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
	public class LibraryReportController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The default criteria provider service proxy
		/// </summary>
		private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

		/// <summary>
		/// The _publisher and publication list provider service proxy
		/// </summary>
		private IPublisherAndPublicationListProviderServiceProxy _publisherAndPublicationListProviderServiceProxy;

		/// <summary>
		/// The library report service proxy
		/// </summary>
		private ILibraryReportServiceProxy _libraryReportServiceProxy;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the library report service proxy.
		/// </summary>
		/// <value>
		/// The library report service proxy.
		/// </value>
		public ILibraryReportServiceProxy LibraryReportServiceProxy
		{
			get => _libraryReportServiceProxy ?? (_libraryReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _libraryReportServiceProxy = value;
		}

		/// <summary>
		/// Gets or sets the content management service.
		/// </summary>
		/// <value>
		/// The content management service.
		/// </value>
		public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
		{
			get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _defaultCriteriaProviderServiceProxy = value;
		}

		/// <summary>
		/// Gets or sets the publisher and publication list provider service proxy.
		/// </summary>
		/// <value>
		/// The publisher and publication list provider service proxy.
		/// </value>
		public IPublisherAndPublicationListProviderServiceProxy PublisherAndPublicationListProviderServiceProxy
		{
			get => _publisherAndPublicationListProviderServiceProxy ?? (_publisherAndPublicationListProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _publisherAndPublicationListProviderServiceProxy = value;
		}

		#endregion

		#region Actions

		/// <summary>
		/// Indexes this instance.
		/// </summary>
		/// <returns>
		/// Return library usage report main page
		/// </returns>
		public ActionResult Index()
		{
			if (Request.Url != null)
			{
				var currentRequestUrl = Request.Url.ToString();
				if (!string.IsNullOrWhiteSpace(currentRequestUrl) && currentRequestUrl.IndexOf("/liadminreport", StringComparison.OrdinalIgnoreCase) != -1 && !SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
				{
					return Redirect(string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=F", "usermenu/logoff/", GeneralQueryStringKey.HomeLogOff));
				}
			}
			var libraryReportViewModel = new LibraryReportViewModel();
			var libraryReportData = DefaultCriteriaProviderService.GetLibraryReportGeneralFilters();
			if (libraryReportData != null)
			{
				libraryReportViewModel = Mapper.Map<LibraryReportData, LibraryReportViewModel>(libraryReportData);
				libraryReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(libraryReportData.CustomerSegmentItems));
				libraryReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(libraryReportData.CustomerSegmentUnitItems));
				libraryReportViewModel.Companies.AddRange(GetCompanies(libraryReportData.Companies));
				libraryReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
				libraryReportViewModel.OrderTypes.AddRange(ReportsHelper.GetLibraryOrderTypes());
				if (libraryReportViewModel.Applications.Count > 0)
				{
					foreach (var item in libraryReportViewModel.Applications.Where(item => string.Equals(item.ApplicationName, LI.Core.Common.Constants.Application.AllApplications, StringComparison.Ordinal)))
					{
						item.ApplicationName = TextResources.AdminReportAllApplication;
					}
				}
				if (libraryReportViewModel.SubSites.Count > 0)
				{
					libraryReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
				}
			}
			libraryReportViewModel.StartDate = new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			libraryReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			return View(libraryReportViewModel);
		}

		/// <summary>
		/// Gets the publications.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		/// <returns>
		/// Returns Publishers.
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetPublishers(ICollection<int> companyIds)
		{
			if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
			{
				var publishers = PublisherAndPublicationListProviderServiceProxy.GetPublishersOfCompanies(companyIds.HasItem() ? companyIds : new List<int>());
				return publishers.HasItem() ? Json(publishers, ContentType.ApplicationJson, Encoding.UTF8) : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
			}
			return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the publications.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		/// <param name="publishers">The publishers.</param>
		/// <returns>
		/// Returns publications.
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetPublications(ICollection<int> companyIds, ICollection<string> publishers)
		{
			if (publishers.HasItem())
			{
				var publicationRequest = new PublicationRequest();
				publicationRequest.CompanyIds.AddRange(companyIds.HasItem() ? companyIds : new List<int>());
				publicationRequest.Publishers.AddRange(publishers);
				var publicationTitles = PublisherAndPublicationListProviderServiceProxy.GetPublicationTitlesOfPublishers(publicationRequest);
				if (publicationTitles.HasItem())
				{
					var publicationTitleCollection = publicationTitles.Select(x => new AutoCompleteSuggestion { Value = x.Key, Data = x.Value });
					return Json(publicationTitleCollection, ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetReportData(LibraryReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryReportRequest = Mapper.Map<LibraryReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryReportRequest>(request);
					libraryReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = LibraryReportServiceProxy.GetChart(libraryReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.LibraryReportData, LibraryReportResponse>(responseData);
					}
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the shop purchases report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetShopPurchasesReportData(LibraryReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryReportRequest = Mapper.Map<LibraryReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryReportRequest>(request);
					libraryReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = LibraryReportServiceProxy.GetShopPurchasesChart(libraryReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.LibraryReportData, LibraryReportResponse>(responseData);
					}
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryReportRequest = Mapper.Map<LibraryBookSalesStatisticsReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsReportRequest>(request);
					var responseData = LibraryReportServiceProxy.GetLibraryBookSalesStatistics(libraryReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsData, LibraryBookSalesStatisticsData>(responseData);
					}
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Sends the library book sales statistics.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult SendLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryReportRequest = Mapper.Map<LibraryBookSalesStatisticsReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryBookSalesStatisticsReportRequest>(request);
					libraryReportRequest.UserId = SessionManager.UserId ?? 0;
					LibraryReportServiceProxy.SendLibraryBookSalesStatisticsReportData(libraryReportRequest);
					response.Success = true;
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Libraries the report export.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult LibraryReportExport(LibraryReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryReportRequest = Mapper.Map<LibraryReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryReportRequest>(request);
					libraryReportRequest.UserId = SessionManager.UserId ?? 0;
					LibraryReportServiceProxy.SendReportData(libraryReportRequest);
					response.Success = true;
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Sends the shop purchases.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns JSON result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult SendShopPurchases(LibraryShopPurchaseReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var libraryShopPurchaseReportRequest = Mapper.Map<LibraryShopPurchaseReportRequest, LI.Model.BusinessModel.Reports.Library.LibraryShopPurchaseReportRequest>(request);
					libraryShopPurchaseReportRequest.UserId = SessionManager.UserId ?? 0;
					LibraryReportServiceProxy.SendShopPurchases(libraryShopPurchaseReportRequest);
					response.Success = true;
				}
				else
				{
					response.Message = message;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the companies.
		/// </summary>
		/// <param name="companyData">The company data.</param>
		/// <returns>
		/// Returns companies
		/// </returns>
		private static ICollection<SelectListItem> GetCompanies(ICollection<CompanyData> companyData)
		{
			var companies = new List<SelectListItem>();
			if (companyData.HasItem())
			{
				companies.AddRange(companyData.Select(item => new SelectListItem
				{
					Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", item.CompanyName, item.CompanyType),
					Value = item.CompanyId.ToString(CultureInfo.InvariantCulture)
				}));
			}
			return companies;
		}

		#endregion
	}
}
