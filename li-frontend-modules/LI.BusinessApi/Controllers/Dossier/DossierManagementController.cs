using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;
using StructureMap;
using System.Globalization;
using System.Web.Http;
using IDossierManagement = LI.BusinessLayer.Dossier.IDossierManagement;

namespace LI.BusinessApi.Controllers.Dossier
{
	/// <summary>
	/// Dossier management controller class
	/// </summary>
	public class DossierManagementController : BaseApiController
	{
		#region Methods

		/// <summary>
		/// Deletes the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult DeleteDossier(DeleteDossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDeleteDossierManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierManagement.DeleteDossiers(requestData);
					return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the documents in dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveDocumentsInDossier(SaveDocumentInDossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierDocuments.Count == 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(requestData.DossierDocuments)));
					}
					if (requestData.UserId > 0)
					{
						var dossierFiller = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierFiller>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierFiller.Add(requestData);
						return response != null ? (IHttpActionResult)Ok(response) : NotFound();
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the existing dossiers list.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="excludedDossierId">The excluded dossier identifier.</param>
		/// <param name="isCollection">if collection then true else false</param>
		/// <param name="isOnlyNoteMove">if is only note move set true otherwise false.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetExistingDossiersList(int userId, long? excludedDossierId, bool isCollection, bool isOnlyNoteMove)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (excludedDossierId.HasValue && excludedDossierId.Value <= 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(excludedDossierId)));
				}
				if (userId > 0)
				{
					var dossierLayer = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStructureDossier>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var dossiersItem = dossierLayer.GetExistingDossierList(userId, excludedDossierId, isCollection, isOnlyNoteMove);
					return dossiersItem != null ? (IHttpActionResult)Ok(dossiersItem) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier list.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierList(DossierListRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var dossiers = dossierProvider.GetDossiersForUser(requestData);
					return dossiers != null ? (IHttpActionResult)Ok(dossiers) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier preview.
		/// </summary>
		/// <param name="dossierPreviewRequest">The dossier preview request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierPreview(DossierPreviewRequest dossierPreviewRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierPreviewRequest != null)
				{
					var dossierPreviewProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierPreviewProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var dossierPreviewInfo = dossierPreviewProvider.GetPreview(dossierPreviewRequest);
					return Ok(dossierPreviewInfo);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(dossierPreviewRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier for update.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetDossierForUpdate(int userId, long dossierId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierId <= 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(dossierId)));
				}
				if (userId > 0)
				{
					var dossierLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierLogic.GetDossierForUpdate(userId, dossierId);
					return response != null ? (IHttpActionResult)Ok(response) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Updates the dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult UpdateDossier(ChangeDossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierId <= 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierId)));
					}
					if (requestData.UserId > 0)
					{
						var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var status = dossierManagement.UpdateDossier(requestData);
						return Ok(status);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Updates the share dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult UpdateShareDossier(UpdateShareDossier requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierId < 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierId)));
					}
					if (requestData.UserId > 0)
					{
						var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierManagement.UpdateShareDossier(requestData.UserId, requestData.DossierId);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Deletes the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult DeleteDossierDocument(DeleteDocumentRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierId <= 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierId)));
					}
					if (requestData.UserId > 0)
					{
						var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierManagement.DeleteDossierDocument(requestData);
						return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the dossier tag request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveDossierTagRequest(DossierTagRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierId <= 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierId)));
					}
					if (requestData.UserId > 0)
					{
						var dossierTagManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierTagManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierTagManagement.Save(requestData);
						return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier tag details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetDossierTagDetails(long dossierId, int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierId <= 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(dossierId)));
				}
				if (userId > 0)
				{
					var dossierTagManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierTagManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierTagManagement.GetTags(dossierId, userId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the shared alert request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveSharedDossierRequest(SharedDossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierLayer = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IShare>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierLayer.SaveSharedDossierRequest(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the shared alert details.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetSharedDossierDetails(long dossierId, int companyId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (companyId < 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
				}
				if (dossierId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetSharedDossierDetails(dossierId, companyId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(dossierId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Changes the dossier owner.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult ChangeDossierOwner(ChangeDossierOwnerRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierOwners.Count == 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierOwners)));
					}
					if (requestData.UserId > 0)
					{
						var dossierFeatureAssistant = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierFeatureAssistant>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierFeatureAssistant.ChangeDossierOwner(requestData);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier owner information.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierOwnerInformation(DossierOwnerRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierIds.Count == 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierIds)));
					}
					if (requestData.UserId > 0)
					{
						var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierProvider.GetDossierOwnerInformation(requestData);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the document tag details.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDocumentTagDetails(DocumentTagRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetDocumentTagDetails(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the document tag.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveDocumentTag(DocumentTagRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.SaveDocumentTag(requestData);
					return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}


		/// <summary>
		/// Creates the new dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult CreateNewDossier(DossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierManagement.CreateDossier(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier with shared user private note.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierDeleteOptions(DeleteDossierRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDeleteDossierManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierManagement.GetDossiers(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Sends the newsletter.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SendNewsletter(SendNewsletterRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var newsletter = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsletterSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = newsletter.SendNewsletter(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Exports the dossier.
		/// </summary>
		/// <param name="dossierPdfExportRequest">The dossier PDF export request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult ExportDossier(DossierPdfExportRequest dossierPdfExportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierPdfExportRequest != null)
				{
					var dossierExporter = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierExporter>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierExporter.Export(dossierPdfExportRequest);
					return Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(dossierPdfExportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Moves the dossier document.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult MoveDossierDocument(MoveDossierDocumentRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierStructure = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStructureDossier>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierStructure.MoveDossierDocument(requestData);
					return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Moves to sub dossier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult MoveToSubDossier(MoveDossierDocumentRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierDocumentProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierDocumentProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var result = dossierDocumentProvider.MoveToSubDossier(requestData);
					return Ok(result);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossiers.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetDossiers(int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetDossiers(userId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Adds the dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult CheckHomepageStatusForDossiers(AddDossierOnHomepageRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierWidgetManager.CheckHomepageStatusForDossiers(requestData);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Adds the selected dossiers on homepage.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult AddDossiersOnHomepage(AddDossierOnHomepageRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierWidgetManager.AddDossiersOnHomepage(requestData);
					return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Confirms the dossier sharing.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult ConfirmDossierShareRequest(ConfirmShareRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierLayer = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IShare>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierLayer.ConfirmDossierShareRequest(requestData);
					return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Grants the dossier share request.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GrantDossierShareRequest(GrantDossierShareRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					var dossierLayer = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IShare>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierLayer.GrantDossierShareRequest(requestData);
					return Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier sharing informations.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>

		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetSharingInformation(long dossierId, int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierId <= 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(dossierId)));
				}
				if (userId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetSharingInformation(dossierId, userId);
					return Ok(response);
				}
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Validates the dossier.
		/// </summary>
		/// <param name="shareViaLinkRequest">The share via link request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveContentInDossier(ShareViaLinkRequest shareViaLinkRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (shareViaLinkRequest != null)
				{
					var dossierManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var status = dossierManagement.SaveContentInDossier(shareViaLinkRequest);
					return Ok(status);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(shareViaLinkRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier option.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierOption(DossierOptionRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.UserId > 0)
					{
						var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierOptionProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierProvider.GetDossierOption(requestData);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier result option.
		/// </summary>
		/// <param name="dossierResultOptionRequest">The dossier result option request.</param>
		/// <returns>
		/// Returns HTTP action result.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetDossierResultOption(DossierResultOptionRequest dossierResultOptionRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (dossierResultOptionRequest != null)
				{
					if (dossierResultOptionRequest.UserId > 0)
					{
						var dossierResultProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierResultOptionProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierResultProvider.GetDossierResultOption(dossierResultOptionRequest);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(dossierResultOptionRequest.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(dossierResultOptionRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the last dossier identifier by user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetLastDossierIdByUserId(int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetLastDossierIdByUserId(userId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Removes the dossier from homepage.
		/// </summary>
		/// <param name="removeDossierFromHomepageRequest">The remove dossier from homepage request.</param>
		/// <returns>
		/// Returns i HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult RemoveDossierFromHomepage(RemoveDossierFromHomepageRequest removeDossierFromHomepageRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (removeDossierFromHomepageRequest != null)
				{
					var dossierWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierWidgetManager.RemoveDossierFromHomepage(removeDossierFromHomepageRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(removeDossierFromHomepageRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the dossier name list.
		/// </summary>
		/// <param name="searchText">The search text.</param>
		/// <param name="userId">The user identifier.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>Returns dossier names if any otherwise response message</returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetDossierNameList(string searchText, int userId, int companyId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (companyId < 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
				}
				if (userId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var dossierNames = dossierProvider.GetDossierNames(searchText, userId, companyId);
					return dossierNames.HasItem() ? (IHttpActionResult)Ok(dossierNames) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the existing dossiers summary.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="excludedDossierId">The excluded dossier identifier.</param>
		/// <param name="isOnlyNoteMove">if set to <c>true</c> if it is only note move.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetExistingDossiersSummary(int userId, long? excludedDossierId, bool isOnlyNoteMove)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (excludedDossierId.HasValue && excludedDossierId.Value <= 0)
				{
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(excludedDossierId)));
				}
				if (userId > 0)
				{
					var structureDossier = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStructureDossier>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var dossiersItem = structureDossier.GetExistingDossiersSummary(userId, excludedDossierId, isOnlyNoteMove);
					return Ok(dossiersItem);
				}
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Changes the dossier owner by admin.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult ChangeDossierOwnerByAdmin(ChangeDossierOwnerRequest requestData)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (requestData != null)
				{
					if (requestData.DossierOwners.Count == 0)
					{
						return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.DossierOwners)));
					}
					if (requestData.UserId > 0)
					{
						var dossierFeatureAssistant = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierFeatureAssistant>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
						var response = dossierFeatureAssistant.ChangeDossierOwnerByAdmin(requestData);
						return Ok(response);
					}
					return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the collection navigation filters.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns collection navigation filter list.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetCollectionNavigationFilters(int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var dossierProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = dossierProvider.GetCollectionNavigationFilters(userId);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		#endregion
	}
}