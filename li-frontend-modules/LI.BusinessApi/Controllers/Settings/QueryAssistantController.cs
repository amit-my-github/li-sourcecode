using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Settings;
using LI.Model.BusinessModel.Settings;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Settings
{
	/// <summary>
	/// Query assistant controller class
	/// </summary>
	/// <seealso cref="BaseApiController" />
	public class QueryAssistantController : BaseApiController
	{
		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetConfigurations(int pageNumber)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				var configurationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IQueryAssistantConfigurationProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
				var response = configurationProvider.GetQueryAssistantConfigurations(pageNumber);
				return response != null ? (IHttpActionResult)Ok(response) : NotFound();
			}

			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the configuration by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetConfigurationById(long id)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				var configurationProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IQueryAssistantConfigurationProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
				var response = configurationProvider.GetConfigurationById(id);
				return response != null ? (IHttpActionResult)Ok(response) : NotFound();
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the specified request data.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult Save(QueryAssistantConfigurationRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				var configurationManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IQueryAssistantConfigurationManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
				var response = configurationManagement.Save(requestData);
				return response != null ? (IHttpActionResult)Ok(response) : NotFound();
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult ChangeStatus(QueryAssistantStatusUpdateRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				var configurationManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IQueryAssistantConfigurationManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
				var response = configurationManagement.ChangeStatus(requestData);
				return response != null ? (IHttpActionResult)Ok(response) : NotFound();
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}
	}
}
