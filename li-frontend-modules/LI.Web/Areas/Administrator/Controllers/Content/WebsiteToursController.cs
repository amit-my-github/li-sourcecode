using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.Resources.Localization;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Website Tours Controller
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class WebsiteToursController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the website tour service proxy.
        /// </summary>
        /// <value>
        /// The website tour service proxy.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourServiceProxy
        {
            get
            {
                return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _websiteTourServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>Returns View</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <returns>
        /// Returns the list of website tours
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetWebsiteTours(int startOffset)
        {
            var response = WebsiteTourServiceProxy.GetWebsiteTours(startOffset);
            foreach (var tour in response.WebsiteTours)
            {
                var resourceKey = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Title_{0}", tour.Code);
                var resourceValue = TextResourceManager.GetResource(resourceKey, CultureManager.GetCurrentUiCultureCode());
                var resourceKeyForDescription = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Description_{0}", tour.Code);
                var resourceValueForDescription = TextResourceManager.GetResource(resourceKeyForDescription, CultureManager.GetCurrentUiCultureCode());
                tour.CategoryText = WebsiteTourCategoryTextProvider.GetCategory(tour.Category);
                tour.Title = resourceValue;
                tour.Description = resourceValueForDescription;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the edit website tour light box.
        /// </summary>
        /// <param name="websiteToursSettingViewModel">The website tours setting view model.</param>
        /// <returns>Returns the partial view EditWebsiteTour</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadEditWebsiteTourLightBox(WebsiteToursSettingViewModel websiteToursSettingViewModel)
        {
            if (websiteToursSettingViewModel != null)
            {
                var resourceKey = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Title_{0}", websiteToursSettingViewModel.Code);
                var resourceValue = TextResourceManager.GetResource(resourceKey, CultureManager.GetCurrentUiCultureCode());
                var resourceKeyForDescription = string.Format(CultureInfo.InvariantCulture, "WebsiteTour_Description_{0}", websiteToursSettingViewModel.Code);
                var resourceValueForDescription = TextResourceManager.GetResource(resourceKeyForDescription, CultureManager.GetCurrentUiCultureCode());
                websiteToursSettingViewModel.GetWebsiteTourCategories.AddRange(WebsiteTourCategoryTypes());
                websiteToursSettingViewModel.Title = resourceValue;
                websiteToursSettingViewModel.Description = resourceValueForDescription;
                return PartialView(PartialViewPath.EditWebsiteTour, websiteToursSettingViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the website tour.
        /// </summary>
        /// <param name="websiteToursSettingViewModel">The website tours setting view model.</param>
        /// <returns>
        /// Returns the status weather the given data saved successfully
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveWebsiteTour(WebsiteToursSettingViewModel websiteToursSettingViewModel)
        {
            if (websiteToursSettingViewModel != null)
            {
                var websiteTourRequest = new WebsiteTour
                {
                    Id = websiteToursSettingViewModel.Id,
                    Code = websiteToursSettingViewModel.Code,
                    StartDate = websiteToursSettingViewModel.StartDate,
                    IsNewFeature = websiteToursSettingViewModel.IsNewFeature,
                    AutoTrigger = websiteToursSettingViewModel.AutoTrigger,
                    IsEnabled = websiteToursSettingViewModel.IsEnabled,
                    Category = websiteToursSettingViewModel.Category,
                    LogOnUserId = SessionManager.UserId.HasValue ? SessionManager.UserId.Value : 0,
                    SortingPriority = websiteToursSettingViewModel.SortingPriority
                };
                var status = WebsiteTourServiceProxy.Update(websiteTourRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = status }), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the type of the website tour.
        /// </summary>
        /// <returns>Returns List of website tour category type</returns>
        private static ICollection<SelectListItem> WebsiteTourCategoryTypes()
        {
            return new Collection<SelectListItem>
            {
                new SelectListItem
                    {
                        Text = WebsiteTourCategoryTextProvider.GetCategory(WebsiteTourCategory.General),
                        Value = WebsiteTourCategory.General
                    },
                new SelectListItem
                    {
                        Text = WebsiteTourCategoryTextProvider.GetCategory(WebsiteTourCategory.Search),
                        Value = WebsiteTourCategory.Search
                    },
                new SelectListItem
                    {
                        Text = WebsiteTourCategoryTextProvider.GetCategory(WebsiteTourCategory.Dossiers),
                        Value = WebsiteTourCategory.Dossiers
                    },
                new SelectListItem
                    {
                        Text = WebsiteTourCategoryTextProvider.GetCategory(WebsiteTourCategory.Alerts),
                        Value = WebsiteTourCategory.Alerts
                    },
                new SelectListItem
                    {
                        Text = WebsiteTourCategoryTextProvider.GetCategory(WebsiteTourCategory.Sources),
                        Value = WebsiteTourCategory.Sources
                    }
            };
        }

        #endregion
    }
}