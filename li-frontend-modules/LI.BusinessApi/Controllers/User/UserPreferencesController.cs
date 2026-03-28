using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.User;
using LI.Model.BusinessModel.User;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.User
{
	/// <summary>
	/// User preferences controller class
	/// </summary>
	public class UserPreferencesController : BaseApiController
	{
		#region Actions

		/// <summary>
		/// Saves the source page sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveSourcePageSortingPreference(UserPreferenceRequest request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.SortingBronnen))
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					userPreferencesManager.SaveSourcePageSortingPreference(request);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the dossier sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveDossierSortingPreference(UserPreferenceRequest request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.SortingDossier))
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					userPreferencesManager.SaveDossierSortingPreference(request);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the alert sorting preference.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveAlertSortingPreference(UserPreferenceRequest request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.SortingAlert))
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					userPreferencesManager.SaveAlertSortingPreference(request);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}


		/// <summary>
		/// Gets the widgets on PHP list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns  HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetWidgetsOnPhpList(int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = userPreferencesManager.GetWidgetsOnPhpList(userId);
					return response != null ? (IHttpActionResult)Ok(response) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves multi view option preferences
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveMultiviewOptionPreference(UserPreferenceRequest request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null && !string.IsNullOrWhiteSpace(request.MultiviewOptionPreference))
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = userPreferencesManager.SaveMultiviewOptionPreference(request);
					return response != null ? (IHttpActionResult)Ok(response) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request.MultiviewOptionPreference)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Sets the wetten document open preference.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[HttpPost]
		public IHttpActionResult SetWettenDocumentOpenPreference([FromBody] int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					userPreferencesManager.SetWettenDocumentOpenPreference(userId);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Determines whether is wetten document open preference set for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Returns HTTP action result</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[HttpPost]
		public IHttpActionResult IsWettenDocumentOpenPreferenceSet([FromBody] int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					return Ok(userDetailProvider.IsWettenDocumentOpenPreferenceSet(userId));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Updates the wetten document open preference.
		/// </summary>
		/// <param name="documentOpenPreferenceRequest">The document open preference request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[HttpPost]
		public IHttpActionResult UpdateWettenDocumentOpenPreference(DocumentOpenPreferenceRequest documentOpenPreferenceRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (documentOpenPreferenceRequest != null)
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = userPreferencesManager.UpdateWettenDocumentOpenPreference(documentOpenPreferenceRequest);
					return response != null ? (IHttpActionResult)Ok(response) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(documentOpenPreferenceRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}


		/// <summary>
		/// Gets the wetten document open preference of user.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>Returns HTTP action result</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
		[HttpPost]
		public IHttpActionResult GetWettenDocumentOpenPreference([FromBody] int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					return Ok(userDetailProvider.GetWettenDocumentOpenPreference(userId));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Sets the field for unsubscribing nps email.   
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SetNpsEmailUnsubscribed([FromBody] int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var userPreferencesManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					return Ok(userPreferencesManager.SetNpsEmailUnsubscribed(userId));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		#endregion
	}
}