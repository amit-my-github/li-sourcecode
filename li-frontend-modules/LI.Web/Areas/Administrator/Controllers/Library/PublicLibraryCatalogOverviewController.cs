using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Web.Controllers.Search;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Model;
using LI.Web.ViewModel.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Public library catalog overview controller class
    /// </summary>
    /// <seealso cref="Controller" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LibraryCatalogPublicPageAdministrator })]
    public class PublicLibraryCatalogOverviewController : BaseController
    {

        #region Actions

        /// <summary>
        /// Entry point action method
        /// </summary>
        /// <returns>Return public library catalog overview page</returns>
        public ActionResult Index(SearchRequest request)
        {
            ViewBag.PublicLibraryCatalogAdmin = true;
            var searchViewModel = new SearchViewModel
            {
                NavigationLabels = new Collection<KeyValuePair<string, string>>(),
                IsDocumentVisitedLogEnabled = CommonFunction.IsLogVisitedDocumentAndSource()
            };
            searchViewModel.NavigationLabels.AddRange(SearchController.GetNavigationLabels());
            var searchRequestViewModel = new SearchRequestViewModel
            {
                SearchType = Core.General.WebConstants.SearchType.LibraryCatalog,
                IsPublicLibraryCatalogOverviewRequest = true
            };
            if (request != null)
            {
                searchRequestViewModel.SearchText = request.SearchText;
                searchRequestViewModel.Filters.AddRange(request.Filters);
                searchRequestViewModel.ExcludedFilters.AddRange(request.ExcludedFilters);
                searchRequestViewModel.Sort = !string.IsNullOrWhiteSpace(request.Sort) ? request.Sort : TextSearchSortOrder.RelevanceDesc;
            }
            searchViewModel.SearchRequest = searchRequestViewModel;
            return View("~/Views/Search/Index.cshtml", searchViewModel);
        }

        #endregion
        
    }
}