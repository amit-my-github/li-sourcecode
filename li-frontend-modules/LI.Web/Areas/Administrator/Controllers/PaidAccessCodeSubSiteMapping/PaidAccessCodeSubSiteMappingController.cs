using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.PaidAccessCodeSubSiteMapping
{
    /// <summary>
    /// Paid access code sub site mapping controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class PaidAccessCodeSubSiteMappingController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The access code sub site mapping management service
        /// </summary>
        private IAccessCodeSubSiteMappingManagementServiceProxy _accessCodeSubSiteMappingManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the access code sub site mapping management service.
        /// </summary>
        /// <value>
        /// The access code sub site mapping management service.
        /// </value>
        public IAccessCodeSubSiteMappingManagementServiceProxy AccessCodeSubSiteMappingManagementService
        {
            get
            {
                return _accessCodeSubSiteMappingManagementService ?? (_accessCodeSubSiteMappingManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _accessCodeSubSiteMappingManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// Default action method.
        /// </returns>
        [HttpGet]
        public ActionResult Index()
        {
            var accessCodeSubSiteMappingViewModel = new AccessCodeSubSiteMappingViewModel
            {
                FilterOptions = GetFilterOptions(),
                DefaultFilterOption = AccessCodeSubSiteMappingFilterOptions.Publisher
            };
            return View(accessCodeSubSiteMappingViewModel);
        }

        /// <summary>
        /// Automatics the complete list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="filterOption">The filter option.</param>
        /// <returns>
        /// Returns publisher/title/accesscode list.
        /// </returns>
        public ActionResult AutoCompleteList(string query, string filterOption)
        {
            ICollection<string> suggestionsList = null;
            if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                suggestionsList = AccessCodeSubSiteMappingManagementService.GetPublisherNameForAutoComplete(query);
            }
            else if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.Title, StringComparison.OrdinalIgnoreCase))
            {
                suggestionsList = AccessCodeSubSiteMappingManagementService.GetDisplayCodesForAutoComplete(query);
            }
            else if (string.Equals(filterOption, AccessCodeSubSiteMappingFilterOptions.AccessCode, StringComparison.OrdinalIgnoreCase))
            {
                suggestionsList = AccessCodeSubSiteMappingManagementService.GetAccessCodeForAutoComplete(query);
            }
            var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
            if (suggestionsList != null)
            {
                autoCompleteSuggestionlist.AddRange(suggestionsList.Select(items => new AutoCompleteSuggestion
                {
                    Value = items,
                    Data = items
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = autoCompleteSuggestionlist
            };
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the paid access code sub site mapping data.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns paid access code sub-site mapping list.
        /// </returns>
        [HttpGet]
        public ActionResult GetPaidAccessCodeSubSiteMappingData(string filterOption, string filterText)
        {
            var response = Mapper.Map<ICollection<AccessCodeSubSiteMappingDetail>, ICollection<AccessCodeSubSiteMappingDetailViewModel>>(AccessCodeSubSiteMappingManagementService.GetPaidAccessCodeSubSiteMappingDetails(filterOption, filterText));
            return Json(new { response }, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the specified access code sub site mapping request view model.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequestViewModel">The access code sub site mapping request view model.</param>
        /// <returns>
        /// Return paid access code subsite mapping view.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(AccessCodeSubSiteMappingRequestViewModel accessCodeSubSiteMappingRequestViewModel)
        {
            string status = string.Empty;
            if (accessCodeSubSiteMappingRequestViewModel != null)
            {
                accessCodeSubSiteMappingRequestViewModel.LoggedInUserId = SessionManager.UserId ?? 0;
                status = AccessCodeSubSiteMappingManagementService.Save(Mapper.Map<AccessCodeSubSiteMappingRequestViewModel, AccessCodeSubSiteMappingRequest>(accessCodeSubSiteMappingRequestViewModel));
            }
            return Json(status, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the filter options.
        /// </summary>
        /// <returns>
        /// Returns default filer option list.
        /// </returns>
        private static ICollection<SelectListItem> GetFilterOptions()
        {
            return new Collection<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = TextResources.Publisher,
                            Value = AccessCodeSubSiteMappingFilterOptions.Publisher
                        },
                    new SelectListItem
                        {
                            Text = TextResources.Sources,
                            Value = AccessCodeSubSiteMappingFilterOptions.Title
                        },
                        new SelectListItem
                        {
                            Text = TextResources.AccessCode,
                            Value = AccessCodeSubSiteMappingFilterOptions.AccessCode
                        }
                };
        }

        #endregion
    }
}