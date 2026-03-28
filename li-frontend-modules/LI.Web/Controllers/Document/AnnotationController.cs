using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Documents;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Annotation controller
    /// </summary>
    public class AnnotationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The annotation service proxy
        /// </summary>
        private IAnnotationServiceProxy _annotationServiceProxy;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the annotation service.
        /// </summary>
        /// <value>
        /// The annotation service.
        /// </value>
        public IAnnotationServiceProxy AnnotationService
        {
            get
            {
                return _annotationServiceProxy ?? (_annotationServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAnnotationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _annotationServiceProxy = value; }
        }

        #endregion

        #region Actions


        /// <summary>
        /// Fetch the annotation for particular document id.
        /// </summary>
        /// <param name="forDocumentId">For document id.</param>
        /// <returns>
        /// Returns list of annotations
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Fetch(string forDocumentId)
        {
            JsonResult result = null;
            if (AppSettingManager.AnnotationEnabled && !string.IsNullOrWhiteSpace(forDocumentId))
            {
                var request = new AnnotationListRequest { ForDocumentId = forDocumentId, UserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0 };
                var response = AnnotationService.GetAnnotations(request);
                result = Json(new { response });
            }
            return result;
        }

        /// <summary>
        /// Save annotation.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>action message if any</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Save(SaveAnnotationViewModel model)
        {
            JsonResult result = null;
            if (AppSettingManager.AnnotationEnabled && model != null && ModelState.IsValid)
            {
                result = !string.IsNullOrWhiteSpace(model.DocumentId) ? Update(model) : Add(model);
            }
            return result;
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isAuthenticationRequired">if set to <c>true</c> [is authentication required].</param>
        /// <returns>
        /// action message if any
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Delete(string documentId, bool isAuthenticationRequired)
        {
            JsonResult result = null;
            if (AppSettingManager.AnnotationEnabled)
            {
                var request = new DeleteAnnotationRequest { DocumentId = documentId, UserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0, IsAuthenticationRequired = isAuthenticationRequired };
                var response = AnnotationService.Delete(request);
                result = response != null && response.Status == ResponseStatus.Success ? Json(new { success = true }) : Json(new { success = false });
            }
            return result;
        }

        /// <summary>
        /// Loads the save annotation light box.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isAuthenticationRequired">if set to <c>true</c> [is authentication required].</param>
        /// <returns>
        /// Returns save annotation light box view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSaveAnnotation(string documentId, bool isAuthenticationRequired)
        {
            ActionResult result = null;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var response = AnnotationService.GetAnnotation(new AnnotationRequest { DocumentId = documentId, UserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0, IsAuthenticationRequired = isAuthenticationRequired });
                if (response != null && response.Status == ResponseStatus.Success)
                {
                    result = PartialView(PartialViewPath.Annotation, new ManageAnnotationViewModel { DocumentId = documentId, Mode = AnnotationAction.Read, Quote = response.Annotation.Quote });
                }
                else
                {
                    result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            return result;
        }

        /// <summary>
        /// Loads the add annotation light box.
        /// </summary>
        /// <returns>
        /// Returns add annotation light box view
        /// </returns>
        public ActionResult LoadAddAnnotation()
        {
            var model = new ManageAnnotationViewModel { Mode = AnnotationAction.Write };
            return PartialView(PartialViewPath.Annotation, model);
        }

        /// <summary>
        /// Load the delete annotation light box.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns delete annotation light box
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteAnnotation(string documentId)
        {
            var model = new ManageAnnotationViewModel { DocumentId = documentId, Mode = AnnotationAction.Delete };
            return PartialView(PartialViewPath.Annotation, model);
        }

        /// <summary>
        /// Load the Outdated annotation light box.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Outdated annotation light box
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadOutdatedAnnotation(string documentId)
        {
            ViewBag.DocumentId = documentId;
            return PartialView(PartialViewPath.OutdatedAnnotation);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified annotation.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Returns generated document id if successfully added and action message</returns>
        private JsonResult Add(SaveAnnotationViewModel model)
        {
            var request = Mapper.Map<SaveAnnotationViewModel, SaveAnnotationRequest>(model);
            request.Uuid = Guid.NewGuid().ToString();
            request.UserId = SessionManager.UserId ?? 0;
            request.CompanyId = SessionManager.CompanyId ?? 0;
            request.DateCreated = DateTime.Now;
            var response = AnnotationService.Add(request);
            return response != null && response.Status == ResponseStatus.Success ? Json(new { success = true, response.DocumentId }) : Json(new { success = false });
        }

        /// <summary>
        /// Updates the specified annotation.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Returns action message</returns>
        private JsonResult Update(SaveAnnotationViewModel model)
        {
            var request = new SaveAnnotationRequest
            {
                DocumentId = model.DocumentId,
                Quote = model.Quote,
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                IsAuthenticationRequired = model.IsAuthenticationRequired,
                DateModified = DateTime.Now
            };
            var response = AnnotationService.Update(request);
            return response != null && response.Status == ResponseStatus.Success ? Json(new { success = true }) : Json(new { success = false });
        }

        #endregion
    }
}