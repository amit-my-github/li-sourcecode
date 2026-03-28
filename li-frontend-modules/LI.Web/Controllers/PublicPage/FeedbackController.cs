using AutoMapper;
using LI.Model.BusinessModel.Content;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System.Collections.Generic;
using System.Web.Mvc;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.Web.Controllers.PublicPage
{
    /// <summary>
    /// Feedback controller class
    /// </summary>
    public class FeedbackController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The ifeedback service proxy
        /// </summary>
        private IFeedbackServiceProxy _feedbackService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the feedback service proxy.
        /// </summary>
        /// <value>
        /// feedback service proxy.
        /// </value>
        public IFeedbackServiceProxy FeedbackService
        {
            get
            {
                return _feedbackService ?? (_feedbackService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeedbackServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _feedbackService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Rendering Feedback view
        /// </summary>
        /// <returns>Return Action result for Feedback.</returns>
        public ActionResult Index()
        {
            return View(InitializeFeedbackViewModel());
        }

        /// <summary>
        /// Submit event of Feedback view..
        /// </summary>
        /// <param name="model">The feedback view model.</param>
        /// <returns>Return Action result for Feedback.</returns>
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(FeedbackViewModel model)
        {
            ActionResult feedbackActionResult;
            if (ModelState.IsValid)
            {
                var feedback = Mapper.Map<FeedbackViewModel, Feedback>(model);
                feedback.CompanyId = SessionManager.CompanyId;
                feedback.EmailTemplateData = new EmailTemplate
                {
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                };
                FeedbackService.SendFeedback(feedback);
                ModelState.Clear();
                model = new FeedbackViewModel();
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
                model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                model.FrontEndActionMessageViewModel.Message = TextResources.FeedbackSuccessfulSubmissionSub;
                model.FrontEndActionMessageViewModel.MessageType = MessageType.Success;
                SetViewDataAndViewBag();
                feedbackActionResult = View(model);
            }
            else
            {
                feedbackActionResult = View(InitializeFeedbackViewModel());
            }
            return feedbackActionResult;
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Initializes the feedback view model.
        /// </summary>
        /// <returns>Return Feedback ViewModel</returns>
        private FeedbackViewModel InitializeFeedbackViewModel()
        {
            var feedbackViewModel = new FeedbackViewModel();
            if (SessionManager.UserId.HasValue)
            {
                feedbackViewModel.Name = SessionManager.UserFullName;
                feedbackViewModel.Email = SessionManager.UserEmailAddress;
            }
            SetViewDataAndViewBag();
            return feedbackViewModel;
        }

        /// <summary>
        /// Sets the view data and view bag.
        /// </summary>
        private void SetViewDataAndViewBag()
        {
            ViewData.Add(GeneralViewDataKeyName.FeedbackContentKey, FeedbackService.GetContent(SubSiteCode, SessionManager.CompanyId ?? 0));
            ViewBag.FeedbackType = GetFeedbackType();
        }

        /// <summary>
        /// Gets the type of the feedback.
        /// </summary>
        /// <returns>Return List of SelectListItem</returns>
        private static List<SelectListItem> GetFeedbackType()
        {
            var listItems = new List<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = TextResources.ContactTypeSupportRequestType,
                            Value = TextResources.ContactTypeSupportRequestType,
                            Selected = true
                        },
                    new SelectListItem
                        {
                            Text = TextResources.ContactTypeChange,
                            Value = TextResources.ContactTypeChange
                        },
                    new SelectListItem
                        {
                            Text = TextResources.Other,
                            Value = TextResources.Other
                        }
                };
            return listItems;
        }

        #endregion
    }
}