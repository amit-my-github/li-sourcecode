using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Text;
using LI.Model.BusinessModel.HelpCenter;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;
using HelpCenterStepDetailViewModel = LI.Web.Areas.Administrator.ViewModel.HelpCenterStepDetailViewModel;
using HelpCenterStepViewModel = LI.Web.Areas.Administrator.ViewModel.HelpCenterStepViewModel;

namespace LI.Web.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Steps controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class StepsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The steps service
        /// </summary>
        private IStepServiceProxy _stepsService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the steps service.
        /// </summary>
        /// <value>
        /// The steps service.
        /// </value>
        public IStepServiceProxy StepsService
        {
            get
            {
                return _stepsService ?? (_stepsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _stepsService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Creates the specified subtopic identifier.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="topicId">The topic identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns></returns>
        public ActionResult Create(long subtopicId, long topicId, string message)
        {
            var stepTitle = Mapper.Map<StepBreadcrumb, HelpCenterStepViewModel>(StepsService.GetStepBreadcrumb(subtopicId));
            var stepsViewModel = new HelpCenterStepViewModel { SubtopicId = subtopicId, TopicId = topicId, TopicTitle = stepTitle.TopicTitle, SubtopicTitle = stepTitle.SubtopicTitle };
            if (!string.IsNullOrWhiteSpace(message))
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.HelpCenterStepSaveSuccess };
                stepsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View("CreateEditStep", stepsViewModel);
        }

        /// <summary>
        /// Creates the specified topic identifier.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="stepsViewModel">The steps view model.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "2")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(long subtopicId, long topicId, HelpCenterStepViewModel stepsViewModel)
        {
            var result = ValidateStepsDetail(stepsViewModel);
            if (result != null)
            {
                return result;
            }
            if (ModelState.IsValid)
            {
                var stepTitle = Mapper.Map<StepBreadcrumb, HelpCenterStepViewModel>(StepsService.GetStepBreadcrumb(subtopicId));
                stepsViewModel.TopicTitle = stepTitle.TopicTitle;
                stepsViewModel.SubtopicTitle = stepTitle.SubtopicTitle;
                stepsViewModel.TopicId = topicId;
                stepsViewModel.SubtopicId = subtopicId;
                if (stepsViewModel.File != null)
                {
                    stepsViewModel.StepImage = stepsViewModel.File.InputStream.ToByteArray();
                    stepsViewModel.StepImageContentType = stepsViewModel.File.ContentType;
                }
                var stepsDetail = Mapper.Map<HelpCenterStepViewModel, StepInformation>(stepsViewModel);
                string status = StepsService.Save(stepsDetail);
                var actionResult = RedirectToRoute(stepsViewModel, status);
                if (actionResult != null) return actionResult;
            }
            return View("CreateEditStep", stepsViewModel);
        }

        /// <summary>
        /// Redirects to route.
        /// </summary>
        /// <param name="stepViewModel">The step view model.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        private ActionResult RedirectToRoute(HelpCenterStepViewModel stepViewModel, string status)
        {
            ActionResult result = null;
            var message = string.Empty;
            if (status == ResponseStatus.Success && stepViewModel.IsSaveNew)
            {
                result = RedirectToRoute("Administrator_HelpCenterSteps_Create", new
                {
                    Controller = "Steps",
                    action = "Create",
                    topicId = stepViewModel.TopicId,
                    subtopicId = stepViewModel.SubtopicId,
                    Message = status
                });

            }
            else if (status == ResponseStatus.Success && !stepViewModel.IsSaveNew)
            {
                result = RedirectToRoute("Administrator_HelpCenterSteps", new
                {
                    Controller = "Steps",
                    action = "Index",
                    topicId = stepViewModel.TopicId,
                    subtopicId = stepViewModel.SubtopicId
                });
            }
            else if (status == ResponseStatus.NoAccess)
            {
                message = TextResources.HelpCenterStepsAccessDeniedMessage;
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                result = ActionMessage(stepViewModel, message);
            }
            return result;
        }

        /// <summary>
        /// Actions the message.
        /// </summary>
        /// <param name="stepViewModel">The step view model.</param>
        /// <param name="message">The message.</param>
        /// <returns></returns>
        private ActionResult ActionMessage(HelpCenterStepViewModel stepViewModel, string message)
        {
            stepViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
            return View("CreateEditStep", stepViewModel);
        }

        /// <summary>
        /// Steps the message.
        /// </summary>
        /// <param name="message">The message.</param>
        private static FrontEndActionMessageViewModel StepMessage(string message)
        {
            return new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns></returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Edit(long id, long topicId)
        {
            if (id > 0)
            {
                var responseResult = StepsService.GetStepsById(id);
                if (responseResult == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                var stepsViewModel = Mapper.Map<StepInformation, HelpCenterStepViewModel>(responseResult);
                var stepTitle = Mapper.Map<StepBreadcrumb, HelpCenterStepViewModel>(StepsService.GetStepBreadcrumb(responseResult.SubtopicId));
                stepsViewModel.TopicTitle = stepTitle.TopicTitle;
                stepsViewModel.SubtopicTitle = stepTitle.SubtopicTitle;
                stepsViewModel.TopicId = topicId;
                return View("CreateEditStep", stepsViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the step image information.
        /// </summary>
        /// <returns>Return image file</returns>
        public ActionResult GetStepsImage(long stepId)
        {
            var responseResult = StepsService.GetStepsById(stepId);
            if (string.IsNullOrWhiteSpace(responseResult?.StepImageContentType) || responseResult.StepImage == null || responseResult.StepImage.Length <= 0) return null;
            var imageData = responseResult.StepImage;
            ActionResult companyActionResult = File(imageData, responseResult.StepImageContentType);
            return companyActionResult;
        }

        /// <summary>
        /// Validation company detail action result.
        /// </summary>
        /// <param name="stepDetailViewModel">The company detail view model.</param>
        /// <returns>Return validation company detail action result</returns>
        private ActionResult ValidateStepsDetail(HelpCenterStepViewModel stepDetailViewModel)
        {
            ActionResult result = null;
            if (stepDetailViewModel.File == null) return null;
            var fileExtension = new[] { FileExtension.Gif, FileExtension.Jpeg, FileExtension.Jpg, FileExtension.Png };
            var isValid = fileExtension.Contains(Path.GetExtension(stepDetailViewModel.File.FileName));
            if (!string.IsNullOrWhiteSpace(stepDetailViewModel.File.FileName) && !isValid)
            {
                stepDetailViewModel.FrontEndActionMessageViewModel = StepMessage(TextResources.HelpCenterStepImageFormatMessage);
                result = View("CreateEditStep", stepDetailViewModel);
            }
            return result;
        }

        /// <summary>
        /// To delete the steps image
        /// </summary>
        /// <returns>Returns Json result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteStepImage(long stepId)
        {
            var status = StepsService.DeleteStepImage(stepId);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Step list page for specified topic id and subtopic id.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Default action of step list.
        /// </returns>
        [HttpGet]
        public ActionResult Index(int subtopicId)
        {
            var stepViewModel = Mapper.Map<StepBreadcrumb, HelpCenterStepViewModel>(StepsService.GetStepBreadcrumb(subtopicId));
            stepViewModel.SubtopicId = subtopicId;
            return View(stepViewModel);
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns step list. 
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetSteps(StepRequest stepListRequest)
        {
            var response = StepsService.GetSteps(stepListRequest);
            var stepListViewModel = new HelpCenterStepListViewModel();
            if (response?.Steps != null && response.Steps.Count > 0)
            {
                stepListViewModel.Steps.AddRange(Mapper.Map<ICollection<StepDetail>, ICollection<HelpCenterStepDetailViewModel>>(response.Steps));
                foreach (var step in stepListViewModel.Steps)
                {
                    step.Description = StringHelper.CheckMaxLengthAndApplyFormatText(step.Description.RemoveHtml(), ConfigurationParameter.HelpCenterStepDescriptionLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy).Item1;
                }
                stepListViewModel.TotalResult = response.TotalResults;
            }
            return Json(stepListViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Loads the step delete light box.
        /// </summary>
        /// <param name="stepId">The step identifier.</param>
        /// <param name="description">The description.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(long stepId, string description)
        {
            if (stepId > 0)
            {
                var helpCenterStepDetailsViewModel = new HelpCenterStepDetailViewModel
                {
                    Id = stepId,
                    Description = description
                };
                return PartialView(PartialViewPath.DeleteHelpCenterStep, helpCenterStepDetailsViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);

        }

        /// <summary>
        /// Deletes the step by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long id)
        {
            if (id > 0)
            {
                StepsService.Delete(id);
                return Json(true);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion
    }
}