using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Language;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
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
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;
using HelpCenterTopicDetailViewModel = LI.Web.Areas.Administrator.ViewModel.HelpCenterTopicDetailViewModel;

namespace LI.Web.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Topics controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class TopicsController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The topics service proxy
        /// </summary>
        private ITopicServiceProxy _topicsServiceProxy;

        /// <summary>
        /// The language management service
        /// </summary>
        private ILanguageServiceProxy _languageServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the topics service.
        /// </summary>
        /// <value>
        /// The topics service.
        /// </value>
        public ITopicServiceProxy TopicsService
        {
            get { return _topicsServiceProxy ?? (_topicsServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _topicsServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the language service.
        /// </summary>
        /// <value>
        /// The language service.
        /// </value>
        public ILanguageServiceProxy LanguageService
        {
            get
            {
                return _languageServiceProxy ?? (_languageServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILanguageServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _languageServiceProxy = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for HelpCenter Topics list page.
        /// </summary>
        /// <returns>
        /// Returns topic list view
        /// </returns>
        public ActionResult Index(string cultureCode)
        {
            var topicsViewModel = new HelpCenterTopicsViewModel()
            {
                CultureCode = cultureCode
            };
            topicsViewModel.Languages.AddRange(GetLanguageList());
            return View(topicsViewModel);
        }

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of Topics.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetTopics(TopicsRequest request)
        {
            if (request != null)
            {
                var response = TopicsService.GetTopics(request);
                return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the delete light box.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <param name="topicTitle">The topic title.</param>
        /// <param name="count">The count.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(long topicId, string topicTitle, int count)
        {
            if (topicId > 0)
            {
                var topics = new TopicsViewModel
                {
                    Id = topicId,
                    Title = topicTitle,
                    Count = count
                };
                return PartialView(PartialViewPath.DeleteTopics, topics);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the topics by the identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long id)
        {
            if (id > 0)
            {
                TopicsService.Delete(id);
                return Json(true);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Creates this instance.
        /// </summary>
        /// <returns>
        /// Returns view for create topic.
        /// </returns>
        public ActionResult Create(string cultureCode)
        {
            var helpCenterTopicDetailViewModel = new HelpCenterTopicDetailViewModel
            {
                CultureCode = cultureCode
            };
            helpCenterTopicDetailViewModel.Languages.AddRange(GetLanguageList());
            return View("CreateEditTopic", helpCenterTopicDetailViewModel);
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// The List of Languages.
        /// </returns>
        private ICollection<LanguageDetail> GetLanguageList()
        {
            return LanguageService.GetLanguages();
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Retrun view for edit topic.
        /// </returns>
        public ActionResult Edit(long id)
        {
            if (id > 0)
            {
                var responseResult = TopicsService.GetTopic(id);
                if (responseResult != null)
                {
                    var topicViewModel = Mapper.Map<Topic, HelpCenterTopicDetailViewModel>(responseResult);
                    topicViewModel.Languages.AddRange(GetLanguageList());
                    return View("CreateEditTopic", topicViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the specified topic detail view model.
        /// </summary>
        /// <param name="topicDetailViewModel">The topic detail view model.</param>
        /// <returns>
        /// Return view for save topic.
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [ValidateAntiForgeryToken]
        public ActionResult Save(HelpCenterTopicDetailViewModel topicDetailViewModel)
        {
            if (topicDetailViewModel != null && ModelState.IsValid)
            {
                if (topicDetailViewModel.File != null)
                {
                    if (!topicDetailViewModel.File.ContentType.Contains(ContentType.Svg))
                    {
                        return ActionMessage(topicDetailViewModel, TextResources.HelpCenterTopicIconWarningMessage);
                    }
                    GetIcon(topicDetailViewModel);
                }
                if (!string.IsNullOrWhiteSpace(topicDetailViewModel.Icon))
                {
                    return SaveTopic(topicDetailViewModel);
                }
                return ActionMessage(topicDetailViewModel, TextResources.HelpCenterUploadImageRequireMessage);
            }
            return View("CreateEditTopic", topicDetailViewModel);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <param name="topicDetailViewModel">The topic detail view model.</param>
        public static void GetIcon(HelpCenterTopicDetailViewModel topicDetailViewModel)
        {
            if (topicDetailViewModel != null)
            {
                var imageArray = topicDetailViewModel.File.InputStream.ToByteArray();
                topicDetailViewModel.Icon = Convert.ToBase64String(imageArray);
            }
        }

        /// <summary>
        /// Saves the topic.
        /// </summary>
        /// <param name="topicDetailViewModel">The topic detail view model.</param>
        /// <returns>
        /// Return save action result
        /// </returns>
        private ActionResult SaveTopic(HelpCenterTopicDetailViewModel topicDetailViewModel)
        {
            ActionResult result = null;
            var request = new Topic
            {
                Id = topicDetailViewModel.Id,
                Title = topicDetailViewModel.Title,
                Description = topicDetailViewModel.Description,
                IsEnabled = topicDetailViewModel.IsEnabled,
                Icon = topicDetailViewModel.Icon,
                SortingPriority = topicDetailViewModel.SortingPriority,
                CultureCode = topicDetailViewModel.CultureCode
            };
            var status = TopicsService.Save(request);
            var message = string.Empty;
            switch (status)
            {
                case ResponseStatus.NotFound:
                    message = TextResources.HelpCenterTopicNoFound;
                    break;
                case ResponseStatus.Success:
                    result = Redirect("~/administrator/helpcenter/topics");
                    break;
            }
            if (!string.IsNullOrWhiteSpace(message))
            {
                result = ActionMessage(topicDetailViewModel, message);
            }
            return result;
        }

        /// <summary>
        /// Actions the message.
        /// </summary>
        /// <param name="topicDetailViewModel">The topic detail view model.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Return save action result
        /// </returns>
        private ActionResult ActionMessage(HelpCenterTopicDetailViewModel topicDetailViewModel, string message)
        {
            topicDetailViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
            return View("CreateEditTopic", topicDetailViewModel);
        }

        #endregion
    }
}
