using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.General;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;


namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Expiry Cache Controller Class
    /// </summary>
    [AllowAnonymous]
    public class ExpiryCacheController : BaseController
    {
        #region Member variables

        /// <summary>
        ///The expiry cache service proxy
        /// </summary>
        private IExpiryCacheServiceProxy _expiryCacheService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the expiry cache service.
        /// </summary>
        /// <value>
        /// The expiry cache service.
        /// </value>
        public IExpiryCacheServiceProxy ExpiryCacheService
        {
            get
            {
                return _expiryCacheService ?? (_expiryCacheService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExpiryCacheServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _expiryCacheService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default method for Expiry cache page
        /// </summary>
        /// <returns>Expiry cache view </returns>
        public ActionResult Index(string token, string op)
        {
            var expiryCacheModel = new ExpiryCacheViewModel();
            if (string.IsNullOrWhiteSpace(token))
            {
                expiryCacheModel.PageType = ExpiryCachePageType.EnterUserToken;
            }
            else
            {
                var userToken = AppSettingManager.ExpiryCacheToken;
                if (string.Equals(token, userToken, StringComparison.Ordinal))
                {
                    if (!string.IsNullOrWhiteSpace(op) && string.Equals(op, CommonConstants.ExpireObjects, StringComparison.OrdinalIgnoreCase))
                    {
                        expiryCacheModel = SetCacheItems(expiryCacheModel);
                        expiryCacheModel.PageType = ExpiryCachePageType.ExpireDifferentCache;
                    }
                    else
                    {
                        ClearCacheVariables();
                        expiryCacheModel.PageType = ExpiryCachePageType.ExpiredCacheList;
                    }
                }
                else
                {
                    expiryCacheModel.PageType = ExpiryCachePageType.EnterUserToken;
                }
            }
            return View(expiryCacheModel);
        }

        /// <summary>
        /// Post Event of Index Method
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ExpiryCacheViewModel model)
        {
            if (ModelState.IsValid)
            {
                var expiryCacheModel = new ExpiryCacheViewModel();
                if (string.IsNullOrWhiteSpace(model?.Token))
                {
                    expiryCacheModel.PageType = ExpiryCachePageType.EnterUserToken;
                }
                else
                {
                    var userToken = AppSettingManager.ExpiryCacheToken;
                    if (string.Equals(model.Token, userToken, StringComparison.Ordinal))
                    {
                        ClearCacheVariables();
                        expiryCacheModel.PageType = ExpiryCachePageType.ExpiredCacheList;
                    }
                    else
                    {
                        expiryCacheModel.PageType = ExpiryCachePageType.EnterUserToken;
                    }
                }
                return View(expiryCacheModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Method to clear  access code config cache
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns status and message 
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearAccessCodeConfig(ExpiryCacheViewModel model)
        {
            ActionResult accessCodeConfigActionResult;
            if (ModelState.IsValid)
            {
                string actionMessage;
                if (model != null && !model.IsAllCompany && model.CompanyId.HasValue && model.CompanyId.Value > 0)
                {
                    actionMessage = ExpiryCacheService.ClearInternalKnowhowConfigCache(model.CompanyId.Value) ? TextResources.ExpiryCacheSelectedCacheCleared : TextResources.ExpiryCacheAlreadyCleared;
                }
                else
                {
                    ExpiryCacheService.ClearInternalKnowhowConfigCacheForAllCompany();
                    actionMessage = TextResources.ExpiryCacheCacheCleared;
                }
                accessCodeConfigActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, false, actionMessage), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                accessCodeConfigActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return accessCodeConfigActionResult;
        }

        /// <summary>
        /// Method to clear Custom Cache
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Action message
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearCustomCache(ExpiryCacheViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model?.CustomCache != null && model.CustomCache.Any())
                {
                    var actions = new Dictionary<string, Action>
                    {
                        {CommonConstants.LoggingCache, ExpiryCacheService.ExpireLoggingCache},
                        {CommonConstants.PublisherSamlData, ExpiryCacheService.ExpirePublisherSsoSamlCache},
                        {CommonConstants.FallbackStatus, ExpiryCacheService.ExpireFallbackCache},
                        {CommonConstants.AllAccessCodeCache, ExpiryCacheService.ExpireAllAccessCodeCache},
                        {CommonConstants.PublisherCodeMapping, ExpiryCacheService.ExpirePublisherCodeMappingCache},
                        {CommonConstants.ContentTextCache, ExpiryCacheService.ExpireContentCache},
                        {CommonConstants.SiteStatisticsScriptCache, ExpiryCacheService.ExpireSiteStatisticsCache},
                        {CommonConstants.EmailPlaceholderCache, ExpiryCacheService.ExpireEmailPlaceholderCache},
                        {CommonConstants.EmailTemplateCache, ExpiryCacheService.ExpireEmailTemplateCache},
                        {CommonConstants.ApplicationSettingCache, ExpiryCacheService.ExpireApplicationSettingCache},
                        {CommonConstants.SiteInformationCache, ExpiryCacheService.ExpireSiteInformationCache},
                        {CommonConstants.DocumentUrlFallbackCache, ExpiryCacheService.ExpireDocumentUrlFallbackCache},
                        {CommonConstants.ExcludedSourcesSolrFilterCache, ExpiryCacheService.ExpireExcludedSourcesSolrFilterCache},
                        {CommonConstants.PublisherAndPublicationUsageLogCache, ExpiryCacheService.ExpireUsageLogPublisherAndPublicationCache}
                    };
                    foreach (var item in model.CustomCache)
                    {
                        if (actions.ContainsKey(item.Key))
                        {
                            actions[item.Key].Invoke();
                        }
                    }
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false, TextResources.ExpiryCacheSelectedCacheCleared), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                return Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Method to clear access code filter caching
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Action status and message
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearAccessCodeFilter(ExpiryCacheViewModel model)
        {
            ActionResult accessCodeFilter;
            if (ModelState.IsValid)
            {
                string actionMessage;
                if (model != null && !model.IsAllCompany && model.CompanyId.HasValue && model.CompanyId.Value > 0)
                {
                    ExpiryCacheService.ExpireAccessCodeFilterCache(model.CompanyId.Value);
                    actionMessage = TextResources.ExpiryCacheSelectedCacheCleared;
                }
                else
                {
                    ExpiryCacheService.ExpireAllAccessCodeFilterCache();
                    actionMessage = TextResources.ExpiryCacheCacheCleared;
                }
                accessCodeFilter = Json(Core.Results.LightBoxResult.GetResult(true, false, false, actionMessage), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                accessCodeFilter = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return accessCodeFilter;
        }

        /// <summary>
        /// Method to clear excluded public source access filter caching
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Action status and message
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearExcludedPublicSourceAccessFilter(ExpiryCacheViewModel model)
        {
            ActionResult excludedPublicSourceAccessFilter;
            if (ModelState.IsValid)
            {
                string actionMessage;
                if (model != null && !model.IsAllCompany && model.CompanyId.HasValue && model.CompanyId.Value > 0)
                { 
                    ExpiryCacheService.ExpireExcludedPublicSourceAccessFilterCache(model.CompanyId.Value);
                    actionMessage = TextResources.ExpiryCacheSelectedCacheCleared;
                }
                else
                {
                    ExpiryCacheService.ExpireAllExcludedPublicSourceAccessFilterCache();
                    actionMessage = TextResources.ExpiryCacheCacheCleared;
                }
                excludedPublicSourceAccessFilter = Json(Core.Results.LightBoxResult.GetResult(true, false, false, actionMessage), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                excludedPublicSourceAccessFilter = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return excludedPublicSourceAccessFilter;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the cache items.
        /// </summary>
        /// <param name="expiryCacheModel">The expiry cache model.</param>
        /// <returns>
        /// Returns Expiry cache view model
        /// </returns>
        private static ExpiryCacheViewModel SetCacheItems(ExpiryCacheViewModel expiryCacheModel)
        {
            if (expiryCacheModel == null)
            {
                expiryCacheModel = new ExpiryCacheViewModel();
            }
            var bindCustomCacheItems = new Dictionary<string, bool>
            {
                {CommonConstants.LoggingCache, false},
                {CommonConstants.PublisherSamlData, false},
                {CommonConstants.FallbackStatus, false},
                {CommonConstants.AllAccessCodeCache, false},
                {CommonConstants.PublisherCodeMapping, false},
                {CommonConstants.ContentTextCache, false},
                {CommonConstants.SiteStatisticsScriptCache, false},
                {CommonConstants.EmailPlaceholderCache, false},
                {CommonConstants.EmailTemplateCache, false},
                {CommonConstants.ApplicationSettingCache, false},
                {CommonConstants.SiteInformationCache, false},
                {CommonConstants.DocumentUrlFallbackCache, false},
                {CommonConstants.ExcludedSourcesSolrFilterCache, false},
                {CommonConstants.PublisherAndPublicationUsageLogCache, false}
            };
            expiryCacheModel.CustomCache = bindCustomCacheItems;
            return expiryCacheModel;
        }

        /// <summary>
        /// Removes the cache variables.
        /// </summary>
        private void ClearCacheVariables()
        {
            ControllerContext.HttpContext.Response.Cache.SetExpires(DateTime.Now.AddSeconds(2));
            ExpiryCacheService.ClearPublisherSsoCache();
            TextResourceManager.Clear();
        }

        #endregion
    }
}
