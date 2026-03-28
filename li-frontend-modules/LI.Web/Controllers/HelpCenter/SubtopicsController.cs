using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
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
    /// Subtopics controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class SubtopicsController : BaseController
    {
        #region variables

        /// <summary>
        /// The subtopic service
        /// </summary>
        private ISubtopicServiceProxy _subtopicService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the subtopic provider service.
        /// </summary>
        /// <value>
        /// The subtopic provider service.
        /// </value>
        public ISubtopicServiceProxy SubtopicProviderService
        {
            get { return _subtopicService ?? (_subtopicService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubtopicServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _subtopicService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Rendering help center subtopic page.
        /// </summary>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns>Return Action result for help center subtopic page.</returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(long topicId)
        {
            var subtopicsRequest = new SubtopicsRequest
            {
                TopicId = topicId,
                ShowAll = SessionManager.IsDisplayAllHelpCenterContents
            };
            return View(Mapper.Map<SubtopicsListResponse, SubtopicViewModel>(SubtopicProviderService.GetSubtopicsByTopicId(subtopicsRequest)));
        }

        /// <summary>
        /// Loads the subtopics export list.
        /// </summary>
        /// <returns>
        /// Return partial view.
        /// </returns>
        [HttpGet]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSubtopicsExportList(long topicId)
        {
            var subtopicsRequest = new SubtopicsRequest { TopicId = topicId, ShowAll = SessionManager.IsDisplayAllHelpCenterContents };
            ViewBag.IsStep = false;
            var response = SubtopicProviderService.GetSubtopicsByTopicId(subtopicsRequest);
            var exportViewModel = Mapper.Map<ICollection<SubtopicDetail>, ICollection<HelpCenterExportViewModel>>(response.SubtopicsList);
            return PartialView(PartialViewPath.HelpCenterExport, exportViewModel);
        }

        /// <summary>
        /// The export subtopics.
        /// </summary>
        /// <param name="helpCenterExportIds">The help center export ids.</param>
        /// <param name="topicId">The topic identifier.</param>
        /// <returns>
        /// Returns Json result.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult ExportSubtopics(ICollection<long> helpCenterExportIds, long topicId)
        {
            if (helpCenterExportIds != null && helpCenterExportIds.Count > 0)
            {
                var request = new HelpCenterExportRequest { UserId = SessionManager.UserId ?? 0, ShowAll = SessionManager.IsDisplayAllHelpCenterContents, TopicId = topicId};
                request.HelpCenterItems.AddRange(helpCenterExportIds);
                var status = SubtopicProviderService.HelpCenterExport(request);
                return Json(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(true, false, false, TextResources.HelpCenterMailSent) : LightBoxResult.GetResult(false, false, false, TextResources.InvalidData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion
    }
}