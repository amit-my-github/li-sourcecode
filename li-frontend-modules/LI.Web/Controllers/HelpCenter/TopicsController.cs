using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel.HelpCenter;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.HelpCenter
{
    /// <summary>
    /// Topics controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class TopicsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The topic service proxy
        /// </summary>
        private ITopicServiceProxy _topicServiceProxy;

        /// <summary>
        /// The web content service
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the topic service.
        /// </summary>
        /// <value>
        /// The topic service.
        /// </value>
        public ITopicServiceProxy TopicService
        {
            get { return _topicServiceProxy ?? (_topicServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _topicServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public IWebContentServiceProxy WebContentService
        {
            get
            {
                return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _webContentService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Rendering help center topic page.
        /// </summary>
        /// <returns>Return Action result for help center topic page.</returns> 
        public ActionResult Index()
        {
            var topicViewModel = new TopicViewModel
            {
                Description = WebContentService.GetWebContentByKeys(new List<string> { ContentKey.HelpCenterTopicDescription })[ContentKey.HelpCenterTopicDescription]
            };
            return View(topicViewModel);
        }

        /// <summary>
        /// Loads the topics export list.
        /// </summary>
        /// <returns>
        /// Return partial view.
        /// </returns>
        [HttpGet]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadTopicsExportList()
        {
            ViewBag.IsStep = false;
            return PartialView(PartialViewPath.HelpCenterExport, Mapper.Map<ICollection<TopicDetail>, ICollection<HelpCenterExportViewModel>>(TopicService.GetTopics(SessionManager.IsDisplayAllHelpCenterContents)));
        }

        /// <summary>
        /// The export topics.
        /// </summary>
        /// <param name="helpCenterExportIds">The help center export ids.</param>
        /// <returns>
        /// Returns Json result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult ExportTopics(ICollection<long> helpCenterExportIds)
        {
            if (helpCenterExportIds != null && helpCenterExportIds.Count > 0)
            {
                var request = new HelpCenterExportRequest { UserId = SessionManager.UserId ?? 0, ShowAll = SessionManager.IsDisplayAllHelpCenterContents };
                request.HelpCenterItems.AddRange(helpCenterExportIds);
                var status = TopicService.HelpCenterExport(request);
                return Json(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(true, false, false, TextResources.HelpCenterMailSent) : LightBoxResult.GetResult(false, false, false, TextResources.InvalidData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <param name="showAll">if set to <c>true</c> show all.</param>
        /// <returns>
        /// Returns the topic Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult GetTopics(bool showAll)
        {
            SessionManager.IsDisplayAllHelpCenterContents = SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator) && showAll;
            return Json(Mapper.Map<ICollection<TopicDetail>, ICollection<TopicDetailViewModel>>(TopicService.GetTopics(SessionManager.IsDisplayAllHelpCenterContents)));
        }

        /// <summary>
        /// Auto complete help center contents.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of auto complete help center contents.
        /// </returns>
        [HttpGet]
        public ActionResult AutoCompleteHelpCenterContentList(string query)
        {
            var autoCompleteHelpCenterContentList = TopicService.GetHelpCenterAutoCompleteList(query, SessionManager.IsDisplayAllHelpCenterContents);
            var autoCompleteList = new List<AutoCompleteHelpCenter>();
            if (autoCompleteHelpCenterContentList.HasItem())
            {
                autoCompleteList.AddRange(autoCompleteHelpCenterContentList.Select(items => new AutoCompleteHelpCenter
                {
                    TopicId = items.TopicId,
                    SubtopicId = items.SubtopicId,
                    Value = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", items.TopicName, items.SubtopicName)
                }));
            }
            var result = new AutoCompleteHelpCenterResults
            {
                Query = query,
                Suggestions = autoCompleteList
            };
            return new JsonNetActionResult(result);
        }

        #endregion
    }
}