using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Subtopics controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class SubtopicsController : BaseController
    {
        #region variables

        /// <summary>
        /// The subtopics service
        /// </summary>
        private ISubtopicServiceProxy _subtopicsService;

        /// <summary>
        /// The topics service
        /// </summary>
        private ITopicServiceProxy _topicsService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public ISubtopicServiceProxy SubtopicsProviderService
        {
            get { return _subtopicsService ?? (_subtopicsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubtopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _subtopicsService = value; }
        }

        /// <summary>
        /// Gets or sets the topics provider service.
        /// </summary>
        /// <value>
        /// The topics provider service.
        /// </value>
        public ITopicServiceProxy TopicsProviderService
        {
            get { return _topicsService ?? (_topicsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _topicsService = value; }
        }


        #endregion

        #region Action

        /// <summary>
        /// Action method for HelpCenter Subtopics list page.
        /// </summary>
        /// <returns>
        /// Returns list of Subtopics.
        /// </returns>
        public ActionResult Index(long topicId)
        {
            var response = TopicsProviderService.GetTopic(topicId);
            var helpCenterTopicsViewModel = new HelpCenterTopicsViewModel
            {
                TopicId = response.Id,
                Title = response.Title
            };
            return View(helpCenterTopicsViewModel);
        }

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <returns>
        /// Returns list of subtopics
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetSubtopics(HelpCenterSubtopicRequestViewModel request)
        {
            if (request != null && request.TopicId > 0)
            {
                var subtopicRequest = new SubtopicsRequest
                {
                    StartOffset = request.StartOffset,
                    TopicId = request.TopicId
                };
                var response = SubtopicsProviderService.GetSubtopics(subtopicRequest);
                return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return null;
        }

        /// <summary>
        /// Loads the delete lightbox.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <param name="title">The description.</param>
        /// <param name="stepsCount">The steps count.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(long subtopicId, string title, int stepsCount)
        {
            if (subtopicId > 0)
            {
                var helpCenterSubtopicsDetailsViewModel = new HelpCenterSubtopicsDetailsViewModel()
                {
                    SubtopicId = subtopicId,
                    Description = title,
                    StepsCount = stepsCount
                };
                return PartialView(PartialViewPath.DeleteHelpCenterSubtopic, helpCenterSubtopicsDetailsViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the step by identifier.
        /// </summary>
        /// <param name="id">The subtopic identifier.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long id)
        {
            if (id > 0)
            {
                SubtopicsProviderService.Delete(id);
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Creates the specified topic identifier.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns>
        /// Retrun view for create subtopic.
        /// </returns>
        public ActionResult Create(long topicId)
        {
            if (topicId > 0)
            {
                var subtopicDetailViewModel = new SubtopicDetailViewModel
                {
                    TopicId = topicId,
                    TopicTitle = SubtopicsProviderService.GetTitleByTopicId(topicId)
                };
                return View("CreateEditSubtopic", subtopicDetailViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Subtopic edit action method
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Retrun view for edit topic.
        /// </returns>
        public ActionResult Edit(long id)
        {
            if (id > 0)
            {
                var responseResult = SubtopicsProviderService.GetSubtopic(id);
                if (responseResult != null)
                {
                    var subtopicViewModel = Mapper.Map<Subtopic, SubtopicDetailViewModel>(responseResult);
                    return View("CreateEditSubtopic", subtopicViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the specified subtopic detail view model.
        /// </summary>
        /// <param name="subtopicDetailViewModel">The subtopic detail view model.</param>
        /// <returns>
        /// Return view for save subtopic.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Save(SubtopicDetailViewModel subtopicDetailViewModel)
        {
            if (subtopicDetailViewModel != null && ModelState.IsValid)
            {
                if (subtopicDetailViewModel.File != null)
                {
                    if (!subtopicDetailViewModel.File.ContentType.Contains(ContentType.Svg))
                    {
                        return ActionMessage(subtopicDetailViewModel, TextResources.HelpCenterSubtopicIconWarningMessage);
                    }
                    GetIcon(subtopicDetailViewModel);
                }
                if (!string.IsNullOrWhiteSpace(subtopicDetailViewModel.Icon))
                {
                    return SaveSubtopic(subtopicDetailViewModel);
                }
                return ActionMessage(subtopicDetailViewModel, TextResources.HelpCenterUploadImageRequireMessage);
            }
            return View("CreateEditSubtopic", subtopicDetailViewModel);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Images to string.
        /// </summary>
        /// <param name="subtopicDetailViewModel">The subtopic detail view model.</param>
        public static void GetIcon(SubtopicDetailViewModel subtopicDetailViewModel)
        {
            if (subtopicDetailViewModel != null)
            {
                var imageArray = subtopicDetailViewModel.File.InputStream.ToByteArray();
                subtopicDetailViewModel.Icon = Convert.ToBase64String(imageArray);
            }
        }

        /// <summary>
        /// Saves the subtopic.
        /// </summary>
        /// <param name="subtopicDetailViewModel">The subtopic detail view model.</param>
        /// <returns>
        /// Return save action result
        /// </returns>
        private ActionResult SaveSubtopic(SubtopicDetailViewModel subtopicDetailViewModel)
        {
            ActionResult result = null;
            var request = new Subtopic
            {
                Id = subtopicDetailViewModel.Id,
                Title = subtopicDetailViewModel.Title,
                Description = subtopicDetailViewModel.Description,
                IsEnabled = subtopicDetailViewModel.IsEnabled,
                Icon = subtopicDetailViewModel.Icon,
                TopicId = subtopicDetailViewModel.TopicId,
                SortingPriority = subtopicDetailViewModel.SortingPriority,
                Url = !string.IsNullOrWhiteSpace(subtopicDetailViewModel.Url) ? subtopicDetailViewModel.Url : null,
                AllowInNewTab = subtopicDetailViewModel.AllowInNewTab
            };
            var status = SubtopicsProviderService.Save(request);
            var message = string.Empty;
            switch (status)
            {
                case ResponseStatus.NotFound:
                    message = TextResources.HelpCenterSubtopicNoFound;
                    break;
                case ResponseStatus.Success:
                    result = Redirect("~/administrator/HelpCenter/Topics/" + subtopicDetailViewModel.TopicId.ToString(CultureInfo.InvariantCulture) + "/Subtopics");
                    break;
            }
            if (!string.IsNullOrWhiteSpace(message))
            {
                result = ActionMessage(subtopicDetailViewModel, message);
            }
            return result;
        }

        /// <summary>
        /// Actions the message.
        /// </summary>
        /// <param name="subtopicDetailViewModel">The subtopic detail view model.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Return save action result
        /// </returns>
        private ActionResult ActionMessage(SubtopicDetailViewModel subtopicDetailViewModel, string message)
        {
            subtopicDetailViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
            return View("CreateEditSubtopic", subtopicDetailViewModel);
        }

        #endregion
    }
}
