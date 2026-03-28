using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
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
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
	/// <summary>
	/// Query assistant configuration controller class
	/// </summary>
	/// <seealso cref="BaseController" />
	[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
	public class QueryAssistantConfigurationController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The query assistant service
		/// </summary>
		private IQueryAssistantServiceProxy _queryAssistantServiceProxy;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the law conversion service.
		/// </summary>
		/// <value>
		/// The law conversion service.
		/// </value>
		public IQueryAssistantServiceProxy QueryAssistantService
		{
			get
			{
				return _queryAssistantServiceProxy ?? (_queryAssistantServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IQueryAssistantServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			}
			set { _queryAssistantServiceProxy = value; }
		}

		#endregion

		#region Actions

		/// <summary>
		/// Indexes this instance.
		/// </summary>
		/// <returns>
		/// Returns the default view
		/// </returns>
		public ActionResult Index()
		{
			return View();
		}

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns list of configurations in a view.
		/// </returns>
		[HttpGet]
		public ActionResult GetConfigurations(int? pageNumber)
		{
			var queryAssistantConfigurationDetailsViewModel = new QueryAssistantConfigurationDetailViewModel();
			var configurations = QueryAssistantService.GetConfigurations(pageNumber ?? 0);
			if (configurations != null)
			{
				foreach (var configuration in configurations.QueryAssistantConfigurationData)
				{
					var queryAssistantConfiguration = new Models.QueryAssistantConfigurationData()
					{
						Id = configuration.Id,
						ModelName = configuration.ModelName,
						Temperature = configuration.Temperature,
						TopP = configuration.TopP,
						MaxTokens = configuration.MaxTokens,
						FrequencyPenalty = configuration.FrequencyPenalty,
						PresencePenalty = configuration.PresencePenalty,
						IsActive = configuration.IsActive,
						DisplayDate = CultureHelper.GetShortDateTime(UiCultureCode, configuration.CreatedOn),
						Remark = configuration.Remark
					};
					queryAssistantConfigurationDetailsViewModel.QueryAssistantConfigurationData.Add(queryAssistantConfiguration);
				}
				queryAssistantConfigurationDetailsViewModel.TotalResult =configurations.TotalResult;
			}
			return Json(queryAssistantConfigurationDetailsViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
		}

		/// <summary>
		/// Loads the configuration.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns configuration light box.
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public ActionResult LoadConfiguration(long id)
		{
			ModelState.Clear();
			var queryAssistantConfigurationViewModel = new QueryAssistantConfigurationViewModel();
			if (id > 0) 
			{
				var configuration = QueryAssistantService.GetConfigurationById(id);
				if(configuration != null)
				{
					queryAssistantConfigurationViewModel = Mapper.Map<QueryAssistantConfigurationResponse, QueryAssistantConfigurationViewModel>(configuration);
				}
			}
			return PartialView(PartialViewPath.AddEditQueryAssistantConfigurationParameters, queryAssistantConfigurationViewModel);
		}

		/// <summary>
		/// Saves the specified query assistant configuration view model.
		/// </summary>
		/// <param name="queryAssistantConfigurationViewModel">The query assistant configuration view model.</param>
		/// <returns>
		/// Returns the view when configuration is saved.
		/// </returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Save(QueryAssistantConfigurationViewModel queryAssistantConfigurationViewModel)
		{
			ActionResult result;
			if (ModelState.IsValid && queryAssistantConfigurationViewModel != null)
			{
				var request = Mapper.Map<QueryAssistantConfigurationViewModel, QueryAssistantConfigurationRequest>(queryAssistantConfigurationViewModel);
				request.AddedBy = SessionManager.UserId ?? 0;
				var response = QueryAssistantService.Save(request);
				if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
				{
					TempData[GeneralTempDataKeyName.QueryAssistantConfigurationSuccess] = true;
					result = Json(LightBoxResult.GetResult(true, true, true), ContentType.ApplicationJson, Encoding.UTF8);
				}
				else if(string.Equals(response, ResponseStatus.AlreadyExist, StringComparison.OrdinalIgnoreCase))
				{
					TempData[GeneralTempDataKeyName.QueryAssistantConfigurationWarning] = true;
					result = Json(LightBoxResult.GetResult(true, true, true), ContentType.ApplicationJson, Encoding.UTF8);
				}
				else
				{
					queryAssistantConfigurationViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.InvalidData, MessageType = MessageType.Error };
					result = PartialView(PartialViewPath.AddEditQueryAssistantConfigurationParameters, queryAssistantConfigurationViewModel);
				}
			}
			else
			{
				result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
			}
			return result;
		}

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="isActive">if configuration is active then it is set to true.</param>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		public JsonResult ChangeStatus(bool isActive, int id)
		{
			var queryAssistantConfigurationChangeStatus = new QueryAssistantConfigurationChangeStatusViewModel();
			if (id > 0)
			{
				var userId = SessionManager.UserId ?? 0;
				var response = QueryAssistantService.ChangeStatus(new QueryAssistantStatusUpdateRequest { Id = id, IsActive = isActive, UserId = userId });
				queryAssistantConfigurationChangeStatus.IsActive = isActive ;
				switch (response)
				{
					case ResponseStatus.Success:
						queryAssistantConfigurationChangeStatus.Message = TextResources.GetResource(TextResources.QueryAssistantConfigurationActivatedMessage);
						break;
					case ResponseStatus.NotAllowed:
						queryAssistantConfigurationChangeStatus.Message = TextResources.GetResource(TextResources.QueryAssistantConfigurationDeactivationErrorMessage);
						break;
					case ResponseStatus.Invalid:
						queryAssistantConfigurationChangeStatus.Message = TextResources.GetResource(TextResources.InvalidData);
						break;
				}
			}
			return Json(queryAssistantConfigurationChangeStatus, ContentType.ApplicationJson, Encoding.UTF8);
		}

		#endregion

	}
}