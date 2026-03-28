using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.HelpCenter;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Resources;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{

    /// <summary>
    /// Help center feedback controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class HelpCenterFeedbackController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The help center service proxy
        /// </summary>
        private IHelpCenterFeedbackServiceProxy _feedbackService;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company management service proxy.
        /// </summary>
        /// <value>
        /// The company management service proxy.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementServiceProxy ?? (_companyManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set
            {
                _companyManagementServiceProxy = value;
            } 
        }


        /// <summary>Gets or sets the feedback service.</summary>
        /// <value>The feedback service.</value>
        public IHelpCenterFeedbackServiceProxy FeedbackService
        {
            get => _feedbackService ?? (_feedbackService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHelpCenterFeedbackServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            set => _feedbackService = value;
        }

        #endregion

        #region Action

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>Return view.</returns>
        public ActionResult Index()
        {
            var feedbackViewModel = new FeedbackViewModel();
            feedbackViewModel.Companies.AddRange(GetCompanies());
            feedbackViewModel.FeedbackType.AddRange(new List<SelectListItem> {new SelectListItem {Text = TextResources.FeedbackTypeHappy, Value = "true"}, new SelectListItem {Text = TextResources.FeedbackTypeUnhappy, Value = "false"}});
            feedbackViewModel.FeedbackSort.AddRange(new List<SelectListItem>
            {
                new SelectListItem{Text = TextResources.FeedbackDate, Value = FeedbackListSortOrder.FeedbackDate},
                new SelectListItem{Text = TextResources.FeedbackUserEmailAddress, Value = FeedbackListSortOrder.EmailAddress},
                new SelectListItem{Text = TextResources.FeedbackType, Value = FeedbackListSortOrder.FeedbackType},
            });
            return View(feedbackViewModel);
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <returns>
        /// Returns companies
        /// </returns>
        private ICollection<SelectListItem> GetCompanies()
        {
            return CompanyManagementService.GetCompanies().Select(companies => new SelectListItem
            {
                Text = companies.CompanyName,
                Value = companies.CompanyId.ToString(CultureInfo.InvariantCulture),
            }).ToList();
        }

        /// <summary>
        /// Gets the feedback.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the feedback.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetFeedback(FeedbackListRequestViewModel request)
        {
            if (request != null)
            {
                var feedbackListRequest = Mapper.Map<FeedbackListRequestViewModel, FeedbackListRequest>(request);
                var response = FeedbackService.GetFeedback(feedbackListRequest);
                return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }
        
        #endregion

    }
}
