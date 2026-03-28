using AutoMapper;
using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using OfficeOpenXml;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// News controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
    public class NewsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The news management service proxy
        /// </summary>
        private INewsManagementServiceProxy _newsManagementService;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The access code service
        /// </summary>
        private IAccessCodeServiceProxy _accessCodeService;

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementServiceProxy;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private IFileWrapper _fileWrapper;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the news management service.
        /// </summary>
        /// <value>
        /// The news management service.
        /// </value>
        public INewsManagementServiceProxy NewsManagementService
        {
            get { return _newsManagementService ?? (_newsManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INewsManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _newsManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get { return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the access code service.
        /// </summary>
        /// <value>
        /// The access code service.
        /// </value>
        public IAccessCodeServiceProxy AccessCodeService
        {
            get { return _accessCodeService ?? (_accessCodeService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _accessCodeService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service proxy.
        /// </summary>
        /// <value>
        /// The user management service proxy.
        /// </value>
        public IUserManagementServiceProxy UserManagementServiceProxy
        {
            get { return _userManagementServiceProxy ?? (_userManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _userManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the file wrapper.
        /// </summary>
        /// <value>
        /// The file wrapper.
        /// </value>
        public IFileWrapper FileWrapper
        {
            get { return _fileWrapper ?? (_fileWrapper = ObjectFactory.Container.GetInstance<IFileWrapper>()); }
            set { _fileWrapper = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for news list page.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns news list view
        /// </returns>
        public ActionResult Index(int? subSiteId)
        {
            var newsViewModel = new NewsViewModel();
            if (IsCompanyAdmin())
            {
                newsViewModel.CompanyName = GetCompanyName();
            }
            else
            {
                newsViewModel.SubSiteId = subSiteId;
                newsViewModel.SubSiteInformation = GetSubSiteInformation();
            }

            return View(newsViewModel);
        }

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>News list</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetNews(NewsListRequest request)
        {
            if (IsCompanyAdmin())
            {
                request.CompanyId = Convert.ToInt32(SessionManager.CompanyId, CultureInfo.InvariantCulture);
                request.IsCompanyMode = true;
            }
            var response = NewsManagementService.GetNews(request);
            var categoies = GetTypes();
            foreach (var news in response.News)
            {
                news.Category = string.IsNullOrWhiteSpace(news.Category) ? string.Empty : categoies.Where(x => string.Equals(x.Value, news.Category, StringComparison.OrdinalIgnoreCase)).Select(x => x.Text).FirstOrDefault();
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the delete light box.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="header">The header.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(int id, string header)
        {
            if (id > 0)
            {
                var newsItemViewModel = new NewsItemViewModel
                {
                    Id = id,
                    Header = header
                };
                return PartialView(PartialViewPath.DeleteNews, newsItemViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the news.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                var status = NewsManagementService.Delete(id, SessionManager.UserId ?? 0);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false, status), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, status), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (id > 0)
            {
                var responseResult = NewsManagementService.GetNewsById(id, SessionManager.UserId ?? 0);
                var newsViewModel = new NewsViewModel();
                if (responseResult != null)
                {
                    if (string.Equals(responseResult.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminNewsAccessDeniedMessage };
                        newsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        newsViewModel.Status = ResponseStatus.NoAccess;
                        return View("CreateEditCompanyNews", newsViewModel);
                    }
                    newsViewModel = Mapper.Map<News, NewsViewModel>(responseResult);
                    newsViewModel.SubSiteInformation = GetSubSiteInformation();
                    if (responseResult.DateAdded != null) newsViewModel.DateAdded = CultureManager.GetShortDate(responseResult.DateAdded.Value);
                    if (IsCompanyAdmin())
                    {
                        return View("CreateEditCompanyNews", newsViewModel);
                    }
                    var customerSegments = GetCustomerSegments();
                    newsViewModel.CompanyType = newsViewModel.CompanyType ?? 0;
                    newsViewModel.Category = newsViewModel.Category ?? string.Empty;
                    newsViewModel.CompanyTypeInformation = new Dictionary<int, string> { { CompanyTypeForNews.AllCompanies, TextResources.AdminNewsCompanyTypeAllCompanies }, { CompanyTypeForNews.AllGovernmentCompanies, TextResources.AdminNewsCompanyTypeAllGovernmentCompanies }, { CompanyTypeForNews.AllUniversities, TextResources.AdminNewsCompanyTypeAllUniversities } };
                    newsViewModel.Categories.AddRange(GetCategories());
                    newsViewModel.LanguageDetails.AddRange(CommonFunction.GetLanguage());
                    newsViewModel.SecurityRoles.AddRange(GetAllSecurityRoles());
                    newsViewModel.CustomerSegments.AddRange(customerSegments);
                    newsViewModel.IsUploadMethod = responseResult.IsUploadMethod;
                    return View("CreateEditNews", newsViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Creates the specified sub site identifier.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns Action result</returns>
        public ActionResult Create(int? subSiteId)
        {
            var newsViewModel = new NewsViewModel
            {
                SubSiteId = subSiteId ?? 0,
                SubSiteInformation = GetSubSiteInformation(),
                ExpiryDays = 28,
                DateAdded = CultureManager.GetShortDate(DateTime.Now),
                IsEnable = true,
                IsSendEmail = true
            };
            if (IsCompanyAdmin())
            {
                return View("CreateEditCompanyNews", newsViewModel);
            }
            var customerSegments = GetCustomerSegments();
            newsViewModel.CompanyType = 0;
            newsViewModel.Category = string.Empty;
            newsViewModel.CompanyTypeInformation = new Dictionary<int, string> { { CompanyTypeForNews.AllCompanies, TextResources.AdminNewsCompanyTypeAllCompanies }, { CompanyTypeForNews.AllGovernmentCompanies, TextResources.AdminNewsCompanyTypeAllGovernmentCompanies }, { CompanyTypeForNews.AllUniversities, TextResources.AdminNewsCompanyTypeAllUniversities } };
            newsViewModel.Categories.AddRange(GetCategories());
            newsViewModel.LanguageDetails.AddRange(CommonFunction.GetLanguage());
            newsViewModel.SecurityRoles.AddRange(GetAllSecurityRoles());
            newsViewModel.CustomerSegments.AddRange(customerSegments);
            return View("CreateEditNews", newsViewModel);
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="newsViewModel">The news view model.</param>
        /// <returns>Returns Action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult Create(int? id, NewsViewModel newsViewModel)
        {
            ActionResult result = null;
            ModelState.Remove("Content");
            var customerSegments = GetCustomerSegments();
            if (ModelState.IsValid)
            {
                var newsDetails = Mapper.Map<NewsViewModel, News>(newsViewModel);
                newsDetails.LoggedInUserId = SessionManager.UserId ?? 0;
                newsViewModel.Id = id;
                newsDetails.SubSiteId = newsViewModel.SubSiteId.HasValue && newsViewModel.SubSiteId.Value == 0 ? null : newsViewModel.SubSiteId;
                if (IsUserAdmin())
                {
                    newsDetails.CompanyId = null;
                }
                newsViewModel.CompanyTypeInformation = new Dictionary<int, string> { { CompanyTypeForNews.AllCompanies, TextResources.AdminNewsCompanyTypeAllCompanies }, { CompanyTypeForNews.AllGovernmentCompanies, TextResources.AdminNewsCompanyTypeAllGovernmentCompanies }, { CompanyTypeForNews.AllUniversities, TextResources.AdminNewsCompanyTypeAllUniversities } };
                newsViewModel.Categories.AddRange(GetCategories());
                newsViewModel.LanguageDetails.AddRange(CommonFunction.GetLanguage());
                newsViewModel.SubSiteInformation = GetSubSiteInformation();
                newsViewModel.CustomerSegments.AddRange(customerSegments);
                if (newsViewModel.File != null && newsViewModel.File.ContentLength > 0)
                {
                    string[] validFileTypes = { FileExtension.Excel };
                    if (validFileTypes.Contains(Path.GetExtension(newsViewModel.File.FileName)?.ToLower(CultureInfo.InvariantCulture)))
                    {
                        var userDetails = GetUserDetails(newsViewModel.File);
                        if (userDetails != null && userDetails.Count > 0)
                        {
                            newsDetails.UserDetails.AddRange(userDetails);
                        }
                    }
                    else
                    {
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminNewsUploadFileValidationMessage };
                        newsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        newsViewModel.SecurityRoles.AddRange(GetAllSecurityRoles());
                        result = View("CreateEditNews", newsViewModel);
                    }
                }
                if (string.IsNullOrWhiteSpace(newsViewModel.EditorContent))
                {
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminNewsContentRequiredMessage };
                    newsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    newsViewModel.SecurityRoles.AddRange(GetAllSecurityRoles());
                    result = View("CreateEditNews", newsViewModel);
                }
                if (result == null)
                {
                    var sanitizer = new HtmlSanitizer();
                    newsDetails.Content = !string.IsNullOrWhiteSpace(newsViewModel.EditorContent) ? sanitizer.Sanitize(newsViewModel.EditorContent) : string.Empty;
                    newsDetails.CompanyType = newsViewModel.CompanyType.HasValue && newsViewModel.CompanyType.Value == 0 ? null : newsViewModel.CompanyType;
                    newsDetails.Category = newsViewModel.Category;
                    result = SaveActionResult(newsViewModel, newsDetails);
                }
            }
            else
            {
                newsViewModel.CompanyTypeInformation = new Dictionary<int, string> { { CompanyTypeForNews.AllCompanies, TextResources.AdminNewsCompanyTypeAllCompanies }, { CompanyTypeForNews.AllGovernmentCompanies, TextResources.AdminNewsCompanyTypeAllGovernmentCompanies }, { CompanyTypeForNews.AllUniversities, TextResources.AdminNewsCompanyTypeAllUniversities } };
                newsViewModel.Categories.AddRange(GetCategories());
                newsViewModel.LanguageDetails.AddRange(CommonFunction.GetLanguage());
                newsViewModel.SubSiteInformation = GetSubSiteInformation();
                newsViewModel.SecurityRoles.AddRange(GetAllSecurityRoles());
                newsViewModel.CustomerSegments.AddRange(customerSegments);
                result = View("CreateEditNews", newsViewModel);
            }
            return result;
        }

        /// <summary>
        /// Companies the news edit.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="newsViewModel">The news view model.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompanyNewsEdit(int? id, NewsViewModel newsViewModel)
        {
            ModelState.Remove("Url");
            ModelState.Remove("StartDate");
            ModelState.Remove("VisibleUpto");
            ModelState.Remove("DeactivationDate");
            ModelState.Remove("Content");
            ModelState.Remove("Category");
            ActionResult result;
            if (ModelState.IsValid)
            {
                var newsDetails = Mapper.Map<NewsViewModel, News>(newsViewModel);
                var sanitizer = new HtmlSanitizer();
                newsDetails.Id = id;
                newsDetails.CreatedBy = SessionManager.UserId;
                newsDetails.CompanyId = SessionManager.CompanyId;
                newsDetails.SubSiteId = newsViewModel.SubSiteId.HasValue && newsViewModel.SubSiteId.Value == 0 ? null : newsViewModel.SubSiteId;
                newsDetails.LoggedInUserId = SessionManager.UserId ?? 0;
                newsDetails.Content = !string.IsNullOrWhiteSpace(newsViewModel.EditorContent) ? sanitizer.Sanitize(newsViewModel.EditorContent) : string.Empty;
                var response = NewsManagementService.Save(newsDetails);
                if (!string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    string message = null;
                    switch (response.Status)
                    {
                        case ResponseStatus.NotFound:
                            message = TextResources.AdminNewsNotFound;
                            break;
                        case ResponseStatus.NoAccess:
                            message = TextResources.AdminNewsAccessDeniedMessage;
                            break;
                        case ResponseStatus.NotificationEmailSentError:
                            message = TextResources.AdminNewsMailSentFailedMessage;
                            break;
                    }
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
                    newsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    newsViewModel.SubSiteInformation = GetSubSiteInformation();
                    result = View("CreateEditCompanyNews", newsViewModel);
                }
                else
                {
                    result = Redirect("~/Administrator/News");
                }
            }
            else
            {
                newsViewModel.SubSiteInformation = GetSubSiteInformation();
                result = View("CreateEditCompanyNews", newsViewModel);
            }
            return result;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Returns all access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public JsonResult GetAccessCodes()
        {
            var accessCodes = AccessCodeService.GetAccessCodes();
            return Json(accessCodes, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether is company admin.
        /// </summary>
        /// <returns>Returns true if company admin else false.</returns>
        private static bool IsCompanyAdmin()
        {
            return UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator });
        }

        /// <summary>
        /// Determines whether is user admin.
        /// </summary>
        /// <returns>Returns true for LI or CMS admin else returns false.</returns>
        private static bool IsUserAdmin()
        {
            return UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator });
        }

        /// <summary>
        /// Gets the name of the company.
        /// </summary>
        /// <returns>Returns company name.</returns>
        private string GetCompanyName()
        {
            return CompanyManagementService.GetCompanyName(Convert.ToInt32(SessionManager.CompanyId, CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Get the sub-site information.
        /// </summary>
        /// <returns>The list of sub-site information.</returns>
        private List<SubSiteInformation> GetSubSiteInformation()
        {
            var subSites = SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator)
                ? NewsManagementService.GetSubSiteAccessByCompanyId(SessionManager.CompanyId ?? 0) as List<SubSiteInformation>
                : SubSiteManager.SubSites.ToList();
            if (subSites == null)
            {
                subSites = new List<SubSiteInformation>();
            }
            if (!string.Equals(subSites[0].Name, TextResources.SelectAllSites, StringComparison.OrdinalIgnoreCase))
            {
                var item = new SubSiteInformation { Name = TextResources.SelectAllSites };
                subSites.Insert(0, item);
            }
            return subSites;
        }

        /// <summary>
        /// Gets all security roles.
        /// </summary>
        /// <returns>Returns all security roles.</returns>
        private ICollection<SecurityRole> GetAllSecurityRoles()
        {
            var securityRoles = new List<SecurityRole>();
            var response = UserManagementServiceProxy.GetAllRoles();
            if (response != null)
            {
                securityRoles.AddRange(response.Select(securityRole => new SecurityRole { Code = securityRole.Code, Name = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", securityRole.Name, securityRole.Code) }));
            }
            return securityRoles;
        }

        /// <summary>
        /// Saves the action result.
        /// </summary>
        /// <param name="newsViewModel">The news view model.</param>
        /// <param name="newsDetails">The news details.</param>
        /// <returns>Return save action result</returns>
        private ActionResult SaveActionResult(NewsViewModel newsViewModel, News newsDetails)
        {
            ActionResult result = null;
            var response = NewsManagementService.Save(newsDetails);
            var message = string.Empty;
            switch (response.Status)
            {
                case ResponseStatus.NotFound:
                    message = TextResources.AdminNewsNotFound;
                    break;
                case ResponseStatus.NotificationEmailSentError:
                    message = TextResources.AdminNewsMailSentFailedMessage;
                    break;
                case ResponseStatus.NoAccess:
                    message = TextResources.AdminNewsAccessDeniedMessage;
                    break;
                case ResponseStatus.InvalidUsers:
                    message = TextResources.AdminNewsUploadFileInvalidUserMessage + response.InvalidUsers;
                    break;
                case ResponseStatus.Success:
                    result = newsViewModel.SubSiteId > 0 ? Redirect("~/Administrator/News?SubSiteId=" + newsViewModel.SubSiteId) : Redirect("~/Administrator/News");
                    break;
            }
            if (!string.IsNullOrWhiteSpace(message))
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
                newsViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                newsViewModel.SubSiteInformation = GetSubSiteInformation();
                result = View("CreateEditNews", newsViewModel);
            }
            return result;
        }

        /// <summary>
        /// Gets the categories.
        /// </summary>
        /// <returns>
        /// Returns news categories. 
        /// </returns>
        private static ICollection<SelectListItem> GetCategories()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Text = TextResources.NewsSelectCategory
                    },
                    new SelectListItem
                    {
                        Text = TextResources.News,
                        Value = NewsCategory.News
                    },
                    new SelectListItem
                    {
                        Text = TextResources.NewsCategoryContent,
                        Value = NewsCategory.Content
                    },
                    new SelectListItem
                    {
                        Text = TextResources.NewsCategoryWebsite,
                        Value = NewsCategory.Website
                    },
                    new SelectListItem
                    {
                        Text = TextResources.NewsCategoryFeatureUpdates,
                        Value = NewsCategory.ReleaseInformation
                    }
                };
        }

        /// <summary>
        /// Gets the types.
        /// </summary>
        /// <returns>
        /// Returns news types.
        /// </returns>
        private static ICollection<SelectListItem> GetTypes()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Text = TextResources.News,
                        Value = NewsCategory.News
                    },
                    new SelectListItem
                    {
                        Text = TextResources.ContentType,
                        Value = NewsCategory.Content
                    },
                    new SelectListItem
                    {
                        Text = TextResources.Website,
                        Value = NewsCategory.Website
                    },
                    new SelectListItem
                    {
                        Text = TextResources.ReleaseInformation,
                        Value = NewsCategory.ReleaseInformation
                    }
                };
        }

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns>
        /// Returns customer segments data
        /// </returns>
        private ICollection<CustomerSegment> GetCustomerSegments()
        {
            var customerSegments = new List<CustomerSegment>();
            var response = CompanyManagementService.GetCustomerSegments();
            if (response != null)
            {
                foreach (var segment in response.Select(customerSegment => new CustomerSegment
                {
                    Id = customerSegment.Id,
                    Name = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", customerSegment.Name, customerSegment.CustomerSegmentUnitName)
                }))
                    customerSegments.Add(segment);
            }
            return customerSegments;
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>Get uploaded user details</returns>
        private static ICollection<UserDetail> GetUserDetails(HttpPostedFileBase file)
        {
            var userDetails = new List<UserDetail>();
            var dataTable = ReadExcelFile(file);
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    if (!dataRow.IsNull("UserId") && !dataRow.IsNull("Email"))
                    {
                        var userDetail = new UserDetail
                        {
                            UserId = Convert.ToInt32(dataRow["UserId"], CultureInfo.InvariantCulture),
                            Email = Convert.ToString(dataRow["Email"], CultureInfo.InvariantCulture)
                        };
                        userDetails.Add(userDetail);
                    }
                }
            }
            return userDetails;
        }

        /// <summary>
        /// Reads the excel file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>Return data table from xlsx file</returns>
        private static DataTable ReadExcelFile(HttpPostedFileBase file)
        {
            var package = new ExcelPackage(file.InputStream);
            var workSheet = package.Workbook.Worksheets.First();
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("UserId");
            table.Columns.Add("Email");
            for (var rowNumber = 2; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
            {
                var row = workSheet.Cells[rowNumber, 1, rowNumber, workSheet.Dimension.End.Column];
                var newRow = table.NewRow();
                foreach (var cell in row)
                {
                    newRow[cell.Start.Column - 1] = cell.Text;
                }
                table.Rows.Add(newRow);
            }
            return table;
        }

        #endregion
    }
}