using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Core.Text;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.General;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Source;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.CrabHandler;
using LI.Web.Core.Extension;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using DateFormat = LI.Core.Common.Constants.DateFormat;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;
using SearchOption = LI.Model.BusinessModel.SearchV2.SearchOption;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;
using SearchType = LI.Core.Common.Constants.SearchType;

namespace LI.Web.Controllers.Dossier
{
	/// <summary>
	/// Dossier controller class
	/// </summary>
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	public class DossiersController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The dossier management service proxy 
		/// </summary>
		private IDossierManagementServiceProxy _dossierManagementService;

		/// <summary>
		/// The newsletter service proxy
		/// </summary>
		private INewsletterServiceProxy _newsletterService;

		/// <summary>
		/// The source service proxy
		/// </summary>
		private ISourceServiceProxy _sourceServiceProxy;

		/// <summary>
		/// The website tour service proxy
		/// </summary>
		private IWebsiteTourServiceProxy _websiteTourServiceProxy;

		/// <summary>
		/// The archive
		/// </summary>
		private const string Archive = "Archive";

		/// <summary>
		/// The user preference service proxy
		/// </summary>
		private IUserPreferencesServiceProxy _userPreferenceServiceProxy;

		/// <summary>
		/// The logging service proxy
		/// </summary>
		private ILoggingServiceProxy _loggingServiceProxy;

		/// <summary>
		/// The crab request handler
		/// </summary>
		private ICrabRequestHandler _crabRequestHandler;

		/// <summary>
		/// The file uploader
		/// </summary>
		private IFileUploader _fileUploader;

		/// <summary>
		/// The citation service proxy
		/// </summary>
		private ICitationServiceProxy _citationServiceProxy;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the dossier management service.
		/// </summary>
		/// <value>
		/// The dossier management service.
		/// </value>
		public IDossierManagementServiceProxy DossierManagementService
		{
			get
			{
				return _dossierManagementService ?? (_dossierManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _dossierManagementService = value; }
		}

		/// <summary>
		/// Gets or sets the newsletter service.
		/// </summary>
		/// <value>
		/// The newsletter service.
		/// </value>
		public INewsletterServiceProxy NewsletterService
		{
			get
			{
				return _newsletterService ?? (_newsletterService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsletterServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _newsletterService = value; }
		}

		/// <summary>
		/// Gets or sets the source service.
		/// </summary>
		/// <value>
		/// The source service.
		/// </value>
		public ISourceServiceProxy SourceService
		{
			get
			{
				return _sourceServiceProxy ?? (_sourceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _sourceServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the website tour service.
		/// </summary>
		/// <value>
		/// The website tour service.
		/// </value>
		public IWebsiteTourServiceProxy WebsiteTourService
		{
			get { return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
			set { _websiteTourServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the user preferences service proxy.
		/// </summary>
		/// <value>
		/// The user preferences service proxy.
		/// </value>
		public IUserPreferencesServiceProxy UserPreferencesServiceProxy
		{
			get
			{
				return _userPreferenceServiceProxy ?? (_userPreferenceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _userPreferenceServiceProxy = value; }
		}

		/// <summary>
		/// Gets or sets the logging service.
		/// </summary>
		/// <value>
		/// The logging service.
		/// </value>
		public ILoggingServiceProxy LoggingService
		{
			get
			{
				return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _loggingServiceProxy = value; }
		}


		/// <summary>
		/// Gets or sets the crab request handler.
		/// </summary>
		/// <value>
		/// The crab request handler.
		/// </value>
		public ICrabRequestHandler CrabRequestHandler
		{
			get { return _crabRequestHandler ?? (_crabRequestHandler = ObjectFactory.Container.GetInstance<ICrabRequestHandler>()); }
			set { _crabRequestHandler = value; }
		}

		/// <summary>
		/// Gets or sets the file uploader.
		/// </summary>
		/// <value>
		/// The file uploader.
		/// </value>
		public IFileUploader FileUploader
		{
			get { return _fileUploader ?? (_fileUploader = ObjectFactory.Container.GetInstance<IFileUploader>()); }
			set { _fileUploader = value; }
		}

		/// <summary>
		/// Gets or sets the citation service.
		/// </summary>
		/// <value>
		/// The citation service.
		/// </value>
		public ICitationServiceProxy CitationService
		{
			get
			{
				return _citationServiceProxy ?? (_citationServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICitationServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _citationServiceProxy = value; }
		}

		#endregion

		#region Action

		/// <summary>
		/// Default method for dossier list page
		/// </summary>
		/// <param name="nps">The NPS.</param>
		/// <param name="usageType">Type of the NPS usage.</param>
		/// <param name="storeNps">The store NPS.</param>
		/// <param name="citationId">The citation identifier.</param>
		/// <returns>
		/// Dossier list page
		/// </returns>
		public ActionResult Index(bool? nps, string usageType, bool? storeNps, string citationId)
		{
			var model = new DossiersViewModel
			{
				SortBy = SessionManager.DossierSortingPreference,
				CitationId = citationId
			};
			CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
			IsAutoTriggerTour(model);
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
			{
				model.IsTriggeredManually = nps ?? false;
				model.NpsUsageType = CommonFunction.GetNpsUsageTypeSanitized(usageType);
				model.IsNpsStored = storeNps ?? false;
			}
			return View(model);
		}

		/// <summary>
		/// Action method to serve public dossier list page.
		/// </summary>
		/// <returns>Returns public dossier list.</returns>
		[ActionName("public")]
		public ActionResult PublicDossiers()
		{
			var model = new DossiersViewModel { IsPublicDossierRequest = true };
			return View("Index", model);
		}

		/// <summary>
		/// Search and load dossier list records
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>
		/// Returns Json result of dossier list 
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult SearchDossier(DossierListRequestViewModel model)
		{
			if (!string.IsNullOrWhiteSpace(model.SortBy) && !string.Equals(model.SortBy, SessionManager.DossierSortingPreference, StringComparison.OrdinalIgnoreCase))
			{
				SaveSortingPreference(model.SortBy);
			}
			var request = new DossierListRequest
			{
				UserId = SessionManager.UserId ?? 0,
				CompanyId = SessionManager.CompanyId ?? 0,
				PageNo = model.PageNo,
				PageSize = model.PageSize,
				SearchText = model.SearchText,
				SortBy = model.SortBy,
				ParentNewsletterId = model.ParentNewsletterId
			};
			if (model.NavigationFilters != null && model.NavigationFilters.Count > 0)
			{
				request.TypeId = GetDossierNavigationItem(model.NavigationFilters, TextResources.Type).Select(x => x.Id).FirstOrDefault();
				request.TagId = GetDossierNavigationItem(model.NavigationFilters, TextResources.DossierListTag).Select(x => x.Id).FirstOrDefault();
				request.OwnerId = GetDossierNavigationItem(model.NavigationFilters, TextResources.DossierListOwner).Select(x => x.Id).FirstOrDefault();
				request.SharingType = GetDossierNavigationItem(model.NavigationFilters, TextResources.Share).Select(x => x.FilterText).FirstOrDefault();
				request.DossierType = GetDossierNavigationItem(model.NavigationFilters, TextResources.DossierListDossierType).Select(x => x.FilterText).FirstOrDefault();
			}
			var response = DossierManagementService.GetDossierList(request);
			UpdatePublicDossierName(response.DossierItems);
			var navigationItems = GetDossierNavigation(response.DossierNavigation);
			response.DossierNavigation.Clear();
			response.DossierNavigation.AddRange(navigationItems);
			return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the dossier preview.
		/// </summary>
		/// <param name="selectedDossierId">The selected dossier identifier.</param>
		/// <param name="hash">The hash.</param>
		/// <returns>
		/// Returns Json result of dossier preview response
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult GetDossierPreview(long selectedDossierId, string hash)
		{
			if (DataValidator.IsValid(selectedDossierId.ToString(CultureInfo.InvariantCulture), hash))
			{
				var request = new DossierPreviewRequest
				{
					UserId = SessionManager.UserId ?? 0,
					CompanyId = SessionManager.CompanyId ?? 0,
					DossierId = selectedDossierId
				};
				var dosPreview = DossierManagementService.GetDossierPreview(request);
				if (string.Equals(dosPreview.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
				{
					return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
				}

				LogDossierPreviewButtonClick(selectedDossierId);
				return Json(GetDossierPreviewParameter(dosPreview));
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Gets the dossier preview parameter.
		/// </summary>
		/// <param name="dossierPreview">The dossier preview.</param>
		/// <returns>
		/// Returns Object
		/// </returns>
		[NonAction]
		public static object GetDossierPreviewParameter(DossierPreviewResponse dossierPreview)
		{
			var isShowChangeFeatures = false;
			var showDelete = true;

			var remarks = StringHelper.CheckMaxLengthAndApplyFormatText(dossierPreview.Remarks, ConfigurationParameter.MaxDossOverviewRemarksLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
			var sharingText = GetSharingText(dossierPreview);
			var ownerLabel = " (" + TextResources.DossierListOwner + ")";
			var sharedUsers = GetSharedUsers(dossierPreview);
			var isShowShare = false;
			var userId = SessionManager.UserId ?? 0;
			if (userId == dossierPreview.DossierUserId && !dossierPreview.ParentNewsletterId.HasValue)
			{
				isShowChangeFeatures = true;
				isShowShare = true;
			}
			else
			{
				if ((!string.IsNullOrWhiteSpace(dossierPreview.ToMeSharedAsUser) && dossierPreview.ToMeSharedAsUser.ToUpper(CultureInfo.InvariantCulture).IsEqualWithoutCase(SharingAccessType.Write)) || (!string.IsNullOrWhiteSpace(dossierPreview.ToMeSharedAsDepartment) && dossierPreview.ToMeSharedAsDepartment.ToUpper(CultureInfo.InvariantCulture).IsEqualWithoutCase(SharingAccessType.Write) && !dossierPreview.ParentNewsletterId.HasValue))
				{
					isShowChangeFeatures = true;
				}
			}

			var isShowPdf = true;
			var isShowXml = SessionManager.UserRoles != null && (SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) || SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator));
			if (dossierPreview.ShowPublicDossierLink || (dossierPreview.ParentNewsletterId.HasValue && dossierPreview.ParentNewsletterId.Value > 0))
			{
				isShowPdf = false;
				isShowXml = false;
				isShowChangeFeatures = false;
				showDelete = false;
			}
			var copyLinkUrl = WebsiteUrlManager.WebsiteBaseAddress + "Dossiers/";
			return new
			{
				Remarks = remarks.Item1,
				dossierPreview.ShowTagLink,
				ShowShare = isShowShare,
				ShowChangeFeatures = isShowChangeFeatures,
				ShowPdf = isShowPdf,
				ShowXml = isShowXml,
				SharedUsers = sharedUsers,
				Sharing = sharingText,
				Owner = dossierPreview.Owner + ownerLabel,
				dossierPreview.ShowPublicDossierLink,
				DossierPermalinkUrl = copyLinkUrl,
				ShowDelete = showDelete,
				dossierPreview.ShowChangeOwner,
				dossierPreview.IsExternalCompanySharing,
				dossierPreview.IsExternalDossier,
				ShowAddToHomePage = !dossierPreview.ParentNewsletterId.HasValue,
				dossierPreview.ArchiveOwner,
				dossierPreview.LastChangeDate,
				dossierPreview.LastNewsletterSentDate
			};
		}

		/// <summary>
		/// Gets the dossier option.
		/// </summary>
		/// <param name="dossierOptionViewModel">The dossier option view model.</param>
		/// <returns> Returns Json Object</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public ActionResult GetDossierOption(DossierOptionViewModel dossierOptionViewModel)
		{
			ActionResult dossierOptionResult;
			if (dossierOptionViewModel != null && dossierOptionViewModel.DossierIds.Count > 0)
			{
				var dossierOptionRequest = Mapper.Map<DossierOptionViewModel, DossierOptionRequest>(dossierOptionViewModel);
				dossierOptionRequest.CompanyId = SessionManager.CompanyId ?? 0;
				dossierOptionRequest.UserId = SessionManager.UserId ?? 0;
				var dossierPreview = DossierManagementService.GetDossierOption(dossierOptionRequest);
				dossierOptionResult = dossierPreview != null ? Json(new { dossierPreview }, ContentType.ApplicationJson, Encoding.UTF8) : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
			}
			else
			{
				dossierOptionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return dossierOptionResult;
		}

		/// <summary>
		/// action method to Move dossier to my dossier.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="hash">The hash.</param>
		/// <returns>
		/// Returns Action messages respectively
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult MoveToMyDossier(long dossierId, string hash)
		{
			ActionResult dossierActionResult = null;
			if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
			{
				var request = new UpdateShareDossier
				{
					UserId = SessionManager.UserId ?? 0,
					DossierId = dossierId
				};
				var status = DossierManagementService.UpdateShareDossier(request);
				if (string.Equals(status, ResponseStatus.Success, StringComparison.Ordinal))
				{
					dossierActionResult = Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return dossierActionResult ?? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// open the edit dossier light box.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="hash">The hash.</param>
		/// <returns>
		/// edit dossier partial view
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadEditDossier(long dossierId, string hash)
		{
			ActionResult dossierActionResult;
			if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
			{
				if (SessionManager.UserId.HasValue)
				{
					var response = DossierManagementService.GetDossierForUpdate((int)SessionManager.UserId, dossierId);
					var editDossierViewModel = new EditDossierViewModel
					{
						DossierId = dossierId,
						Name = response.Name,
						Remarks = response.Remarks,
						Hash = DataValidator.GetHash(dossierId.ToString(CultureInfo.InvariantCulture)),
						OwnerId = response.OwnerId,
						DossierType = response.DossierType
					};
					dossierActionResult = PartialView(PartialViewPath.EditDossier, editDossierViewModel);
				}
				else
				{
					dossierActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			else
			{
				dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return dossierActionResult;
		}

		/// <summary>
		/// Save changes the edit dossier.
		/// </summary>
		/// <param name="editDossierViewModel">The edit dossier view model.</param>
		/// Returns Action messages respectively
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveEditDossier(EditDossierViewModel editDossierViewModel)
		{
			ActionResult dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			if (ModelState.IsValid && DataValidator.IsValid(editDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), editDossierViewModel.Hash))
			{
				var requestData = new ChangeDossierRequest
				{
					UserId = SessionManager.UserId ?? 0,
					DossierId = editDossierViewModel.DossierId,
					Name = editDossierViewModel.Name,
					Remarks = editDossierViewModel.Remarks,
					OwnerId = editDossierViewModel.OwnerId
				};
				var status = DossierManagementService.UpdateDossier(requestData);
				if (string.Equals(status, ResponseStatus.Success, StringComparison.Ordinal))
				{
					editDossierViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
					{
						MessageType = MessageType.Success,
						Message = TextResources.EditDossierDossierUpdated
					};
					dossierActionResult = Json(LightBoxResult.GetResult(true, false, false, editDossierViewModel), ContentType.ApplicationJson, Encoding.UTF8);
				}
				else if (string.Equals(status, ResponseStatus.NotFound, StringComparison.Ordinal))
				{
					editDossierViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
					{
						MessageType = MessageType.Error,
						Message = TextResources.EditDossierNotFound
					};
					dossierActionResult = Json(LightBoxResult.GetResult(false, false, false, editDossierViewModel), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return dossierActionResult;
		}

		/// <summary>
		/// open the tag dossier light box.
		/// </summary>
		/// <param name="tagDossierViewModel">The tag dossier view model.</param>
		/// <returns>tag dossier partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadTagDossier(TagDossierViewModel tagDossierViewModel)
		{
			ActionResult dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			if (DataValidator.IsValid(tagDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), tagDossierViewModel.Hash) && SessionManager.UserId.HasValue)
			{
				var response = DossierManagementService.GetDossierTagDetails(tagDossierViewModel.DossierId, SessionManager.UserId.Value);
				if (response.Tags != null)
				{
					tagDossierViewModel.TagItemsViewModels = response.Tags.Select(x => new SelectionItemsViewModel { Id = x.Id, Name = x.Name, IsSelected = x.IsSelected.HasValue && x.IsSelected.Value }).OrderByDescending(x => x.IsSelected).ThenBy(x => x.Name);
				}
				tagDossierViewModel.DossierName = response.Name;
				dossierActionResult = PartialView(PartialViewPath.TagDossier, tagDossierViewModel);
			}
			return dossierActionResult;
		}

		/// <summary>
		/// Save changes for the tag dossier.
		/// </summary>
		/// <param name="tagDossierViewModel">The tag dossier view model.</param>
		/// Returns Action messages respectively
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveTagDossier(TagDossierViewModel tagDossierViewModel)
		{
			ActionResult dossierActionResult;
			if (ModelState.IsValid && DataValidator.IsValid(tagDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), tagDossierViewModel.Hash))
			{
				List<string> newtagList = null;
				dossierActionResult = CheckValidTagAction(tagDossierViewModel, ref newtagList);
				if (dossierActionResult == null)
				{
					if (SessionManager.UserId.HasValue)
					{
						var dossierTagRequest = new DossierTagRequest
						{
							UserId = SessionManager.UserId.Value,
							DossierId = tagDossierViewModel.DossierId,
							SelectedTags = tagDossierViewModel.SelectedTagsItem ?? new List<int>(),
							Tags = newtagList ?? new List<string>()
						};
						var status = DossierManagementService.SaveDossierTagRequest(dossierTagRequest);
						if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
						{
							dossierActionResult = Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
						}
						else if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase))
						{
							dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
						}
					}
					else
					{
						dossierActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
					}
				}
			}
			else
			{
				dossierActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return dossierActionResult;
		}

		/// <summary>
		/// open change dossier owner light box.
		/// </summary>
		/// <param name="dossierIds">The dossier ids.</param>
		/// <returns>change dossier owner partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadChangeDossierOwner(ICollection<long> dossierIds)
		{
			if (!string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				var changeDossierOwnerViewModel = new ChangeDossierOwnerViewModel { DossierOwnerResponses = new List<DossierOwnerResponse>() };
				if (dossierIds != null && SessionManager.UserId.HasValue)
				{
					var requestData = new DossierOwnerRequest
					{
						UserId = SessionManager.UserId.Value
					};
					requestData.DossierIds.AddRange(dossierIds);
					changeDossierOwnerViewModel.DossierOwnerResponses = DossierManagementService.GetDossierOwnerInformation(requestData);
				}
				return PartialView(PartialViewPath.ChangeDossierOwner, changeDossierOwnerViewModel);
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Save changes for the change dossier owner.
		/// </summary>
		/// <param name="dossierOwners">The dossier owners.</param>
		/// Returns Action messages respectively
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveChangeDossierOwner(ICollection<DossierOwner> dossierOwners)
		{
			ActionResult dossierOwnerActionResult;
			if (!string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				if (SessionManager.UserId.HasValue && dossierOwners.Any(x => x.NewOwnerId > 0))
				{
					var requestData = new ChangeDossierOwnerRequest
					{
						UserId = SessionManager.UserId.Value
					};
					foreach (var item in dossierOwners.Where(item => item.NewOwnerId > 0))
					{
						requestData.DossierOwners.Add(item);
					}
					var response = DossierManagementService.ChangeDossierOwner(requestData);
					dossierOwnerActionResult = !string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
						? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
						: (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
				}
				else
				{
					dossierOwnerActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.ChangeOwnerSelectOwnerForAtleastOneDossier), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			else
			{
				dossierOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return dossierOwnerActionResult;
		}

		/// <summary>
		/// open copy document information light box.
		/// </summary>
		/// <param name="documentInfo">The document information.</param>
		/// <returns>copy document information partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult DossierCopyDocumentInfo(string documentInfo)
		{
			var model = new CopyDocumentInfoViewModel
			{
				DocumentInfo = documentInfo
			};
			return PartialView(PartialViewPath.DossierCopyDocumentInfo, model);
		}

		/// <summary>
		/// Save changes for save document in dossier.
		/// </summary>
		/// <param name="model">The model .</param>
		/// <returns> save document in dossier partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult SaveDocumentInDossier(SaveDocumentInDossierViewModel model)
		{
			ModelState.Clear();
			if (model != null)
			{
				var userId = SessionManager.UserId ?? 0;
				var isOnlyNoteMove = model.DossierDocuments != null && model.DossierDocuments.TrueForAll(item => string.Equals(item.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase));
				model.ExistingDossiersSummary = DossierManagementService.GetExistingDossiersSummary(userId, model.CurrentlyOpenedDossierId, isOnlyNoteMove);
			}
			return PartialView(PartialViewPath.SaveDocumentInDossier, model);
		}

		/// <summary>
		/// method to Save documents.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>
		/// Returns Action messages respectively
		/// </returns>
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveDocument(SaveDocumentInDossierViewModel model)
		{
			if (IsValidSaveDocument(model))
			{
				model.UserId = SessionManager.UserId ?? 0;
				model.CompanyId = SessionManager.CompanyId ?? 0;
				model.CompanyName = SessionManager.CompanyName;
				model.UserEmail = SessionManager.UserEmailAddress;
				var saveDocumentInDossierRequestDetail = Mapper.Map<SaveDocumentInDossierViewModel, SaveDocumentInDossierRequest>(model);
				if (saveDocumentInDossierRequestDetail != null && saveDocumentInDossierRequestDetail.DossierDocuments.HasItem())
				{
					saveDocumentInDossierRequestDetail.DossierDocuments = FillSourceDocumentId(saveDocumentInDossierRequestDetail.DossierDocuments);
				}
				var returnValue = DossierManagementService.SaveDocumentsInDossier(saveDocumentInDossierRequestDetail);
				model.DossierId = returnValue.DossierId;
				var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
				var response = false;
				var hasValidResponse = !string.Equals(returnValue.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase);
				switch (returnValue.Status)
				{
					case ResponseStatus.MaxDocumentsReached:
						frontEndActionMessageViewModel.MessageType = MessageType.Error;
						frontEndActionMessageViewModel.Message = DossierResourceManager.GetMaxDossierMainDisplayText(model.DossierType);
						break;
					case ResponseStatus.DuplicateDocumentNotAllowed:
						frontEndActionMessageViewModel.MessageType = MessageType.Error;
						frontEndActionMessageViewModel.Message = DossierResourceManager.SaveDocumentInDossierDuplicateDossierDocMain(model.DossierType, model.DossierName);
						break;
					case ResponseStatus.MaxDossiersReached:
						frontEndActionMessageViewModel.MessageType = MessageType.Error;
						frontEndActionMessageViewModel.Message = TextResources.DossiersMaximumLimitReachedMessage;
						break;
					case ResponseStatus.DuplicateDocumentAllowed:
						frontEndActionMessageViewModel.MessageType = MessageType.Success;
						frontEndActionMessageViewModel.Message = DossierResourceManager.GetDossierCollectionDisplayTextForDuplicateDocumentAllowed(model.DossierType, model.DossierName);
						response = true;
						break;
					case ResponseStatus.Success:
						frontEndActionMessageViewModel.MessageType = MessageType.Success;
						frontEndActionMessageViewModel.Message = DossierResourceManager.GetDossierCollectionDisplayTextForSuccess(model.DossierType, model.DossierName);
						response = true;
						break;
					case ResponseStatus.DocumentExistButNoteAttached:
						frontEndActionMessageViewModel.MessageType = MessageType.Success;
						frontEndActionMessageViewModel.Message = ResponseStatus.DocumentExistButNoteAttached;
						response = true;
						break;
					case ResponseStatus.Invalid:
						frontEndActionMessageViewModel.MessageType = MessageType.Error;
						frontEndActionMessageViewModel.Message = TextResources.SaveDocumentInDossierOneOrMoreSourcesNotSaved;
						break;
				}
				if (hasValidResponse)
				{
					model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
					return Json(LightBoxResult.GetResult(response, true, false, model), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// open  get  existing dossier list light box.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>existing dossier partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult GetExistingDossiers(SaveDocumentInDossierViewModel model)
		{
			ModelState.Clear();
			var userId = SessionManager.UserId ?? 0;
			var isCollection = false;
			var isOnlyNoteMove = false;
			var documentType = new List<string> { DossierDocumentType.Source, DossierDocumentType.Catalog };
			if (model.DossierDocuments != null && model.DossierDocuments.Exists(item => documentType.ContainsWithoutCase(item.DocumentType)) && string.Equals(model.DossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase))
			{
				isCollection = true;
			}
			if (model.DossierDocuments != null && model.DossierDocuments.TrueForAll(item => string.Equals(item.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)))
			{
				isOnlyNoteMove = true;
			}
			model.ExistingDossiers = DossierManagementService.GetExistingDossiersList(userId, model.CurrentlyOpenedDossierId, isCollection, isOnlyNoteMove);
			return PartialView(PartialViewPath.SaveDocumentInExistingDossier, model);
		}

		/// <summary>
		/// open create new dossier light box.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>
		///create new dossier partial view
		/// </returns>
		[ValidateHttpAntiForgeryToken]
		public ActionResult CreateNewDossier(SaveDocumentInDossierViewModel model)
		{
			ModelState.Clear();
			if (model != null && model.DocumentId == null && model.DossierDocuments == null)
			{
				model.IsEmptyDossier = true;
			}
			return PartialView(PartialViewPath.SaveDocumentInNewDossier, model);
		}

		/// <summary>
		/// method to save new dossier data
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>
		/// Returns Action messages respectively
		/// </returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult CreateNewDossierPost(SaveDocumentInDossierViewModel model)
		{
			if (IsValidCreateDossier(model))
			{
				model.UserId = SessionManager.UserId ?? 0;
				var saveDocumentRequestDetail = Mapper.Map<SaveDocumentInDossierViewModel, DossierRequest>(model);
				var returnValue = DossierManagementService.CreateNewDossier(saveDocumentRequestDetail);
				if (returnValue != null)
				{
					var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
					var response = false;
					switch (returnValue.Status)
					{
						case ResponseStatus.MaxDocumentsReached:
							frontEndActionMessageViewModel.MessageType = MessageType.Error;
							frontEndActionMessageViewModel.Message = DossierResourceManager.GetMaxDossierMainDisplayText(model.DossierType);
							break;
						case ResponseStatus.MaxDossiersReached:
							frontEndActionMessageViewModel.MessageType = MessageType.Error;
							frontEndActionMessageViewModel.Message = TextResources.DossiersMaximumLimitReachedMessage;
							break;
						case ResponseStatus.Success:
							frontEndActionMessageViewModel.MessageType = MessageType.Success;
							frontEndActionMessageViewModel.Message = string.Format(CultureInfo.InvariantCulture, TextResources.SaveEmptyDossierDossierAdded, DossierResourceManager.GetDossierCollectionDisplayText(model.DossierType));
							response = true;
							break;
					}
					model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
					model.DossierId = returnValue.DossierId;
					model.Hash = DataValidator.GetHash(returnValue.DossierId.ToString(CultureInfo.InvariantCulture));
					return Json(LightBoxResult.GetResult(response, true, false, model), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// open  delete dossier light box.
		/// </summary>
		/// <param name="deleteDossierModel">The delete dossier model.</param>
		/// <returns> delete dossier partial view</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadDeleteDossier(DeleteDossierViewModel deleteDossierModel)
		{
			var requestData = new DeleteDossierRequest
			{
				UserId = SessionManager.UserId ?? 0
			};
			requestData.SelectedDossiers.AddRange(deleteDossierModel.SelectedDossiers);
			var deleteOptions = DossierManagementService.GetDossierDeleteOptions(requestData);
			var dossierData = DossierManagementService.GetSharingInformation(deleteDossierModel.SelectedDossiers.First().DossierId, SessionManager.UserId ?? 0);
			if (deleteDossierModel.SelectedDossiers.Count > 1)
			{
				deleteDossierModel.Message = TextResources.DeleteDossierConfirmationMessageForMultipleSelection;
				return PartialView(PartialViewPath.DeleteDossier, deleteDossierModel);
			}
			var dossierMessage = (dossierData.SharingType == SharingTypes.Private) ? TextResources.DeleteDossierConfirmationMessageForOwnerPrivate : TextResources.DeleteDossierConfirmationMessageForOwnerShared;
			deleteDossierModel.Message = (dossierData.UserId != SessionManager.UserId) ? TextResources.DeleteDossierConfirmationMessageForSharedUser : dossierMessage;
			if (deleteOptions != null && deleteOptions.PrivateNoteDossierIds != null && deleteOptions.PrivateNoteDossierIds.Count > 0)
			{
				deleteDossierModel.PrivateNoteDossiers = new Dictionary<long, string>();
				var dossierWithPrivateNote = deleteDossierModel.SelectedDossiers.Where(item => deleteOptions.PrivateNoteDossierIds.Contains(item.DossierId)).Select(item => item).ToList();
				foreach (var selectedItem in dossierWithPrivateNote)
				{
					deleteDossierModel.PrivateNoteDossiers.Add(selectedItem.DossierId, selectedItem.DossierName);
				}
			}
			return PartialView(PartialViewPath.DeleteDossier, deleteDossierModel);
		}

		/// <summary>
		/// Delete dossier.
		/// </summary>
		/// <param name="deleteDossierModel">The delete dossier model.</param>
		/// <returns> Returns Action messages respectively</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteDossier(DeleteDossierViewModel deleteDossierModel)
		{
			ActionResult dossierActionResult;
			var requestData = new DeleteDossierRequest
			{
				UserId = SessionManager.UserId ?? 0,
				IsSendNotificationEmailToSharedUsers = deleteDossierModel.IsSendNotificationEmailToSharedUsers
			};
			requestData.SelectedDossiers.AddRange(deleteDossierModel.SelectedDossiers);
			var status = DossierManagementService.DeleteDossier(requestData);
			dossierActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
				? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
				: (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			return dossierActionResult;
		}

		/// <summary>
		/// Loads the share dossier access lightbox.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="isSharingChanged">if set to <c>true</c> [is sharing changed].</param>
		/// <param name="hash">The hash.</param>
		/// <returns>
		/// Returns share dossier access partial view
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadShareDossierAccess(long? dossierId, bool isSharingChanged, string hash)
		{
			if (dossierId.HasValue && DataValidator.IsValid(dossierId.Value.ToString(CultureInfo.InvariantCulture), hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				var sharedDossierResponseDetails = DossierManagementService.GetSharedDossierDetails(dossierId.Value, SessionManager.CompanyId ?? 0);
				if (sharedDossierResponseDetails != null)
				{
					var shareDossierAccessViewModel = new ShareDossierAccessViewModel
					{
						DossierId = dossierId.Value,
						Hash = hash,
						DossierName = sharedDossierResponseDetails.DossierName,
						SharingType = sharedDossierResponseDetails.SharingType,
						CompanyAccessType = sharedDossierResponseDetails.CompanyAccessType,
						IsPublicDossier = sharedDossierResponseDetails.IsShowOnPublicDossier,
						IsUniversity = sharedDossierResponseDetails.IsUniversity,
						IsGovernmentCompany = sharedDossierResponseDetails.IsGovernmentCompany,
						IsSendNotificationEmailToUser = sharedDossierResponseDetails.SendEmail,
						ShowPartialSaveMessage = isSharingChanged,
						IsEmailVerified = !CommonFunction.IsNonVerifiedEmailAddress,
						DossierType = sharedDossierResponseDetails.DossierType
					};
					if (sharedDossierResponseDetails.SharingList.HasItem())
					{
						shareDossierAccessViewModel.SharingList = Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(sharedDossierResponseDetails.SharingList.ToList());
					}
					if (sharedDossierResponseDetails.IsUniversity || sharedDossierResponseDetails.IsGovernmentCompany)
					{
						shareDossierAccessViewModel.IsSendNotificationEmailToUser = false;
					}
					shareDossierAccessViewModel.AllowExternalSharing = sharedDossierResponseDetails.AllowExternalSharing;
					shareDossierAccessViewModel.IsExternalCompanySharing = sharedDossierResponseDetails.IsExternalCompanySharing;
					return PartialView(PartialViewPath.ShareDossierAccess, shareDossierAccessViewModel);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Loads the newsletter distribution list.
		/// </summary>
		/// <param name="newsletterId">The newsletter identifier.</param>
		/// <param name="hash">The hash.</param>
		/// <returns>
		/// Returns newsletter distribution list partial view
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadNewsletterDistributionList(long? newsletterId, string hash)
		{
			if (newsletterId.HasValue && DataValidator.IsValid(newsletterId.Value.ToString(CultureInfo.InvariantCulture), hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				var newsletterDistributionDetails = NewsletterService.GetNewsletterDistributionDetails(newsletterId.Value);
				if (newsletterDistributionDetails != null)
				{
					var newsletterRecipientViewModel = new NewsletterRecipientViewModel
					{
						NewsletterId = newsletterId.Value,
						Hash = hash,
						NewsletterName = newsletterDistributionDetails.NewsletterName,
						DistributionType = newsletterDistributionDetails.NewsletterDistributionListType,
						SubscribeFrom = newsletterDistributionDetails.SubscribeFrom.HasValue ? newsletterDistributionDetails.SubscribeFrom.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : string.Empty,
						SubscribeFromLabel = newsletterDistributionDetails.SubscribeFrom.HasValue ? CultureManager.GetShortDate(newsletterDistributionDetails.SubscribeFrom.Value) : string.Empty,
						SubscriptionType = newsletterDistributionDetails.SubscriptionType,
						IsEditMode = !string.IsNullOrWhiteSpace(newsletterDistributionDetails.SubscriptionType),
						IsPrivateNoteExist = newsletterDistributionDetails.IsPrivateNoteExist,
						ParentNewsletterId = newsletterDistributionDetails.ParentNewsletterId,
						LastNewsletterSentOn = newsletterDistributionDetails.LastNewsletterSentOn,
						UseBccToSendNewsletter = newsletterDistributionDetails.UseBccToSendNewsletter,
						IsAllowDeletionAfterNewsletterSent = newsletterDistributionDetails.IsAllowDeletionAfterNewsletterSent
					};
					newsletterRecipientViewModel.PublicPendingNotesTitle.AddRange(newsletterDistributionDetails.PublicPendingNotesTitle);
					if (newsletterRecipientViewModel.IsEditMode)
					{
						newsletterRecipientViewModel.PreviousSubscribeDate = newsletterRecipientViewModel.SubscribeFrom;
					}
					if (newsletterDistributionDetails.UserDistribution.HasItem())
					{
						newsletterRecipientViewModel.UserDistribution = Mapper.Map<ICollection<UserSharingData>, ICollection<UserSharingDataViewModel>>(newsletterDistributionDetails.UserDistribution);
					}
					if (newsletterDistributionDetails.ExternalRecipients.HasItem())
					{
						newsletterRecipientViewModel.Recipients = newsletterDistributionDetails.ExternalRecipients;
					}
					newsletterRecipientViewModel.IsReadOnlyMode = SessionManager.CompanyId.HasValue && SessionManager.CompanyId.Value > 0 && SessionManager.CompanyId != newsletterDistributionDetails.NewsletterOwnerCompanyId;
					return PartialView(PartialViewPath.NewsletterDistribution, newsletterRecipientViewModel);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Saves the newsletter recipient access.
		/// </summary>
		/// <param name="newsletterRecipientViewModel">The newsletterRecipientViewModel view model.</param>
		/// <returns>
		/// Returns Action result
		/// </returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveNewsletterRecipientAccess(NewsletterRecipientViewModel newsletterRecipientViewModel)
		{
			if (newsletterRecipientViewModel != null && newsletterRecipientViewModel.NewsletterId > 0 && ModelState.IsValid && DataValidator.IsValid(newsletterRecipientViewModel.NewsletterId.ToString(CultureInfo.InvariantCulture), newsletterRecipientViewModel.Hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				var message = ValidateSaveNewsletterReceiptViewModel(newsletterRecipientViewModel);
				if (!string.Equals(message, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					return Json(LightBoxResult.GetResult(false, false, false, message), ContentType.ApplicationJson, Encoding.UTF8);
				}
				var newsletterDistributionRequest = GetNewsletterDistributionRequest(newsletterRecipientViewModel);
				var status = NewsletterService.SaveNewsletterDistribution(newsletterDistributionRequest);
				if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					return Json(LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8);
				}
				if (string.Equals(status, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.AddRecipientSomeEmailAreInvalid), ContentType.ApplicationJson, Encoding.UTF8);
				}
				if (string.Equals(status, ResponseStatus.EmailNotExist, StringComparison.OrdinalIgnoreCase))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.SharingNewsletterDistributionEmailNotExistMessage), ContentType.ApplicationJson, Encoding.UTF8);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Saves the share dossier access.
		/// </summary>
		/// <param name="shareDossierAccessViewModel">The share dossier access view model.</param>
		/// <returns>
		/// Returns Action result
		/// </returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveShareDossierAccess(ShareDossierAccessViewModel shareDossierAccessViewModel)
		{
			var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
			if (shareDossierAccessViewModel != null && shareDossierAccessViewModel.DossierId > 0 && ModelState.IsValid && DataValidator.IsValid(shareDossierAccessViewModel.DossierId.ToString(CultureInfo.InvariantCulture), shareDossierAccessViewModel.Hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				var sharedDossierRequest = new SharedDossierRequest
				{
					DossierId = shareDossierAccessViewModel.DossierId,
					CompanyId = SessionManager.CompanyId ?? 0,
					Email = SessionManager.UserEmailAddress,
					UserId = SessionManager.UserId ?? 0,
					UserName = SessionManager.UserFullName,
					EmailTemplateData = new EmailTemplate
					{
						GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
					},
					SendEmail = shareDossierAccessViewModel.IsSendNotificationEmailToUser,
					DossierType = shareDossierAccessViewModel.DossierType
				};
				if (!shareDossierAccessViewModel.IsEmailVerified || (shareDossierAccessViewModel.SharingType == SharingTypes.Company && (shareDossierAccessViewModel.IsUniversity || shareDossierAccessViewModel.IsGovernmentCompany)))
				{
					sharedDossierRequest.SendEmail = false;
				}
				if (shareDossierAccessViewModel.SharingType == SharingTypes.Company)
				{
					sharedDossierRequest.SharingType = SharingTypes.Company;
					sharedDossierRequest.CompanyAccessType = shareDossierAccessViewModel.CompanyAccessType;
				}
				else if (shareDossierAccessViewModel.SharingType == SharingTypes.Group && (shareDossierAccessViewModel.SharingList.HasItem() || shareDossierAccessViewModel.IsPublicDossier))
				{
					sharedDossierRequest.SharingType = SharingTypes.Group;
					sharedDossierRequest.IsShowOnPublicDossier = shareDossierAccessViewModel.IsPublicDossier;
				}
				else
				{
					sharedDossierRequest.SharingType = SharingTypes.Private;
					sharedDossierRequest.IsShowOnPublicDossier = false;
				}
				if (shareDossierAccessViewModel.IsExternalCompanySharing.HasValue && shareDossierAccessViewModel.IsExternalCompanySharing.Value && shareDossierAccessViewModel.SharingList.HasItem())
				{
					if (!IsValidEmail(shareDossierAccessViewModel.SharingList))
					{
						shareDossierAccessViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
						frontEndActionMessageViewModel.MessageType = MessageType.Error;
						frontEndActionMessageViewModel.Message = TextResources.InvalidEmail;
						return Json(LightBoxResult.GetResult(false, false, false, shareDossierAccessViewModel), ContentType.ApplicationJson, Encoding.UTF8);
					}
					sharedDossierRequest.IsExternalCompanySharing = shareDossierAccessViewModel.IsExternalCompanySharing.Value;
				}
				if (shareDossierAccessViewModel.SharingList.HasItem())
				{
					sharedDossierRequest.SharingList = Mapper.Map<List<UserSharingDataViewModel>, List<UserSharingData>>(shareDossierAccessViewModel.SharingList);
				}
				var response = DossierManagementService.SaveSharedDossierRequest(sharedDossierRequest);

				return ShareDossierResponse(response, shareDossierAccessViewModel);
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Saves the changes for send newsletter.
		/// </summary>
		/// <param name="newsletterRecipientViewModel">The newsletter recipient view model.</param>
		/// <returns>Returns json result with status.</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult SaveSendNewsletter(NewsletterRecipientViewModel newsletterRecipientViewModel)
		{
			if (newsletterRecipientViewModel == null || newsletterRecipientViewModel.NewsletterId <= 0 || !DataValidator.IsValid(newsletterRecipientViewModel.NewsletterId.ToString(CultureInfo.InvariantCulture), newsletterRecipientViewModel.Hash) || string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
			{
				return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			var message = ValidateSaveNewsletterReceiptViewModel(newsletterRecipientViewModel);
			if (!string.Equals(message, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
			{
				return Json(LightBoxResult.GetResult(false, false, false, message), ContentType.ApplicationJson, Encoding.UTF8);
			}
			var requestData = new SendNewsletterRequest
			{
				IsPreview = newsletterRecipientViewModel.IsPreview,
				EmailTemplateData = new EmailTemplate
				{
					GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
				},
				NewsletterDistributionRequest = GetNewsletterDistributionRequest(newsletterRecipientViewModel)
			};
			var searchRequest = new SearchRequest
			{
				UserId = SessionManager.UserId ?? 0,
				DossierId = newsletterRecipientViewModel.NewsletterId,
				SearchType = SearchType.Dossier,
				ParentNewsletterId = newsletterRecipientViewModel.ParentNewsletterId,
				Sort = TextSearchSortOrder.RelevanceDesc,
				SearchOption = new SearchOption
				{
					IsExportDossierCall = true,
					PreventLogging = false
				}
			};
			requestData.SearchRequest = searchRequest;
			var status = DossierManagementService.SendNewsletter(requestData);
			ActionResult sendNewsletterResult;
			if (status.Equals(ResponseStatus.NoAccess, StringComparison.Ordinal))
			{
				sendNewsletterResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			else if (status.Equals(ResponseStatus.Success, StringComparison.Ordinal))
			{
				sendNewsletterResult = Json(requestData.IsPreview ? LightBoxResult.GetResult(true, false, false, TextResources.SendNewsletterPreviewSuccess) : LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (status.Equals(ResponseStatus.DocumentNotFound, StringComparison.Ordinal))
			{
				sendNewsletterResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.SendNewsletterNoDocumentInNewsletterOrNoAccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (status.Equals(ResponseStatus.UserNotFound, StringComparison.OrdinalIgnoreCase))
			{
				sendNewsletterResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.SendNewsletterAtleastOneRecipientRequired), ContentType.ApplicationJson, Encoding.UTF8);
			}
#pragma warning disable IDE0045 // Convert to conditional expression
			else if (string.Equals(status, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase))
			{
				sendNewsletterResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.AddRecipientSomeEmailAreInvalid), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (string.Equals(status, ResponseStatus.EmailNotExist, StringComparison.OrdinalIgnoreCase))
			{
				sendNewsletterResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.SharingNewsletterDistributionEmailNotExistMessage), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else
			{
				sendNewsletterResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
			}
#pragma warning restore IDE0045 // Convert to conditional expression
			return sendNewsletterResult;
		}

		/// <summary>
		/// Loads the add dossiers on homepage.
		/// </summary>
		/// <param name="selectedDossierIds">The selected dossier ids.</param>
		/// <returns></returns>
		/// 
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadAddDossiersOnHomepage(ICollection<long> selectedDossierIds)
		{
			ActionResult homepageActionResult = PartialView();
			if (selectedDossierIds != null && selectedDossierIds.Count > 0)
			{
				var addDossierOnHomepageRequest = new AddDossierOnHomepageRequest
				{
					UserId = SessionManager.UserId ?? 0
				};
				addDossierOnHomepageRequest.DossierItems.AddRange(selectedDossierIds);
				var response = DossierManagementService.CheckHomepageStatusForDossiers(addDossierOnHomepageRequest);
				if (response.Status != null && response.Status.Contains(ResponseStatus.NoAccess))
				{
					return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
				}
				var addSelectedDossiersOnHomepageViewModel = new AddSelectedDossiersOnHomepageViewModel { AllReadyAddedDossierItems = response.AllReadyAddedDossierItems, NewDossierItems = response.NewDossierItems };
				addSelectedDossiersOnHomepageViewModel.Status.AddRange(response.Status);
				homepageActionResult = PartialView(PartialViewPath.AddSelectedDossiersOnHomepage, addSelectedDossiersOnHomepageViewModel);
			}
			return homepageActionResult;
		}

		/// <summary>
		/// Loads the remove dossier from homepage.
		/// </summary>
		/// <param name="removeDossierFromHomepage">The remove dossier from homepage.</param>
		/// <returns>Returns partial view.</returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadRemoveDossierFromHomepage(RemoveDossierFromHomepage removeDossierFromHomepage)
		{
			if (removeDossierFromHomepage != null && removeDossierFromHomepage.Id > 0 && DataValidator.IsValid(removeDossierFromHomepage.Id.ToString(CultureInfo.InvariantCulture), removeDossierFromHomepage.Hash) && !string.IsNullOrWhiteSpace(removeDossierFromHomepage.Name))
			{
				var removeSelectedDossierFromHomepage = new RemoveDossierFromHomepageViewModel
				{
					Id = removeDossierFromHomepage.Id,
					Name = removeDossierFromHomepage.Name,
					Hash = removeDossierFromHomepage.Hash
				};
				return PartialView(PartialViewPath.RemoveSelectedDossierFromHomepage, removeSelectedDossierFromHomepage);
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Removes the selected dossier from homepage.
		/// </summary>
		/// <param name="removeDossierFromHomepageViewModel">The remove dossier from homepage view model.</param>
		/// <returns>Returns status of removing selected dossier from homepage.</returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult RemoveSelectedDossierFromHomepage(RemoveDossierFromHomepageViewModel removeDossierFromHomepageViewModel)
		{
			if (removeDossierFromHomepageViewModel != null && removeDossierFromHomepageViewModel.Id > 0
				&& DataValidator.IsValid(removeDossierFromHomepageViewModel.Id.ToString(CultureInfo.InvariantCulture), removeDossierFromHomepageViewModel.Hash))
			{
				var removeDossierFromHomepageRequest = new RemoveDossierFromHomepageRequest
				{
					Id = removeDossierFromHomepageViewModel.Id,
					UserId = SessionManager.UserId ?? 0
				};
				var status = DossierManagementService.RemoveDossierFromHomepage(removeDossierFromHomepageRequest);
				if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
				{
					return Json(new RemoveDossierFromHomepageResponseViewModel { IsSuccess = false, Message = TextResources.DossierNotAccessibleText }, JsonRequestBehavior.AllowGet);
				}
				if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					return Json(new RemoveDossierFromHomepageResponseViewModel { IsSuccess = true }, JsonRequestBehavior.AllowGet);
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Adds the selected dossiers on homepage.
		/// </summary>
		/// <param name="selectedDossierIds">The selected dossier ids.</param>
		/// <returns>
		/// Returns Action messages respectively
		/// </returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult AddDossiersOnHomepage(ICollection<long> selectedDossierIds)
		{
			ActionResult homepageActionResult;
			if (selectedDossierIds != null && selectedDossierIds.Count > 0)
			{
				var addDossierOnHomepageRequest = new AddDossierOnHomepageRequest
				{
					UserId = SessionManager.UserId ?? 0,
					CompanyId = SessionManager.CompanyId ?? 0,
					IsPinned = true,
					ModifiedDate = DateTime.Now
				};
				addDossierOnHomepageRequest.DossierItems.AddRange(selectedDossierIds);
				var status = DossierManagementService.AddDossiersOnHomepage(addDossierOnHomepageRequest);
				homepageActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8) : new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			else
			{
				homepageActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
			}
			return homepageActionResult;
		}

		/// <summary>
		/// Confirms the access.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Action result
		/// </returns>
		[QueryStringChecksumValidator(RouteDataLookup = true, RouteDataKeys = new[] { "id" })]
		public ActionResult ConfirmAccess(long id)
		{
			var message = string.Empty;
			var messageType = MessageType.Error;
			if (id > 0)
			{
				var confirmShareRequest = new ConfirmShareRequest
				{
					DossierId = id,
					UserId = SessionManager.UserId ?? 0
				};

				var status = DossierManagementService.ConfirmDossierShareRequest(confirmShareRequest);
				if (string.Equals(status, ResponseStatus.Success))
				{
					message = TextResources.DossierShareConfirmedText;
					messageType = MessageType.Success;
				}
				else if (string.Equals(status, ResponseStatus.AlreadyConfirmed))
				{
					message = TextResources.DossierAlreadyConfirmedText;
					messageType = MessageType.Success;
				}
				else if (string.Equals(status, ResponseStatus.NoAccess))
				{
					message = TextResources.DossierNotAccessibleText;
					messageType = MessageType.Warning;
				}
			}
			var confirmAccessViewModel = new ConfirmAccessViewModel { DossierId = id, StatusMessage = new FrontEndActionMessageViewModel { Message = message, MessageType = messageType } };
			return View(confirmAccessViewModel);
		}

		/// <summary>
		/// Accepts the grant access.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="u">The encrypted userId.</param>
		/// <returns>
		/// Returns action result
		/// </returns>
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "u")]
		[QueryStringChecksumValidator(RouteDataLookup = true, RouteDataKeys = new[] { "dossierId", "u" })]
		public ActionResult AcceptGrantAccess(long dossierId, string u)
		{
			var model = GrantAccessApproval(dossierId, u, ExternalDossierSharingApprovalStatus.Accepted);
			return View("GrantAccess", model);
		}

		/// <summary>
		/// Rejects the grant access.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="u">The encrypted userId.</param>
		/// <returns>
		/// Returns action result
		/// </returns>
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "u")]
		[QueryStringChecksumValidator(RouteDataLookup = true, RouteDataKeys = new[] { "dossierId", "u" })]
		public ActionResult RejectGrantAccess(long dossierId, string u)
		{
			var model = GrantAccessApproval(dossierId, u, ExternalDossierSharingApprovalStatus.Rejected);
			return View("GrantAccess", model);
		}

		/// <summary>
		/// Grants the access approval.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="encryptedUserId">The encrypted user identifier.</param>
		/// <param name="status">The status.</param>
		/// <returns>
		/// Returns grant access view model
		/// </returns>
		private GrantAccessViewModel GrantAccessApproval(long dossierId, string encryptedUserId, string status)
		{
			var message = string.Empty;
			var messageType = MessageType.Warning;
			var model = new GrantAccessViewModel();
			if (UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator }))
			{
				var request = new GrantDossierShareRequest
				{
					DossierId = dossierId,
					UserId = Convert.ToInt32(CryptoServiceProvider.DecryptAES(encryptedUserId.Trim()), CultureInfo.InvariantCulture),
					LoggedInUserId = SessionManager.UserId ?? 0,
					CompanyId = SessionManager.CompanyId ?? 0,
					ApprovalStatus = status,
					EmailTemplateData = new EmailTemplate
					{
						GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
					}
				};
				var responseStatus = DossierManagementService.GrantDossierShareRequest(request);
				if (string.Equals(responseStatus, ResponseStatus.Success))
				{
					message = string.Equals(status, ExternalDossierSharingApprovalStatus.Accepted, StringComparison.OrdinalIgnoreCase) ? TextResources.GrantDossierShareSharingApproved : TextResources.GrantDossierShareSharingRejected;
					messageType = MessageType.Success;
				}
				else if (string.Equals(responseStatus, ResponseStatus.AlreadyApproved))
				{
					message = TextResources.GrantDossierShareAlreadyApproved;
					messageType = MessageType.Warning;
				}
				else if (string.Equals(responseStatus, ResponseStatus.AlreadyRejected))
				{
					message = TextResources.GrantDossierShareAlreadyRejected;
					messageType = MessageType.Warning;
				}
				else if (string.Equals(responseStatus, ResponseStatus.NoAccess))
				{
					message = TextResources.DossierNotAccessibleText;
					messageType = MessageType.Warning;
				}
				model.StatusMessage = new FrontEndActionMessageViewModel { Message = message, MessageType = messageType };
			}
			else
			{
				message = TextResources.DossierNotAccessibleText;
				messageType = MessageType.Warning;
				model.StatusMessage = new FrontEndActionMessageViewModel { Message = message, MessageType = messageType };
			}
			return model;
		}

		/// <summary>
		/// Gets the last dossier identifier.
		/// </summary>
		/// <returns>
		/// Return last dossier identifier.
		/// </returns>
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method"), ActionSessionState(SessionStateBehavior.ReadOnly)]
		[HttpGet]
		public ActionResult GetLastDossierId()
		{
			return Json(DossierManagementService.GetLastDossierIdByUserId(SessionManager.UserId ?? 0), JsonRequestBehavior.AllowGet);
		}

		/// <summary>
		/// Automatics the complete dossier list.
		/// </summary>
		/// <param name="query">The query.</param>
		/// <returns>Returns action result</returns>
		[HttpGet]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public ActionResult AutoCompleteDossierList(string query)
		{
			string safeQuery = CommonFunction.RemoveUnsafeCharacters(query);
			int userId = SessionManager.UserId ?? 0;
			int companyId = SessionManager.CompanyId ?? 0;
			var dossierNames = DossierManagementService.GetDossierNames(safeQuery, userId, companyId);
			var autoCompleteSuggestions = new List<AutoCompleteSuggestion>();
			if (dossierNames != null)
			{
				autoCompleteSuggestions.AddRange(dossierNames.Select(items => new AutoCompleteSuggestion
				{
					Value = items
				}));
			}
			var result = new AutoCompleteResultsAdvance
			{
				Query = query,
				Suggestions = autoCompleteSuggestions
			};
			return new JsonNetActionResult(result);
		}

		/// <summary>
		/// Loads the upload file.
		/// </summary>
		/// <returns>Returns action result</returns>
		[HttpGet]
		public ActionResult LoadUploadFileHandler()
		{
			return PartialView(PartialViewPath.UploadFile, null);
		}

		/// <summary>
		/// Files the upload handler.
		/// </summary>
		/// <param name="file">The file.</param>
		/// <param name="dossierName">Name of the dossier.</param>
		/// <param name="wantToCreateDossier">The want to create dossier.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult FileUploadHandler(HttpPostedFileBase file, string dossierName, bool? wantToCreateDossier)
		{
			var responseStatus = ValidateUploadHandlerRequest(file, dossierName, wantToCreateDossier ?? false);
			if (responseStatus != null)
			{
				return Json(responseStatus, ContentType.ApplicationJson, Encoding.UTF8);
			}

			var requestCitationAcknowledgment = new CitationExtractionRequest { CompanyId = SessionManager.CompanyId ?? 0, DossierName = dossierName, Guid = Guid.NewGuid().ToString(), UserId = SessionManager.UserId ?? 0, WantToCreateDossier =  wantToCreateDossier ?? false };
			var response = CitationService.CreateCitationAcknowledgment(requestCitationAcknowledgment);
			FileUploadHandlerViewModel fileHandlerViewModel = null;
			if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
			{
				var fileData = GetBytes(file);
				var fileName = file.FileName;
				if (fileData.Length > 0)
				{
					UploadFile(fileData, fileName, requestCitationAcknowledgment.CompanyId, requestCitationAcknowledgment.Guid);
					var crabResponse = CrabRequestHandler.PostFile(fileName, fileData, requestCitationAcknowledgment.Guid, response.InternalContentAccessCode);
					if (!string.IsNullOrWhiteSpace(crabResponse))
					{
						fileHandlerViewModel = new FileUploadHandlerViewModel
						{
							FrontEndActionMessageViewModel = GetMessage(crabResponse),
							Success = string.Equals(crabResponse, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
						};
					}
				}
				else
				{
					fileHandlerViewModel = new FileUploadHandlerViewModel
					{
						FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData },
						Success = false
					};
				}
			}
			else
			{
				fileHandlerViewModel = new FileUploadHandlerViewModel
				{
					FrontEndActionMessageViewModel = GetMessage(response.Status),
					Success = false
				};

			}
			return Json(fileHandlerViewModel, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Loads the download file handler.
		/// </summary>
		/// <param name="citationId">The citation identifier.</param>
		/// <returns>
		/// Returns Action result
		/// </returns>
		[HttpPost]
		public ActionResult LoadDownloadFileHandler(string citationId)
		{
			var citationExtractionViewModel = new CitationExtractionViewModel();
			if (!string.IsNullOrWhiteSpace(citationId))
			{
				var status = CitationService.ValidateRequest(SessionManager.UserId ?? 0, citationId);
				citationExtractionViewModel.CitationId = citationId;
				if (!string.IsNullOrWhiteSpace(status))
				{
					switch (status)
					{
						case ResponseStatus.Success:
							citationExtractionViewModel.IsRequestValid = true;
							break;
						case ResponseStatus.DocumentNotFound:
							citationExtractionViewModel = new CitationExtractionViewModel
							{
								FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.HighlightedPdfNotFoundText }
							};
							break;
						case ResponseStatus.NoAccess:
							citationExtractionViewModel = new CitationExtractionViewModel
							{
								FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.NoAccess }
							};
							break;
						case ResponseStatus.Invalid:
							citationExtractionViewModel = new CitationExtractionViewModel
							{
								FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidRequestMessage }
							};
							break;
					}
				}
			}
			return PartialView(PartialViewPath.DownloadFile, citationExtractionViewModel);
		}

		/// <summary>
		/// Exports the file
		/// </summary>
		/// <param name="citationId">The citation identifier.</param>
		/// <returns>
		/// Returns the response.
		/// </returns>
		[HttpPost]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		[ValidateAntiForgeryToken]
		public FileContentResult Export(string citationId)
		{
			var request = new CitationExtractionRequest
			{
				UserId = SessionManager.UserId ?? 0,
				Guid = citationId
			};
			var response = CitationService.Export(request);
			return response != null && response.FileData.HasItem() && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
				? File(response.FileData, Infrastructure.Results.ContentResult.GetContentType("application/pdf"), string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", TextResources.CitationExtraction, DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Pdf))
				: null;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the shared users.
		/// </summary>
		/// <param name="dosPreview">The dos preview.</param>
		/// <returns>
		/// Returns shared users
		/// </returns>
		[NonAction]
		public static string GetSharedUsers(DossierPreviewResponse dosPreview)
		{
			string sharedUsers = null;
			if ((dosPreview.SharedUsers != null && dosPreview.SharedUsers.Count > 0) || dosPreview.ShowMoreLink)
			{
				if (dosPreview.IsExternalDossier)
				{
					if (dosPreview.SharedUsers != null)
					{
						sharedUsers = string.Format(CultureInfo.InvariantCulture, TextResources.DossierPreviewSharedWithAnotherCompany, dosPreview.SharedUsers.Count);
					}
				}
				else
				{
					if ((dosPreview.SharedUsers != null && dosPreview.SharedUsers.Count > 10) || dosPreview.ShowMoreLink)
					{
						if (dosPreview.ShowMoreLink)
						{
							if (dosPreview.SharedUsers != null && dosPreview.SharedUsers.Count == 0 && dosPreview.SharedUserCountWithAnotherCompany > 0)
							{
								sharedUsers = string.Format(CultureInfo.InvariantCulture, TextResources.DossierPreviewSharedWithAnotherCompany, dosPreview.SharedUserCountWithAnotherCompany);
							}
							else
							{
								if (dosPreview.SharedUsers != null) sharedUsers = string.Join(", ", dosPreview.SharedUsers) + TextResources.AndMoreUsers;
							}
						}
						else
						{
							if (dosPreview.SharedUsers != null)
							{
								var users = dosPreview.SharedUsers.Take(10).ToList();
								dosPreview.SharedUsers.Clear();
								dosPreview.SharedUsers.AddRange(users);
								sharedUsers = string.Join(", ", dosPreview.SharedUsers) + TextResources.AndMoreUsers;
							}
						}
					}
					else
					{
						if (dosPreview.SharedUsers != null)
						{
							sharedUsers = string.Join(", ", dosPreview.SharedUsers);
						}
					}
				}
			}
			return sharedUsers;
		}

		/// <summary>
		/// Gets the dossier navigation item.
		/// </summary>
		/// <param name="navigationItems">The navigation items.</param>
		/// <param name="dossierType">Type of the dossier.</param>
		/// <returns>
		/// Returns list of dossier navigation item.
		/// </returns>
		private static IEnumerable<DossierNavigationItem> GetDossierNavigationItem(Dictionary<string, DossierNavigationItem> navigationItems, string dossierType)
		{
			var navigations = new List<DossierNavigationItem>();
			if (navigationItems != null && navigationItems.Count > 0)
			{
				navigations = navigationItems.Where(x => x.Key == dossierType).Select(x => x.Value).ToList();
			}
			return navigations;
		}

		/// <summary>
		/// Updates the name of the public dossier.
		/// </summary>
		/// <param name="dossierItems">The dossier items.</param>
		private static void UpdatePublicDossierName(ICollection<DossierItem> dossierItems)
		{
			if (dossierItems != null && dossierItems.Count > 0)
			{
				foreach (var dossierItem in dossierItems.Where(dossierItem => dossierItem.Id == SharingTypes.Public))
				{
					dossierItem.Name = TextResources.DossierListPublicDossier;
				}
				UpdateDossierType(dossierItems);
			}
		}

		/// <summary>
		/// Updates the type of the dossier.
		/// </summary>
		/// <param name="dossierItems">The dossier items.</param>
		private static void UpdateDossierType(ICollection<DossierItem> dossierItems)
		{
			if (dossierItems != null && dossierItems.Count > 0)
			{
				foreach (var dossierItem in dossierItems)
				{
					switch (dossierItem.DossierType)
					{
						case DossierType.Collection:
							dossierItem.DossierType = TextResources.Collections;
							break;
						case DossierType.Dossier:
							dossierItem.DossierType = TextResources.Basis;
							break;
						case DossierType.Citation:
							dossierItem.DossierType = TextResources.CitationExtraction;
							break;
						case Archive:
							dossierItem.DossierType = TextResources.NewsletterArchive;
							break;
					}

				}
			}
		}

		/// <summary>
		/// Gets the dossier navigation list
		/// </summary>
		/// <param name="navigations">The navigations.</param>
		/// <returns>
		/// Returns List of dossier navigation
		/// </returns>
		private static List<DossierNavigation> GetDossierNavigation(ICollection<DossierNavigation> navigations)
		{
			if (navigations == null || navigations.Count <= 0) return new List<DossierNavigation>();
			var dossierTypeItems = navigations.Where(x => x.Name == DossierNavigationFilter.DossierType).Select(x => x.DossierNavigationItems).ToList();
			var navigationItems = (dossierTypeItems.Count > 0 && dossierTypeItems[0].Count <= 1) ? navigations.Where(x => x.Name != DossierNavigationFilter.DossierType).ToList() : navigations.ToList();
			var dossierType = navigationItems.Find(x => x.Name == DossierNavigationFilter.DossierType);
			if (dossierType != null)
			{
				GetDossierType(dossierType.DossierNavigationItems);
			}
			foreach (var item in navigations)
			{
				switch (item.Name)
				{
					case DossierNavigationFilter.Type:
						item.Name = TextResources.Type;
						break;
					case DossierNavigationFilter.Tag:
						item.Name = TextResources.DossierListTag;
						break;
					case DossierNavigationFilter.Sharing:
						item.Name = TextResources.Share;
						break;
					case DossierNavigationFilter.Owner:
						item.Name = TextResources.DossierListOwner;
						break;
					case DossierNavigationFilter.DossierType:
						item.Name = TextResources.DossierListDossierType;
						break;
					case DossierNavigationFilter.ParentNewsletter:
						item.Name = TextResources.AwarenessListNavigationFilterNewsletter;
						break;
				}
			}
			return navigationItems;
		}

		/// <summary>
		/// Gets the type of the dossier.
		/// </summary>
		/// <param name="dossierTypeItems">The dossier type items.</param>
		/// <returns>
		/// Returns dossier type replaced with resource key values.
		/// </returns>
		private static void GetDossierType(ICollection<DossierNavigationItem> dossierTypeItems)
		{
			if (dossierTypeItems.Count > 0)
			{
				foreach (var data in dossierTypeItems)
				{
					switch (data.Name)
					{
						case DossierType.Collection:
							data.Name = TextResources.Collections;
							break;
						case DossierType.Dossier:
							data.Name = TextResources.Basis;
							break;
						case DossierType.Citation:
							data.Name = TextResources.CitationExtraction;
							break;
						case ArchiveNewsletter.Archive:
							data.Name = TextResources.NewsletterArchive;
							break;
					}
				}
				var dossierTypes = dossierTypeItems.ToList();
				dossierTypeItems.Clear();
				dossierTypeItems.AddRange(dossierTypes.OrderBy(x => x.Name).ToList());
			}
		}

		private ActionResult CheckValidTagAction(TagDossierViewModel tagDossierViewModel, ref List<string> newtagList)
		{
			ActionResult tagActionResult = null;
			if (tagDossierViewModel.AddTags != null)
			{
				newtagList = tagDossierViewModel.AddTags.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
			}
			if (newtagList != null && newtagList.Exists(item => item.Length > ConfigurationParameter.TagMaxLength))
			{
				tagActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.TagMessageTagNameMoreThanMaxLength), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (newtagList != null && newtagList.GroupBy(x => x).Any(x => x.Skip(1).Any()))
			{
				tagActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.TagMessageDuplicateTagName), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (newtagList != null && tagDossierViewModel.TagItemsViewModels != null && newtagList.Intersect(tagDossierViewModel.TagItemsViewModels.Select(x => x.Name)).Any())
			{
				tagActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.TagMessageTagNameAlreadyExist), ContentType.ApplicationJson, Encoding.UTF8);
			}
			return tagActionResult;
		}

		/// <summary>
		/// Validates save document in dossier request
		/// </summary>
		/// <param name="model">The request model</param>
		/// <returns>Returns True, if request is valid; else False</returns>
		private bool IsValidSaveDocument(SaveDocumentInDossierViewModel model)
		{
			return model != null && model.DossierDocuments != null && model.DossierDocuments.Count > 0 && model.DossierId.HasValue && ModelState.IsValid && (model.DossierId.Value == 0 || model.DossierId.Value > 0);
		}

		/// <summary>
		/// Validates create dossier request
		/// </summary>
		/// <param name="model">The request model</param>
		/// <returns>Returns True, if request is valid; else False</returns>
		private bool IsValidCreateDossier(SaveDocumentInDossierViewModel model)
		{
			return ModelState.IsValid && model != null && !string.IsNullOrWhiteSpace(model.DossierType) && (string.Equals(model.DossierType, DossierType.Dossier, StringComparison.OrdinalIgnoreCase) || string.Equals(model.DossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase));
		}

		/// <summary>
		/// Gets the dossier sharing text.
		/// </summary>
		/// <param name="dosPreview">The dos preview.</param>
		/// <returns>
		/// Returns String of dossier sharing text
		/// </returns>
		private static string GetSharingText(DossierPreviewResponse dosPreview)
		{
			var sharingText = string.Empty;
			var shareLabel = " (" + TextResources.Share + ")";
			if (!dosPreview.IsExternalDossier)
			{
				var userId = SessionManager.UserId ?? 0;
				if (userId == dosPreview.DossierUserId)  //Dossier's owner
				{
					sharingText = dosPreview.TotalUserShared > 0 || dosPreview.TotalDepartmentShared > 0
						? TextResources.DossierListSharedOwner + shareLabel
						: TextResources.DossierListNotShared + shareLabel;
				}
				else //Dossier's user (Shared to this user by someone else)
				{
					if (!string.IsNullOrWhiteSpace(dosPreview.ToMeSharedAsUser)) // Somebody shared to me (individually)
					{
						sharingText = TextResources.Shared + " (" + TextResources.User + " , " + dosPreview.ToMeSharedAsUser + ")" + shareLabel;
					}
					if (!string.IsNullOrWhiteSpace(dosPreview.ToMeSharedAsDepartment))   //Somebody shared to me (department)
					{
						sharingText = TextResources.Shared + " (" + TextResources.User + " , " + dosPreview.ToMeSharedAsDepartment + ")" + shareLabel;
					}
					if (!string.IsNullOrWhiteSpace(dosPreview.CompanyAccessRights)) //Company level sharing
					{
						sharingText = TextResources.Shared + " (" + TextResources.User + " , " + dosPreview.CompanyAccessRights + ")" + shareLabel;
					}
				}
			}
			return sharingText;
		}

		/// <summary>
		/// Gets the action message.
		/// </summary>
		/// <param name="status">The status.</param>
		/// <returns>
		/// Returns Front end action message view model
		/// </returns>
		private static FrontEndActionMessageViewModel GetActionMessage(string status)
		{
			var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
			if (string.Equals(status, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase))
			{
				frontEndActionMessageViewModel.MessageType = MessageType.Error;
				frontEndActionMessageViewModel.Message = TextResources.DossierSharingSomeEmailAddressAreInvalid;
			}
			else if (string.Equals(status, ResponseStatus.EmailNotExist, StringComparison.OrdinalIgnoreCase))
			{
				frontEndActionMessageViewModel.MessageType = MessageType.Error;
				frontEndActionMessageViewModel.Message = TextResources.DossierSharingEmailNotExist;
			}
			else if (string.Equals(status, ResponseStatus.InvitationEmailsSentSuccessfully, StringComparison.OrdinalIgnoreCase))
			{
				frontEndActionMessageViewModel.MessageType = MessageType.Success;
				frontEndActionMessageViewModel.Message = TextResources.DossierSharingEmailRequestSentSuccessfully;
			}
			else if (string.Equals(status, ResponseStatus.PrivateNoteExist, StringComparison.OrdinalIgnoreCase))
			{
				frontEndActionMessageViewModel.MessageType = MessageType.Error;
				frontEndActionMessageViewModel.Message = TextResources.DossierResultsShareSharingChanged;
			}
			else
			{
				frontEndActionMessageViewModel.MessageType = MessageType.Success;
			}
			return frontEndActionMessageViewModel;
		}

		/// <summary>
		/// Determines whether [is valid email] [the specified user sharing list].
		/// </summary>
		/// <param name="userSharingList">The user sharing list.</param>
		/// <returns></returns>
		private static bool IsValidEmail(List<UserSharingDataViewModel> userSharingList)
		{
			var valid = true;
			var regEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
			if (userSharingList.HasItem() && userSharingList.Exists(itm => !string.IsNullOrWhiteSpace(itm.Email) && !regEmail.IsMatch(itm.Email)))
			{
				valid = false;
			}
			return valid;
		}

		/// <summary>
		/// Shares the dossier response.
		/// </summary>
		/// <param name="response">The response.</param>
		/// <param name="shareDossierAccessViewModel">The share dossier access view model.</param>
		/// <returns>
		/// Returns share dossier response result
		/// </returns>
		private ActionResult ShareDossierResponse(SaveSharedDossierResponse response, ShareDossierAccessViewModel shareDossierAccessViewModel)
		{
			ActionResult shareDossierResponse = null;
			if (response.IsExternalCompanySharing)
			{
				shareDossierAccessViewModel.SharingList = response.SharingList.HasItem() ? Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(response.SharingList) : new List<UserSharingDataViewModel>();
				if (response.IsSharingChange)
				{
					response.Status = ResponseStatus.PrivateNoteExist;
				}
				shareDossierAccessViewModel.FrontEndActionMessageViewModel = GetActionMessage(response.Status);
				shareDossierResponse = Json(response.IsSharingChange ? LightBoxResult.GetResult(false, false, false, shareDossierAccessViewModel) : LightBoxResult.GetResult(true, false, false, shareDossierAccessViewModel), ContentType.ApplicationJson, Encoding.UTF8);
			}
			if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
			{
				shareDossierResponse = Json(response.IsSharingChange ? LightBoxResult.GetResult(false, false, false) : LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8);
			}
			else if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
			{
				shareDossierResponse = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return shareDossierResponse;
		}

		/// <summary>
		/// Fills the source document identifier.
		/// </summary>
		/// <param name="documents">The documents.</param>
		/// <returns>
		/// Returns documents list
		/// </returns>
		private List<DossierDocument> FillSourceDocumentId(List<DossierDocument> documents)
		{
			if (documents != null && documents.Count == 1 && string.IsNullOrWhiteSpace(documents[0].DocumentId))
			{
				var request = new SourceDocumentIdRequest
				{
					SourceId = documents[0].SourceId ?? 0,
					CompanyId = SessionManager.CompanyId ?? 0,
					UserId = SessionManager.UserId ?? 0
				};
				if (SourceService.GetSourceDocumentId(request) is List<SourceItem> response && response.Count > 0)
				{
					documents[0].DocumentId = response[0].DocumentId;
				}
			}
			return documents;
		}

		/// <summary>
		/// Determines that the tour is triggered for user.
		/// </summary>
		/// <param name="model">The model.</param>
		private void IsAutoTriggerTour(DossiersViewModel model)
		{
			if (!(SessionManager.IsAutoLaunchDossiersTourCheckDone.HasValue && SessionManager.IsAutoLaunchDossiersTourCheckDone.Value))
			{
				SessionManager.IsAutoLaunchDossiersTourCheckDone = true;
				model.AutoLaunchDossiersTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.Dossiers);
			}
			if (!model.AutoLaunchDossiersTour && !(SessionManager.IsAutoLaunchNewslettersTourCheckDone.HasValue && SessionManager.IsAutoLaunchNewslettersTourCheckDone.Value))
			{
				SessionManager.IsAutoLaunchNewslettersTourCheckDone = true;
				model.AutoLaunchNewslettersTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.Newsletters);
			}
		}

		/// <summary>
		/// Validates the newsletter subscribe date.
		/// </summary>
		/// <param name="newsletterRecipientViewModel">The newsletter recipient view model.</param>
		/// <returns>
		/// Returns the message whether is date valid.
		/// </returns>
		private static string ValidateNewsletterSubscribeDate(NewsletterRecipientViewModel newsletterRecipientViewModel)
		{
			if (newsletterRecipientViewModel.DistributionType != SharingTypes.Private || (newsletterRecipientViewModel.IsAddExternalRecipient.HasValue && newsletterRecipientViewModel.IsAddExternalRecipient.Value))
			{
				if (!string.IsNullOrWhiteSpace(newsletterRecipientViewModel.SubscribeFrom))
				{
					if (SearchValidations.ValidateDate(newsletterRecipientViewModel.SubscribeFrom))
					{
						var isCheckDate = false;
						if (newsletterRecipientViewModel.IsEditMode)
						{
							if (string.IsNullOrWhiteSpace(newsletterRecipientViewModel.PreviousSubscribeDate) || DateTime.ParseExact(newsletterRecipientViewModel.PreviousSubscribeDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) != DateTime.ParseExact(newsletterRecipientViewModel.SubscribeFrom, DateFormat.InputDateFormat, CultureInfo.InvariantCulture))
							{
								isCheckDate = true;
							}
						}
						else
						{
							isCheckDate = true;
						}
						return isCheckDate && DateTime.ParseExact(newsletterRecipientViewModel.SubscribeFrom, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) < DateTime.Today ? TextResources.NewsletterSubscriptionDateGreaterThanMessage : ResponseStatus.Success;
					}
					return TextResources.NewsletterSubscriptionDateInvalidMessage;
				}
				if (newsletterRecipientViewModel.SubscriptionType != NewsletterSubscriptionType.None)
				{
					return TextResources.NewsletterSubscriptionDateRequireMessage;
				}
			}
			return ResponseStatus.Success;
		}

		/// <summary>
		/// Gets the newsletter distribution request.
		/// </summary>
		/// <param name="newsletterRecipientViewModel">The newsletter recipient view model.</param>
		/// <returns>Returns newsletter distribution request.</returns>
		private static NewsletterDistributionRequest GetNewsletterDistributionRequest(NewsletterRecipientViewModel newsletterRecipientViewModel)
		{
			var newsletterDistributionRequest = new NewsletterDistributionRequest
			{
				NewsletterId = newsletterRecipientViewModel.NewsletterId,
				CompanyId = SessionManager.CompanyId ?? 0,
				UserId = SessionManager.UserId ?? 0,
				SubscribeFrom = !string.IsNullOrWhiteSpace(newsletterRecipientViewModel.SubscribeFrom) ? DateTime.ParseExact(newsletterRecipientViewModel.SubscribeFrom, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : (DateTime?)null,
				SubscriptionType = newsletterRecipientViewModel.SubscriptionType,
				UseBccToSendNewsletter = newsletterRecipientViewModel.UseBccToSendNewsletter,
				IsAllowDeletionAfterNewsletterSent = newsletterRecipientViewModel.IsAllowDeletionAfterNewsletterSent
			};
			if (newsletterRecipientViewModel.DistributionType == SharingTypes.Company)
			{
				newsletterDistributionRequest.DistributionType = SharingTypes.Company;
			}
			else if (newsletterRecipientViewModel.DistributionType == SharingTypes.Group && newsletterRecipientViewModel.UserDistribution.HasItem())
			{
				newsletterDistributionRequest.DistributionType = SharingTypes.Group;
				newsletterDistributionRequest.UserDistribution.AddRange(Mapper.Map<ICollection<UserSharingDataViewModel>, ICollection<UserSharingData>>(newsletterRecipientViewModel.UserDistribution));
			}
			else
			{
				newsletterDistributionRequest.DistributionType = SharingTypes.Private;
			}
			if (newsletterRecipientViewModel.IsAddExternalRecipient.HasValue && newsletterRecipientViewModel.IsAddExternalRecipient.Value && newsletterRecipientViewModel.Recipients.HasItem())
			{
				newsletterDistributionRequest.ExternalRecipients.AddRange(newsletterRecipientViewModel.Recipients);
			}
			return newsletterDistributionRequest;
		}

		/// <summary>
		/// Validates the save newsletter receipt view model.
		/// </summary>
		/// <param name="newsletterRecipientViewModel">The newsletter recipient view model.</param>
		/// <returns>Return status after validating the request.</returns>
		private static string ValidateSaveNewsletterReceiptViewModel(NewsletterRecipientViewModel newsletterRecipientViewModel)
		{
			var message = ValidateNewsletterSubscribeDate(newsletterRecipientViewModel);
			if (!string.Equals(message, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
			{
				return message;
			}
			if (newsletterRecipientViewModel.IsAddExternalRecipient.HasValue && newsletterRecipientViewModel.IsAddExternalRecipient.Value && newsletterRecipientViewModel.Recipients.HasItem())
			{
				var regEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
				if (newsletterRecipientViewModel.Recipients.Any(email => !regEmail.IsMatch(email)))
				{
					return TextResources.InvalidEmail;
				}
			}
			return ResponseStatus.Success;
		}

		/// <summary>
		/// Saves the sorting preference.
		/// </summary>
		/// <param name="sortBy">The sort by.</param>
		private void SaveSortingPreference(string sortBy)
		{
			sortBy = string.Equals(sortBy, DossierSortField.LastChangedDate, StringComparison.OrdinalIgnoreCase) ? DossierSortField.LastChangedDate : DossierSortField.Name;
			var request = new UserPreferenceRequest { UserId = SessionManager.UserId ?? 0, SortingDossier = sortBy };
			UserPreferencesServiceProxy.SaveDossierSortingPreference(request);
			SessionManager.DossierSortingPreference = sortBy;
		}

		/// <summary>
		/// Logs the dossier preview button click.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		private void LogDossierPreviewButtonClick(long dossierId)
		{
			var logRequest = new AppUsageLogRequest
			{
				UserId = SessionManager.UserId ?? 0,
				CompanyId = SessionManager.CompanyId ?? 0,
				EventId = EventType.DossierPreviewButtonClick,
				LanguageCode = UiCultureCode,
				Remarks = "[Dossier Id]: " + dossierId.ToString(CultureInfo.InvariantCulture)
			};
			LoggingService.LogAppUsageEvent(logRequest);
		}

		/// <summary>
		/// Validates the upload handler request.
		/// </summary>
		/// <param name="file">The file.</param>
		/// <param name="dossierName">Name of the dossier.</param>
		/// <param name="wantToCreateDossier">if set to true, user wants to create dossier.</param>
		/// <returns>
		/// Returns File upload handler view model
		/// </returns>
		private static FileUploadHandlerViewModel ValidateUploadHandlerRequest(HttpPostedFileBase file, string dossierName, bool wantToCreateDossier)
		{
			FileUploadHandlerViewModel fileHandlerViewModel = null;
			var allowedFileSize = AppSettingManager.CitationExtractionMaximumFileSize * 1024 * 1024;
			if (string.IsNullOrWhiteSpace(dossierName) && wantToCreateDossier)
			{
				fileHandlerViewModel = new FileUploadHandlerViewModel
				{
					FrontEndActionMessageViewModel = GetMessage(CommonConstants.DossierNameMandatory),
					Success = false
				};
			}
			else if (file == null)
			{
				fileHandlerViewModel = new FileUploadHandlerViewModel
				{
					FrontEndActionMessageViewModel = GetMessage(CommonConstants.FileMandatory),
					Success = false
				};
			}
			else if (!string.IsNullOrWhiteSpace(file.FileName) && !string.Equals(Path.GetExtension(file.FileName), FileExtension.Pdf, StringComparison.OrdinalIgnoreCase))
			{
				fileHandlerViewModel = new FileUploadHandlerViewModel
				{
					FrontEndActionMessageViewModel = GetMessage(CommonConstants.InvalidFileType),
					Success = false
				};
			}
			else if (file.ContentLength > allowedFileSize)
			{
				fileHandlerViewModel = new FileUploadHandlerViewModel
				{
					FrontEndActionMessageViewModel = GetMessage(CommonConstants.FileSizeExceeded),
					Success = false
				};
			}
			return fileHandlerViewModel;
		}

		/// <summary>
		/// Gets the message.
		/// </summary>
		/// <param name="actionType">Type of the action.</param>
		/// <returns>
		/// Returns Front end action message view model
		/// </returns>
		[ExcludeFromCodeCoverage]
		private static FrontEndActionMessageViewModel GetMessage(string actionType)
		{
			FrontEndActionMessageViewModel frontEndActionMessageViewModel;
			switch (actionType)
			{
				case CommonConstants.InvalidFileType:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CitationExtractorInvalidFileType };
					break;
				case CommonConstants.DossierNameMandatory:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CitationExtractorDossierNameMandatory };
					break;
				case CommonConstants.FileMandatory:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CitationExtractorFileMandatory };
					break;
				case CommonConstants.FileSizeExceeded:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CitationExtractorFileSizeExceeded };
					break;
				case ResponseStatus.MaxDossiersReached:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.DossiersMaximumLimitReachedMessage };
					break;
				case ResponseStatus.InvalidOcrFile:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidOcrPdfFile };
					break;
				case ResponseStatus.Success:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.CitationExtractorSuccessMessage };
					break;
				default:
					frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidResponseMessage };
					break;
			}
			return frontEndActionMessageViewModel;
		}

		/// <summary>
		/// Uploads the file.
		/// </summary>
		/// <param name="fileData">The file data.</param>
		/// <param name="name">The name.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns the uploaded file path.
		/// </returns>
		private void UploadFile(byte[] fileData, string name, int companyId, string uniqueId)
		{
			var fileName = string.Concat(uniqueId, Path.GetExtension(name));
			var directories = new List<string> { companyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Citations };
			try
			{
				var fileUploadRequest = new FileUploadRequest
				{
					FileName = fileName,
					Data = fileData,
					BasePath = AppSettingManager.OwnCloudPathForFileUpload,
					UserName = AppSettingManager.OwnCloudUserNameForFileUpload,
					Password = AppSettingManager.OwnCloudPasswordForFileUpload
				};
				fileUploadRequest.Directories.AddRange(directories);
				FileUploader.Upload(fileUploadRequest);
			}
			catch (Exception ex)
			{
				ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Reference checker document couldn't be uploaded. [File name]: {0} [Unique id]: {1}{2}{3}", fileName, uniqueId, Environment.NewLine, ex));
				throw;
			}
		}

		/// <summary>
		/// Gets the bytes.
		/// </summary>
		/// <param name="document">The document.</param>
		/// <returns>Returns the document bytes.</returns>
		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
		private static byte[] GetBytes(HttpPostedFileBase document)
		{
			byte[] data;
			using (var inputStream = document.InputStream)
			{
				if (!(inputStream is MemoryStream memoryStream))
				{
					memoryStream = new MemoryStream();
					inputStream.CopyTo(memoryStream);
				}
				data = memoryStream.ToArray();
			}
			return data;
		}

		#endregion
	}
}

