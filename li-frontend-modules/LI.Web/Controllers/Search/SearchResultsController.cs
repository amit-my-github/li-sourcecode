using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Search
{
    /// <summary>
    /// Search result controller
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class SearchResultsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The result service proxy
        /// </summary>
        private IResultServiceProxy _resultService;

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public IResultServiceProxy ResultService
        {
            get
            {
                return _resultService ?? (_resultService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IResultServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _resultService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _userManagementService = value; }
        }
        
        #endregion

        #region Actions
        
        /// <summary>
        /// Prints the search result.
        /// </summary>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult PrintResult()
        {
            return PartialView(PartialViewPath.PrintResult);
        }

        /// <summary>
        /// open Copy  document information light box.
        /// </summary>
        /// <param name="docTitle">The document title.</param>
        /// <param name="docUrl">The document URL.</param>
        /// <returns>
        /// Returns Copy  document information  view
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult CopyDocumentInfo(string docTitle, string docUrl)
        {
            var model = new CopyDocumentInfoViewModel
            {
                Title = docTitle,
                Url = WebsiteUrlManager.WebsiteBaseAddress + docUrl
            };
            return PartialView(PartialViewPath.CopyDocumentInfo, model);
        }
        
        /// <summary>
        /// Automatics the complete user department list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Return list of User Department
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AutoCompleteUserDepartmentList(string query, string dossierType)
        {
            AutoCompleteResultsAdvance result = null;
            if (SessionManager.UserId.HasValue && SessionManager.CompanyId.HasValue && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var suggestionsEmailList = UserManagementService.GetUserAndDepartmentList(query, SessionManager.UserId.Value, dossierType);
                var autoCompleteSuggestionlist = new List<Model.AutoCompleteSuggestion>();
                if (suggestionsEmailList != null)
                {
                    autoCompleteSuggestionlist.AddRange(suggestionsEmailList.Select(items => new Model.AutoCompleteSuggestion
                    {
                        Value = items.Text,
                        Data = items.Value,
                        ItemType = items.ItemType,
                        UserStatus = items.UserStatus,
                        Email = items.Email,
                        DisplayText = items.DisplayText
                    }));
                }
                result = new AutoCompleteResultsAdvance
                {
                    Query = query,
                    Suggestions = autoCompleteSuggestionlist
                };
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Validate the bulk user email list for shared dossier/alert/customfillter.
        /// </summary>
        /// <param name="validateBulkUserListViewModel">Type of the dossier.</param>
        /// <returns>
        /// Return valid userdetail list and invalid email list.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ValidateBulkUsersEmails(ValidateBulkUserListViewModel validateBulkUserListViewModel)
        {
            if (validateBulkUserListViewModel != null)
            {
                ValidateBulkUsersEmailResults result = null;
                {
                    if (SessionManager.UserId != null)
                    {
                        var request = GetValidateUserEmailsRequest(validateBulkUserListViewModel.UserEmails, SessionManager.UserId.Value, validateBulkUserListViewModel.DossierType);
                        var responseResult = UserManagementService.GetValidatedUsers(request);
                        if (responseResult != null)
                        {
                            result = new ValidateBulkUsersEmailResults();
                            result.ValidEmails.AddRange(responseResult.ValidEmails);
                            result.InvalidEmails.AddRange(responseResult.InvalidEmails);
                            if (responseResult.ValidBulkEmailResponse != null)
                            {
                                result.ValidUserDetails.AddRange(responseResult.ValidBulkEmailResponse.Select(items => new ValidateUserFromEmail
                                {
                                    UserId = items.UserId,
                                    FullName = items.FullName,
                                    Email = items.Email
                                }).ToList());
                            }
                        }
                    }
                }
                return new JsonNetActionResult(result);
            }
            return new JsonNetActionResult(false);
        }

        /// <summary>
        /// Auto complete text search suggestions.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of auto complete text search suggestions.
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult TextSearchAutoCompleteSuggestions(string query)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(query);
            var result = new TextSearchAutoCompleteResults
            {
                Query = query
            };
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autoCompleteSuggestionRequest = new AutoCompleteSuggestionRequest
                {
                    SearchText = safeQuery,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    IsSourceRequest = false
                };
                var textSearchAutocompleteGroups = Mapper.Map<ICollection<AutoCompleteGroup>, ICollection<TextSearchAutoCompleteGroup>>(ResultService.GetTextSearchAutoCompleteSuggestions(autoCompleteSuggestionRequest));
                if (textSearchAutocompleteGroups?.Count > 0)
                {
                    foreach (var textSearchAutocompleteGroup in textSearchAutocompleteGroups)
                    {
                        textSearchAutocompleteGroup.Label = !string.Equals(textSearchAutocompleteGroup.Name, AutoCompleteCategory.Thesaurus, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "TextSearch_AutoComplete_Group_{0}", textSearchAutocompleteGroup.Name), UiCultureCode) : string.Empty;
                    }
                    result.Suggestions.AddRange(textSearchAutocompleteGroups);
                }
            }
            return new JsonNetActionResult(result);
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the validate user emails request.
        /// </summary>
        /// <param name="userEmails">The user emails.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>returns validate user emails request.</returns>
        private static ValidateUserEmailsRequest GetValidateUserEmailsRequest(ICollection<string> userEmails, int userId, string dossierType)
        {
            var request = new ValidateUserEmailsRequest {UserId = userId, DossierType = dossierType};
            request.UserEmails.AddRange(userEmails);
            return request;
        }

        #endregion
    }
}

