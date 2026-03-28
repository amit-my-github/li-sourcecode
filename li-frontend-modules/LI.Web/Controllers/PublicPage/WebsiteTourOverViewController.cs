using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Controllers.PublicPage
{
    /// <summary>
    /// Website tour controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class WebsiteTourOverviewController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The website tour service
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourService;

        /// <summary>
        /// The web content service
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get
            {
                return _websiteTourService ?? (_websiteTourService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _websiteTourService = value; }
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

        #region Actions

        /// <summary>
        /// Rendering website overview.
        /// </summary>
        /// <returns>Return Action result for website overview.</returns> 
        public ActionResult Index()
        {
            var tourViewModel = new WebsiteTourPageViewModel
            {
                Content = WebContentService.GetWebContentByKeys(new List<string> { ContentKey.WebsiteTourOverviewIntroductionText })[ContentKey.WebsiteTourOverviewIntroductionText]

            };
            SessionManager.UnvisitedToursCount = null;
            var response = WebsiteTourService.GetTours();
            WebsiteTourService.UpdateWebsiteTourPageLastVisitedOn(SessionManager.UserId ?? 0);
            if (response != null)
            {
                foreach (var tourCategory in response.Select(x => x.Category))
                {
                    var toursViewModel = new WebsiteTourViewModel
                    {
                        Category = WebsiteTourCategoryTextProvider.GetCategory(tourCategory),
                        MainCategory = tourCategory
                    };
                    tourViewModel.Tours.Add(toursViewModel);
                }
                return View(tourViewModel);
            }
            ActionResult result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return result;
        }

        /// <summary>
        /// Rendering website overview by category.
        /// </summary>
        /// <param name="category">The category</param>
        /// <returns>Return Action result for website overview by category.</returns> 
        public ActionResult GetToursByCategory(string category)
        {
            // Note: If new Category is going to be added, add that category into list of category in RouteConfig.cs too.
            var tourViewModel = new WebsiteTourPageViewModel();
            SessionManager.UnvisitedToursCount = null;
            var response = WebsiteTourService.GetToursByCategory(SessionManager.UserId ?? 0, category);
            if (response != null)
            {
                if (!(CommonFunction.IsUniversityUser() || CommonFunction.IsAlumniCompanyUser()))
                {
                    var websiteTourCodes = new List<string>
                    {
                        WebsiteTourCode.AcademicBookshopBasic,
                        WebsiteTourCode.AcademicBookshop
                    };
                    response = response.Where(x => !websiteTourCodes.Contains(x.Code)).Select(x => x).ToList();
                }
                if (!CommonFunction.IsEnableJustiBotFeature())
                {
                    response = response.Where(x => !string.Equals(WebsiteTourCode.JustiBot, x.Code, StringComparison.OrdinalIgnoreCase)).Select(x => x).ToList();
                }
                var resourceKeyForDescription = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Category_Desc_{0}", category);
                var resourceValueForDescription = TextResourceManager.GetResource(resourceKeyForDescription, CultureManager.GetCurrentUiCultureCode());
                foreach (var tour in response)
                {
                    var resourceKey = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Title_{0}", tour.Code);
                    var resourceValue = TextResourceManager.GetResource(resourceKey, CultureManager.GetCurrentUiCultureCode());
                    var toursViewModel = new WebsiteTourViewModel
                    {
                        Category = WebsiteTourCategoryTextProvider.GetCategory(tour.Category),
                        Code = tour.Code,
                        TourLink = CommonFunction.GetModuleUrl(tour.Code),
                        IsStarted = tour.TourVisitStartDate != null,
                        IsFinished = tour.TourVisitEndDate != null,
                        Title = resourceValue
                    };
                    tourViewModel.Tours.Add(toursViewModel);
                }
                tourViewModel.MainCategory = WebsiteTourCategoryTextProvider.GetCategory(category);
                tourViewModel.Description = resourceValueForDescription;
                return View("Category", tourViewModel);
            }
            ActionResult result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return result;
        }

        /// <summary>
        /// Determines whether tour is enable and  active for the specified website tour code.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        ///   <c>true</c> if tour is active ; otherwise, <c>false</c>.
        /// </returns>
        [HttpGet]
        public ActionResult IsActiveTour(string websiteTourCode)
        {
            return Json(WebsiteTourService.IsActiveTour(websiteTourCode), JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}