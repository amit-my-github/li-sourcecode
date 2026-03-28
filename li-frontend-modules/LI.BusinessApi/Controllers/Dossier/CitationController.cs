using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Dossier;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Dossier
{
	/// <summary>
	/// Citation controller class
	/// </summary>
	public class CitationController : BaseApiController
	{
		#region Methods

		/// <summary>
		/// Creates the citation acknowledgment.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult CreateCitationAcknowledgment(CitationExtractionRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var citationAcknowledgment = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICitationAcknowledgmentManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = citationAcknowledgment.Create(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Validates the request.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult ValidateRequest(int userId, string uniqueId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var citationAcknowledgment = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICitationAcknowledgmentManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = citationAcknowledgment.ValidateRequest(userId, uniqueId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Exports the specified user identifier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns citations export response.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult Export(CitationExtractionRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData.UserId > 0)
				{
					var citationAcknowledgment = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICitationAcknowledgmentManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = citationAcknowledgment.Export(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		#endregion
	}
}
