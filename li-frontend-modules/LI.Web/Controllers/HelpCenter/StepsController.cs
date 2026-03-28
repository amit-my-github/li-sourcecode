using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using LI.Web.ViewModel.HelpCenter;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.HelpCenter
{
    /// <summary>
    /// Steps controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class StepsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The step service
        /// </summary>
        private IStepServiceProxy _stepService;

        /// <summary>
        /// The feedback service
        /// </summary>
        private IHelpCenterFeedbackServiceProxy _feedbackService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the step service.
        /// </summary>
        /// <value>
        /// The step service.
        /// </value>
        public IStepServiceProxy StepService
        {
            get
            {
                return _stepService ?? (_stepService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _stepService = value; }
        }

        /// <summary>
        /// Gets or sets the feedback service.
        /// </summary>
        /// <value>
        /// The feedback service.
        /// </value>
        public IHelpCenterFeedbackServiceProxy FeedbackService
        {
            get
            {
                return _feedbackService ?? (_feedbackService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHelpCenterFeedbackServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));

            }
            set { _feedbackService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Rendering help center step page.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>Return Action result for help center step page.</returns> 
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(int subtopicId)
        {
            var stepRequest = new StepRequest
            {
                SubtopicId = subtopicId,
                ShowAll = SessionManager.IsDisplayAllHelpCenterContents,
                UserId = SessionManager.UserId
            };
            return View(Mapper.Map<StepResponse, StepViewModel>(StepService.GetStepsBySubtopicId(stepRequest)));
        }

        /// <summary>
        /// Gets the step image information.
        /// </summary>
        /// <returns>Return image file</returns>
        public ActionResult GetStepsImage(long id)
        {
            var responseResult = StepService.GetStepsById(id);
            if (string.IsNullOrWhiteSpace(responseResult?.StepImageContentType) || responseResult.StepImage == null) return null;
            return File(responseResult.StepImage, responseResult.StepImageContentType);
        }

        /// <summary>Saves the feedback.</summary>
        /// <param name="subtopicId"></param>
        /// <param name="request">The request.</param>
        /// <returns>Return the Feedback status </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveFeedback(long subtopicId, HelpCenterFeedbackViewModel request)
        {
            if (request != null && ModelState.IsValid)
            {
                if (!request.IsHappy && string.IsNullOrWhiteSpace(request.FeedbackText))
                {
                    var response = new FrontEndActionMessageViewModel();
                    response.MessageType = MessageType.Error;
                    response.Message = TextResources.HelpCenterFeedbackFailedSubmission;
                    return Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var feedbackRequest = new HelpCenterFeedback
                {
                    FeedbackText = request.FeedbackText,
                    IsHappy = request.IsHappy,
                    SubtopicId = subtopicId,
                    UserId = SessionManager.UserId ?? 0
                };
                var status = FeedbackService.Save(feedbackRequest);
                if (status > 0)
                {
                    var response = new FrontEndActionMessageViewModel();
                    response.MessageType = MessageType.Success;
                    response.Message = TextResources.FeedbackSuccessfulSubmissionMain;
                    return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the steps export.
        /// </summary>
        /// <returns>
        /// Return partial view.
        /// </returns>
        [HttpGet]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadStepsExport()
        {
            ViewBag.IsStep = true;
            return PartialView(PartialViewPath.HelpCenterExport, new List<HelpCenterExportViewModel>());
        }

        /// <summary>
        /// The export steps.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns>
        /// Returns Json result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult ExportSteps(long subtopicId, long topicId)
        {
            if (subtopicId > 0)
            {
                var request = new HelpCenterExportRequest { UserId = SessionManager.UserId ?? 0, SubtopicId = subtopicId, TopicId = topicId};
                request.HelpCenterItems.Add(subtopicId);
                var status = StepService.HelpCenterExport(request);
                return Json(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(true, false, false, TextResources.HelpCenterMailSent) : LightBoxResult.GetResult(false, false, false, TextResources.InvalidData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion
    }
}