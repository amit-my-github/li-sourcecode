using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.Publisher;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
	/// <summary>
	/// Companies controller class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
	public class CompaniesController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The company management service
		/// </summary>
		private ICompanyManagementServiceProxy _companyManagementService;


		/// <summary>
		/// The content management service
		/// </summary>
		private ICompanySettingManagementServiceProxy _companySettingServiceProxy;

		/// <summary>
		/// The publisher service proxy
		/// </summary>
		private IPublisherServiceProxy _publisherServiceProxy;

		/// <summary>
		/// The language management service
		/// </summary>
		private ILanguageServiceProxy _languageService;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the company management service.
		/// </summary>
		/// <value>
		/// The company management service.
		/// </value>
		public ICompanyManagementServiceProxy CompanyManagementService
		{
			get
			{
				return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _companyManagementService = value; }
		}

		/// <summary>
		/// Gets or sets the publisher service.
		/// </summary>
		/// <value>
		/// The publisher service.
		/// </value>
		public IPublisherServiceProxy PublisherService
		{
			get
			{
				return _publisherServiceProxy ?? (_publisherServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _publisherServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the company setting management service.
		/// </summary>
		/// <value>
		/// The company setting management service.
		/// </value>
		public ICompanySettingManagementServiceProxy CompanySettingManagementService
		{
			get
			{
				return _companySettingServiceProxy ?? (_companySettingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanySettingManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _companySettingServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the language service.
		/// </summary>
		/// <value>
		/// The language service.
		/// </value>
		public ILanguageServiceProxy LanguageService
		{
			get
			{
				return _languageService ?? (_languageService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILanguageServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _languageService = value; }
		}

		#endregion

		#region Actions

		/// <summary>
		/// Default action method for company list page.
		/// </summary>
		/// <returns>
		/// Returns list view
		/// </returns>
		[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SsoAdministrator })]
		public ActionResult Index()
		{
			var companyStatisticsDataCounts = CompanyManagementService.GetCompanyStatisticsDataCounts();
			var companyStatisticsCountsViewModel = Mapper.Map<CompanyStatisticsDataCounts, CompanyStatisticsCountsViewModel>(companyStatisticsDataCounts);
			return View(companyStatisticsCountsViewModel);
		}

		/// <summary>
		/// Indexes the specified request.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// List of companies based on searching, sorting and paging criteria
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SsoAdministrator })]
		public ActionResult GetCompanyList(CompanyListRequest request)
		{
			var response = CompanyManagementService.GetCompanyList(request);
			return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the recently viewed companies.
		/// </summary>
		/// <returns>
		/// List of recently viewed companies
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method")]
		[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SsoAdministrator })]
		public ActionResult GetRecentlyViewedCompanies()
		{
			var userId = SessionManager.UserId ?? 0;
			var response = CompanyManagementService.GetRecentlyViewedCompanies(userId);
			return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Action method for creates company.
		/// </summary>
		/// <returns>Return view for create company</returns>
		public ActionResult Create()
		{
			var companyOptions = new CompanyOptionViewModel
			{
				NotifyInternalNews = true,
				IsUseKluwerEip = true,
				IsAllowAccountDeactivation = true,
				IsDisplayKnowhowOnPhp = true,
				IsAllowReportingToPublisher = true,
				EnableNpsDashboard = true,
				EnableNpsFeedbackCampaign = true
			};
			var companyDetailViewModel = new CompanyDetailViewModel
			{
				SendUserMailsAfterDays = 10,
				CompanyOptions = companyOptions
			};
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(GetSubSiteInformationForCreate());
			companyDetailViewModel.CompanyTypeOptions.AddRange(GetCompanyTypeOptions());
			companyDetailViewModel.Publishers.AddRange(GetPublishers());
			companyDetailViewModel.BillingMethods.AddRange(GetBillingMethodType());
			companyDetailViewModel.MetadataDeliveryFormats.AddRange(GetMetadataDeliveryFormatType());
			companyDetailViewModel.PilotTypeOptions.AddRange(GetPilotTypeOptions());
			companyDetailViewModel.CustomerSegmentItems.AddRange(GetCustomerSegments(CompanyManagementService.GetCustomerSegments()));
			companyDetailViewModel.CompanyLanguageAccesses.AddRange(GetCompanyLanguageAccesses(null, true));
			return View("CreateEditCompany", companyDetailViewModel);
		}

		/// <summary>
		/// Edits the specified identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="status">The status.</param>
		/// <returns>Return view for edit company</returns>
		public ActionResult Edit(int id, string status)
		{
			ActionResult result;
			if (id > 0)
			{
				var responseResult = CompanyManagementService.GetCompanyData(id, SessionManager.UserId ?? 0);
				if (responseResult != null)
				{
					var companyDetailViewModel = Mapper.Map<CompanyDetail, CompanyDetailViewModel>(responseResult);
					companyDetailViewModel.ContractStartDate = responseResult.ContractStartDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
					if (responseResult.ContractEndDate != null) companyDetailViewModel.ContractEndDate = responseResult.ContractEndDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
					companyDetailViewModel.CompanyTypeOptions.AddRange(GetCompanyTypeOptions());
					companyDetailViewModel.PilotTypeOptions.AddRange(GetPilotTypeOptions());
					companyDetailViewModel.SelfServiceEmailSuffixes = responseResult.SelfServiceEmailSuffixes.ToSeparateString(",");
					GetSubSiteInformation(companyDetailViewModel, responseResult.CompanySubSiteAccess);
					companyDetailViewModel.Publishers.AddRange(GetPublishers());
					companyDetailViewModel.BillingMethods.AddRange(GetBillingMethodType());
					companyDetailViewModel.MetadataDeliveryFormats.AddRange(GetMetadataDeliveryFormatType());
					companyDetailViewModel.CustomerSegmentItems.Clear();
					companyDetailViewModel.CustomerSegmentItems.AddRange(GetCustomerSegments(responseResult.CustomerSegmentsGroup));
					companyDetailViewModel.CompanyLanguageAccesses.AddRange(GetCompanyLanguageAccesses(responseResult.CompanyLanguageAccesses as List<CompanyLanguageAccess>, false));
					if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
					{
						var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.UserDetailSaveSuccess };
						companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
					}
					result = View("CreateEditCompany", companyDetailViewModel);
				}
				else
				{
					result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
				}
			}
			else
			{
				result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return result;
		}

		/// <summary>
		/// Company edit action method.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		/// <returns>Company edit and return company edit view.</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int? id, CompanyDetailViewModel companyDetailViewModel)
		{
			ActionResult result;
			if (ModelState.IsValid)
			{
				result = ValidateCompanyDetail(companyDetailViewModel);
				if (result != null)
				{
					SetDefaultViewModelValue(companyDetailViewModel);
					return result;
				}
				SetDefaultValue(companyDetailViewModel);
				var companyDetail = Mapper.Map<CompanyDetailViewModel, CompanyDetail>(companyDetailViewModel);
				SetCompanyDetail(id, companyDetailViewModel, companyDetail);
				var response = id.HasValue && id.Value > 0 ? CompanyManagementService.Update(companyDetail) : CompanyManagementService.Add(companyDetail);
				ViewBag.status = response.CompanyStatus;
				if (!id.HasValue && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					result = RedirectToRoute("Administrator_Company_Action", new
					{
						Controller = "Companies",
						action = "Edit",
						id = response.CompanyId,
						status = ResponseStatus.Success
					});
				}
				else
				{
					SetDefaultViewModelValue(companyDetailViewModel);
					if (id.HasValue && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
					{
						var companySiteAccessData = CompanyManagementService.GetCompanyDataSiteIds(id.Value);
						if (companyDetailViewModel.SubSiteAccessViewModel != null)
						{
							foreach (var companyData in companyDetailViewModel.SubSiteAccessViewModel)
							{
								companyData.IsLogoExists = companySiteAccessData.Any(x => x.Equals(companyData.SubSiteId));
							}
						}
					}
					var messageByStatus = GetMessageByStatus(response.Status, out string message);
					var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = messageByStatus, Message = message };
					companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
					result = View("CreateEditCompany", companyDetailViewModel);
				}
			}
			else
			{
				SetDefaultViewModelValue(companyDetailViewModel);
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			return result;
		}

		/// <summary>
		/// Gets the logo image information.
		/// </summary>
		/// <returns>Return image file</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public ActionResult GetLogoImage(int companyId, int subSiteId)
		{
			ActionResult companyActionResult = null;
			var responseResult = CompanySettingManagementService.GetLogo(companyId, subSiteId);
			if (responseResult != null && !string.IsNullOrWhiteSpace(responseResult.LogoImageContentType) && responseResult.LogoImage != null && responseResult.LogoImage.Length > 0)
			{
				byte[] imageData = responseResult.LogoImage;
				companyActionResult = File(imageData, responseResult.LogoImageContentType);
			}
			return companyActionResult;
		}

		/// <summary>
		/// Sets the default value.
		/// </summary>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		private static void SetDefaultValue(CompanyDetailViewModel companyDetailViewModel)
		{
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.CompanyType))
			{
				var companyTypes = GetCompanyTypeOptions();
				companyDetailViewModel.CompanyType = companyTypes.Exists(x => x.Value.Equals(companyDetailViewModel.CompanyType, StringComparison.OrdinalIgnoreCase)) ? companyDetailViewModel.CompanyType : CompanyType.Regular;
			}
			else
			{
				companyDetailViewModel.CompanyType = CompanyType.Regular;
			}
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.PilotType))
			{
				var pilotTypes = GetPilotTypeOptions();
				companyDetailViewModel.PilotType = pilotTypes.Any(x => string.Equals(x.Value, companyDetailViewModel.PilotType, StringComparison.OrdinalIgnoreCase)) ? companyDetailViewModel.PilotType : null;
			}
			else
			{
				companyDetailViewModel.PilotType = null;
			}
		}

		/// <summary>
		/// Removes the companies.
		/// </summary>
		/// <param name="companyDetailsViewModels">The company details view models.</param>
		/// <returns>Returns Action result</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult RemoveCompanies(ICollection<CompanyDetailsViewModel> companyDetailsViewModels)
		{
			var companyActionViewModel = new CompanyActionViewModel();
			if (companyDetailsViewModels != null && companyDetailsViewModels.Count > 0)
			{

				var companyNameList = companyDetailsViewModels.OrderBy(x => x.Name).Select(x => x.Name).ToList();
				string companyNames = companyNameList.ToSeparateString(", ");
				companyActionViewModel.CompanyIds = companyDetailsViewModels.Select(x => x.Id).ToList();
				companyActionViewModel.DisplayText = companyNames;
			}
			return PartialView(PartialViewPath.AdministratorRemoveCompanies, companyActionViewModel);
		}

		/// <summary>
		/// Removes the selected companies.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		/// <returns>Returns Json result</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult RemoveSelectedCompanies(ICollection<int> companyIds)
		{
			var removeCompanyRequest = new RemoveCompanyRequest
			{
				CompanyIds = companyIds,
				LoggedInUserId = SessionManager.UserId ?? 0
			};
			var response = CompanyManagementService.DeleteCompanies(removeCompanyRequest);
			JsonResult result = !string.IsNullOrWhiteSpace(response) && !string.Equals(response, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase)
				? Json(LightBoxResult.GetResult(true, false, false, TextResources.RemoveCompanySuccessMessage))
				: Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
			return result;
		}

		/// <summary>
		/// To delete the company logo
		/// </summary>
		/// <returns>Returns Json result.</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteCompanyLogo(int id, int subSiteId)
		{
			var status = CompanyManagementService.DeleteCompanyLogo(id, subSiteId);
			return string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
				? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
				: (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Previews the color selection.
		/// </summary>
		/// <param name="previewColorSelectionViewModel">The preview color selection view model.</param>
		/// <returns>
		/// Returns preview color selection view
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult PreviewColorSelection(PreviewColorSelectionViewModel previewColorSelectionViewModel)
		{
			return PartialView(PartialViewPath.PreviewColorSelection, GetPreviewColorSelectionModel(previewColorSelectionViewModel));
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets preview color selection model.
		/// </summary>
		/// <returns>Returns preview color selection model.</returns>
		public static PreviewColorSelectionViewModel GetPreviewColorSelectionModel(PreviewColorSelectionViewModel previewColorSelectionViewModel)
		{
			var subSiteCode = SubSiteManager.GetSubSiteCode(previewColorSelectionViewModel.SubSiteId);
			previewColorSelectionViewModel.PrimaryColor = ThemeManager.GetPrimaryThemeColor(previewColorSelectionViewModel.PrimaryColor, subSiteCode);
			previewColorSelectionViewModel.SecondaryColor = ThemeManager.GetSecondaryThemeColor(previewColorSelectionViewModel.SecondaryColor, subSiteCode);
			previewColorSelectionViewModel.SecondaryForeColor = ThemeManager.GetSecondaryThemeForeColor(previewColorSelectionViewModel.SecondaryForeColor, subSiteCode);
			return previewColorSelectionViewModel;
		}

		/// <summary>
		/// Gets the default view model value.
		/// </summary>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		private void SetDefaultViewModelValue(CompanyDetailViewModel companyDetailViewModel)
		{
			companyDetailViewModel.CustomerSegmentItems.AddRange(GetCustomerSegments(CompanyManagementService.GetCustomerSegments()));
			companyDetailViewModel.CompanyTypeOptions.AddRange(GetCompanyTypeOptions());
			companyDetailViewModel.PilotTypeOptions.AddRange(GetPilotTypeOptions());
			companyDetailViewModel.Publishers.AddRange(GetPublishers());
			companyDetailViewModel.BillingMethods.AddRange(GetBillingMethodType());
			companyDetailViewModel.MetadataDeliveryFormats.AddRange(GetMetadataDeliveryFormatType());
			GetSubSiteInformation(companyDetailViewModel.SubSiteAccessViewModel);
		}

		/// <summary>
		/// Validation company detail action result.
		/// </summary>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		/// <returns>Return validation company detail action result</returns>
		private ActionResult ValidateCompanyDetail(CompanyDetailViewModel companyDetailViewModel)
		{
			ActionResult result = null;
			if (string.IsNullOrWhiteSpace(companyDetailViewModel.ContractStartDate) || !ValidateDate(companyDetailViewModel.ContractStartDate))
			{
				ModelState.AddModelError("ContractStartDate", TextResources.UserDetailInvalidStartDateMessage);
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			if (string.IsNullOrWhiteSpace(companyDetailViewModel.ContractEndDate) || !ValidateDate(companyDetailViewModel.ContractEndDate))
			{
				ModelState.AddModelError("ContractEndDate", TextResources.UserDetailInvalidEndDateMessage);
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			FrontEndActionMessageViewModel frontEndActionMessageViewModel = null;
			foreach (var fileName in companyDetailViewModel.SubSiteAccessViewModel.Where(item => item.File != null).Select(x => x.File.FileName))
			{
				if (!string.IsNullOrWhiteSpace(fileName) && !(string.Equals(Path.GetExtension(fileName), FileExtension.Gif, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(fileName), FileExtension.Jpeg, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(fileName), FileExtension.Jpg, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(fileName), FileExtension.Png, StringComparison.OrdinalIgnoreCase)))
				{
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminNewsInvalidNewsletterImageFormatMessage };
					companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
					result = View("CreateEditCompany", companyDetailViewModel);
				}
			}
			if (!companyDetailViewModel.SubSiteAccessViewModel.Exists(item => item.IsAccess))
			{
				frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminCompanyDetailSelectSubSiteMessage };
				companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.SelfServiceEmailSuffixes) && !ValidateSelfServiceEmailSuffix(companyDetailViewModel.SelfServiceEmailSuffixes))
			{
				frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminCompanyDetailInvalidSelfServiceEmailSuffixMessage };
				companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.BillingEmailAddress) && !IsValidEmail(companyDetailViewModel.BillingEmailAddress.TrimEnd(",".ToCharArray())))
			{
				frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidBillingEmail };
				companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
				result = View("CreateEditCompany", companyDetailViewModel);
			}
			ValidateCompanyLanguageAccessDetail(companyDetailViewModel, ref result, ref frontEndActionMessageViewModel);
			return result;
		}

		/// <summary>
		/// Determines whether the specified email is correct or not.
		/// </summary>
		/// <param name="emailMalling">The email malling.</param>
		/// <returns>
		/// true if it is valid email otherwise return false.
		/// </returns>
		private static bool IsValidEmail(string emailMalling)
		{
			var valid = true;
			var regEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
			List<string> billingEmails = emailMalling.Split(",".ToCharArray()).ToList();
			if (billingEmails.HasItem() && billingEmails.Exists(itm => !string.IsNullOrWhiteSpace(itm) && !regEmail.IsMatch(itm)))
			{
				valid = false;
			}
			return valid;
		}

		/// <summary>
		/// Gets the company type options.
		/// </summary>
		/// <returns>Returns list of company type options.</returns>
		private static List<SelectListItem> GetCompanyTypeOptions()
		{
			return new List<SelectListItem>
				{
					new SelectListItem
						{
							Text = TextResources.Customer,
							Value = CompanyType.Regular
						},
					new SelectListItem
						{
							Text = TextResources.University,
							Value = CompanyType.University
						},
					new SelectListItem
						{
							Text = TextResources.Government,
							Value = CompanyType.Government
						},
					new SelectListItem
						{
							Text = TextResources.Alumni,
							Value = CompanyType.Alumni
						}
				};
		}

		/// <summary>
		/// Gets the customer segment.
		/// </summary>
		/// <param name="customerSegmentsGroup">The customer segments group.</param>
		/// <returns>Returns customer segments data</returns>
		private static ICollection<SelectListItem> GetCustomerSegments(ICollection<CustomerSegment> customerSegmentsGroup)
		{
			List<SelectListItem> selectedListItems = null;
			if (customerSegmentsGroup.HasItem())
			{
				selectedListItems = new List<SelectListItem>();
				foreach (var segmentGroup in customerSegmentsGroup.Select(x => x.CustomerSegmentUnitName).Distinct())
				{
					var group = new SelectListGroup { Name = segmentGroup };
					selectedListItems.AddRange(customerSegmentsGroup.Where(x => string.Equals(x.CustomerSegmentUnitName, segmentGroup, StringComparison.OrdinalIgnoreCase)).Select(x => new SelectListItem
					{
						Text = x.Name,
						Value = x.Id.ToString(CultureInfo.InvariantCulture),
						Group = group
					}).ToList());
				}
			}
			return selectedListItems;
		}

		/// <summary>
		/// Gets the pilot type options.
		/// </summary>
		/// <returns>
		/// Returns pilot types.
		/// </returns>
		private static ICollection<SelectListItem> GetPilotTypeOptions()
		{
			return new List<SelectListItem>
				{
					new SelectListItem
						{
							Text = TextResources.Not
						},
					new SelectListItem
						{
							Text = TextResources.Customer,
							Value = PilotType.Customer
						},
						new SelectListItem
						{
							Text = TextResources.Internal,
							Value = PilotType.Internal
						}
				};
		}

		/// <summary>
		/// Gets the sub site information.
		/// </summary>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		/// <param name="companySubSiteAccesses">The company sub site accesses.</param>
		private static void GetSubSiteInformation(CompanyDetailViewModel companyDetailViewModel, ICollection<CompanySubSiteAccess> companySubSiteAccesses)
		{
			var subSiteAccessViewModels = new List<SubSiteAccessViewModel>();
			foreach (var subsites in SubSiteManager.SubSites.Where(x => x.Id > 0))
			{
				var subSiteAccessViewModel = new SubSiteAccessViewModel
				{
					SubSiteId = subsites.Id,
					SubSiteName = subsites.Name
				};

				if (companySubSiteAccesses != null)
				{
					foreach (var companySubSiteAccess in companySubSiteAccesses)
					{
						if (companySubSiteAccess.SubSiteId == subsites.Id)
						{
							subSiteAccessViewModel.IsAccess = true;
							subSiteAccessViewModel.ThemeColor = companySubSiteAccess.ThemeColor;
							subSiteAccessViewModel.SecondaryThemeColor = companySubSiteAccess.SecondaryThemeColor;
							subSiteAccessViewModel.SecondaryThemeForeColor = companySubSiteAccess.SecondaryThemeForeColor;
							subSiteAccessViewModel.IsLogoExists = companySubSiteAccess.IsLogoExists;
							subSiteAccessViewModel.LogoImage = companySubSiteAccess.LogoImage;
							subSiteAccessViewModel.LogoImageContentType = companySubSiteAccess.LogoImageContentType;
						}
					}
				}
				subSiteAccessViewModels.Add(subSiteAccessViewModel);
			}
			companyDetailViewModel.SubSiteAccessViewModel.AddRange(subSiteAccessViewModels);
		}

		/// <summary>
		/// Gets the sub site information.
		/// </summary>
		/// <param name="subSiteAccesses">The sub site accesses.</param>
		/// <returns>Returns sub-site information.</returns>
		private static void GetSubSiteInformation(List<SubSiteAccessViewModel> subSiteAccesses)
		{
			foreach (var subsites in SubSiteManager.SubSites.Where(x => x.Id > 0))
			{
				SubSiteInformation subsite = subsites;
				foreach (var siteAccessViewModel in subSiteAccesses.Where(x => x.SubSiteId == subsite.Id))
				{
					if (siteAccessViewModel.SubSiteId == subsite.Id)
					{
						siteAccessViewModel.SubSiteName = subsites.Name;
					}
				}
			}
		}

		/// <summary>
		/// Gets the publishers.
		/// </summary>
		/// <returns>Returns list of publishers.</returns>
		private List<SelectListItem> GetPublishers()
		{
			var publishers = PublisherService.GetAllPublishers().Select(publisher => new SelectListItem
			{
				Text = publisher.Name,
				Value = publisher.Id.ToString(CultureInfo.InvariantCulture)
			}).ToList();
			var item = new SelectListItem { Text = TextResources.AdminCompanyDetailPublisher, Value = "0" };
			publishers.Insert(0, item);
			return publishers;
		}

		/// <summary>
		/// Gets the type of the billing method.
		/// </summary>
		/// <returns></returns>
		private static List<SelectListItem> GetBillingMethodType()
		{
			return new List<SelectListItem>
			{
				new SelectListItem
				{
					Text = TextResources.AdminCompanyBillingMethodType1,
					Value = KnowhowBillingMethodType.Direct
				},
				new SelectListItem
				{
					Text = TextResources.AdminCompanyBillingMethodType2,
					Value = KnowhowBillingMethodType.Monthly
				}
			};
		}

		/// <summary>
		/// Gets the type of the metadata delivery format.
		/// </summary>
		/// <returns></returns>
		private static List<SelectListItem> GetMetadataDeliveryFormatType()
		{
			var metadataDeliveryFormat = new[] { KnowhowMetadataType.Csv, KnowhowMetadataType.Onix };
			var metadataDeliveryFormatList = new List<SelectListItem>();
			metadataDeliveryFormatList.AddRange(metadataDeliveryFormat.Select(x => new SelectListItem { Text = x.ToString(CultureInfo.InvariantCulture), Value = x.ToString(CultureInfo.InvariantCulture) }).ToList());
			return metadataDeliveryFormatList;
		}

		/// <summary>
		/// Validates the date.
		/// </summary>
		/// <param name="dateValue">The date value.</param>
		/// <returns>Return true if date is valid.</returns>
		private static bool ValidateDate(string dateValue)
		{
			return DateTime.TryParseExact(dateValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempDate);
		}

		/// <summary>
		/// Gets the message by status.
		/// </summary>
		/// <param name="status">The status.</param>
		/// <param name="message">The message.</param>
		/// <returns>Return message value and messge type.</returns>
		private MessageType GetMessageByStatus(string status, out string message)
		{
			var messageType = MessageType.Error;
			message = null;
			if (string.Equals(status, ResponseStatus.InvalidDate, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("ContractEndDate", TextResources.AdminCompanyDetailInvalidEndDateMessage);
			}
			else if (string.Equals(status, ResponseStatus.SelectAtleastOneSubSite, StringComparison.OrdinalIgnoreCase))
			{
				message = TextResources.AdminCompanyDetailSelectSubSiteMessage;
			}
			else if (string.Equals(status, ResponseStatus.HelpdeskEmailRequired, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("HelpdeskEmail", TextResources.AdminCompanyDetailHelpdeskEmailRequiredMessage);
			}
			else if (string.Equals(status, ResponseStatus.HelpdeskFeedbackTextRequired, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("FeedbackText", TextResources.AdminCompanyDetailHelpdeskFeedbackTextRequiredMessage);
			}
			else if (string.Equals(status, ResponseStatus.InvalidIpAddress, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("WhitelistedIpAddressForPublisherSubscriptionApi", TextResources.AdminCompanyDetailValidIpAddressMessage);
			}
			else if (string.Equals(status, ResponseStatus.SelfServiceEmailSuffixRequired, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("SelfServiceEmailSuffixes", TextResources.AdminCompanyDetailSelfServiceEmailSuffixRequiredMessage);
			}
			else if (string.Equals(status, ResponseStatus.InvalidDomainAddress, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("SelfServiceEmailSuffixes", TextResources.AdminCompanyDetailValidDomainAddressMessage);
			}
			else if (string.Equals(status, ResponseStatus.SendUserMailingRequired, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("SendUserMailsAfterDays", TextResources.AdminCompanyDetailSendUserMailingMessage);
			}
			else if (string.Equals(status, ResponseStatus.InvalidMaxUser, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("MaxUsers", TextResources.AdminCompanyDetailMaxUserInvalidMessage);
			}
			else if (string.Equals(status, ResponseStatus.PublisherRequired, StringComparison.OrdinalIgnoreCase))
			{
				message = TextResources.AdminCompanyDetailPublisherSelectMessage;
			}
			else if (string.Equals(status, ResponseStatus.Duplicate, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("Name", TextResources.AdminCompanyDetailNameExistMessage);
			}
			else if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("MaxUsers", TextResources.AdminCompanyDetailMaxUserLimitMessage);
			}
			else if (string.Equals(status, ResponseStatus.SelfServiceEmailSuffixExist, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("SelfServiceEmailSuffixes", TextResources.AdminCompanyDetailSelfServiceEmailSuffixExistMessage);
			}
			else if (string.Equals(status, ResponseStatus.PublisherAlreadyExist, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("Publisher", TextResources.AdminCompanyDetailPublisherAlreadyExistMessage);
			}
			else if (string.Equals(status, ResponseStatus.SapIdRequired, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("SapId", TextResources.AdminCompanyDetailSapIdRequiredMessage);
			}
			else if (string.Equals(status, ResponseStatus.AlumniTypeAlreadyExists, StringComparison.OrdinalIgnoreCase))
			{
				ModelState.AddModelError("CompanyType", TextResources.AlumniTypeAlreadyExists);
			}
			else if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
			{
				messageType = MessageType.Success;
				message = TextResources.AdminCompanyDetailSaveSuccessMessage;
			}
			return messageType;
		}

		/// <summary>
		/// Gets the sub site information for create.
		/// </summary>
		/// <returns>Returns sub-site information.</returns>
		private static List<SubSiteAccessViewModel> GetSubSiteInformationForCreate()
		{
			var siteAccessViewModel = new List<SubSiteAccessViewModel>();
			foreach (var subsites in SubSiteManager.SubSites.Where(x => x.Id > 0))
			{
				siteAccessViewModel.Add(new SubSiteAccessViewModel { SubSiteId = subsites.Id, SubSiteName = subsites.Name, IsAccess = subsites.IsDefault });
			}
			return siteAccessViewModel;
		}

		/// <summary>
		/// Validates the self service email suffix.
		/// </summary>
		/// <param name="selfServiceEmailSuffix">The self service email suffix.</param>
		/// <returns>
		/// Returns true if email suffix is valid otherwise returns false.
		/// </returns>
		private static bool ValidateSelfServiceEmailSuffix(string selfServiceEmailSuffix)
		{
			var emailSuffix = selfServiceEmailSuffix.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			return !(emailSuffix.HasItem() && Array.Exists(emailSuffix, e => e.Length > LI.Core.Database.Tables.Company.SelfServiceEmailSuffix));
		}

		/// <summary>
		/// Sets the logo detail.
		/// </summary>
		/// <param name="subSiteAccessViewModel">The sub site access view model.</param>
		/// <param name="companySubSiteAccess">The company sub site access.</param>
		/// <returns>
		/// Returns List
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S3267:Loops should be simplified with \"LINQ\" expressions", Justification = "<Pending>")]
		private static void SetLogoDetail(List<SubSiteAccessViewModel> subSiteAccessViewModel, ICollection<CompanySubSiteAccess> companySubSiteAccess)
		{
			foreach (var item in companySubSiteAccess)
			{
				if (subSiteAccessViewModel.Any())
				{
					var checkFileEmpty = subSiteAccessViewModel.Where(x => x.SubSiteId == item.SubSiteId).Select(x => x.File).FirstOrDefault();
					if (checkFileEmpty != null)
					{
						item.LogoImage = checkFileEmpty.InputStream.ToByteArray();
						item.LogoImageContentType = checkFileEmpty.ContentType;
					}
				}
			}
		}

		/// <summary>
		/// Gets the company language accesses.
		/// </summary>
		/// <param name="companyLanguageAccesses">The company language accesses.</param>
		/// <param name="isNewCompany">if set to <c>true</c> then new company.</param>
		/// <returns>Returns the company language accesses</returns>
		private IEnumerable<CompanyLanguageAccess> GetCompanyLanguageAccesses(List<CompanyLanguageAccess> companyLanguageAccesses, bool isNewCompany)
		{
			var companyLanguageAccessList = new List<CompanyLanguageAccess>();
			var languageList = LanguageService.GetAllLanguages();
			if (languageList != null)
			{
				companyLanguageAccessList.AddRange(languageList.Select(companyLanguageAccess => new CompanyLanguageAccess
				{
					LanguageId = companyLanguageAccess.LanguageId,
					Name = companyLanguageAccess.Name,
					CultureCode = companyLanguageAccess.CultureCode,
					IsAccess = (isNewCompany && companyLanguageAccess.CultureCode == CultureCode.DutchNetherlands) || (companyLanguageAccesses != null && companyLanguageAccesses.Exists(x => x.LanguageId == companyLanguageAccess.LanguageId)),
					IsDefault = (isNewCompany && companyLanguageAccess.CultureCode == CultureCode.DutchNetherlands) || (companyLanguageAccesses != null && companyLanguageAccesses.Exists(x => x.LanguageId == companyLanguageAccess.LanguageId && x.IsDefault))
				}));
			}
			return companyLanguageAccessList;
		}

		/// <summary>
		/// Validates the company language access detail.
		/// </summary>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		/// <param name="result">The result.</param>
		/// <param name="frontEndActionMessageViewModel">The front end action message view model.</param>
		private void ValidateCompanyLanguageAccessDetail(CompanyDetailViewModel companyDetailViewModel, ref ActionResult result, ref FrontEndActionMessageViewModel frontEndActionMessageViewModel)
		{
			if (!companyDetailViewModel.CompanyLanguageAccesses.Exists(item => item.IsAccess) || !companyDetailViewModel.CompanyLanguageAccesses.Exists(item => item.IsDefault))
			{
				var message = !companyDetailViewModel.CompanyLanguageAccesses.Exists(item => item.IsAccess) ? TextResources.AdminCompanyDetailSelectLanguageMessage : TextResources.AdminCompanyDetailSelectDefaultLanguageMessage;
				frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
				companyDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
				result = View("CreateEditCompany", companyDetailViewModel);
			}
		}

		/// <summary>
		/// Sets the company detail.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="companyDetailViewModel">The company detail view model.</param>
		/// <param name="companyDetail">The company detail.</param>
		private void SetCompanyDetail(int? id, CompanyDetailViewModel companyDetailViewModel, CompanyDetail companyDetail)
		{
			companyDetail.Id = id;
			companyDetail.Name = companyDetail.Name.Trim();
			companyDetail.LoggedInUserId = SessionManager.UserId;
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.ContractStartDate)) companyDetail.ContractStartDate = DateTime.ParseExact(companyDetailViewModel.ContractStartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			if (!string.IsNullOrWhiteSpace(companyDetailViewModel.ContractEndDate)) companyDetail.ContractEndDate = DateTime.ParseExact(companyDetailViewModel.ContractEndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			if (companyDetailViewModel.SelfServiceEmailSuffixes != null)
			{
				companyDetail.SelfServiceEmailSuffixes.AddRange(companyDetailViewModel.SelfServiceEmailSuffixes.ToList(",") as List<string>);
			}
			if (companyDetailViewModel.SubSiteAccessViewModel != null)
			{
				var subSiteAccesses = companyDetailViewModel.SubSiteAccessViewModel.Where(item => item.IsAccess).ToList();
				companyDetail.CompanySubSiteAccess.AddRange(Mapper.Map<ICollection<SubSiteAccessViewModel>, ICollection<CompanySubSiteAccess>>(subSiteAccesses));
				SetLogoDetail(companyDetailViewModel.SubSiteAccessViewModel, companyDetail.CompanySubSiteAccess);
			}
			ViewBag.EndStartDate = companyDetailViewModel.ContractEndDate;
			companyDetail.CompanyLanguageAccesses.AddRange(companyDetailViewModel.CompanyLanguageAccesses.Where(item => item.IsAccess).ToList());
		}

		#endregion
	}
}