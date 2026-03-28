using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template manager class
    /// </summary>
    public class HomepageTemplateManager : BusinessBase, IHomepageTemplateManager
    {
        #region Member variables

        /// <summary>
        /// Awareness widget repository
        /// </summary>
        private readonly IHomepageTemplateRepository _homepageTemplateRepository;

        /// <summary>
        /// The homepage template widget position repository
        /// </summary>
        private readonly IHomepageTemplateWidgetPositionRepository _homepageTemplateWidgetPositionRepository;

        /// <summary>
        /// Appuser repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateRepository">The homepage template repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="homepageTemplateWidgetPositionRepository">The homepage widget repository.</param>
        public HomepageTemplateManager(string subSiteCode, IHomepageTemplateRepository homepageTemplateRepository, IAppUserRepository appUserRepository, IHomepageTemplateWidgetPositionRepository homepageTemplateWidgetPositionRepository)
        {
            _homepageTemplateRepository = homepageTemplateRepository;
            _homepageTemplateWidgetPositionRepository = homepageTemplateWidgetPositionRepository;
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage template list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of homepage template for particular company
        /// </returns>
        public ICollection<HomepageTemplateResponse> GetHomepageTemplateListByCompanyId(int companyId)
        {
            var result = _homepageTemplateRepository.GetHomepageTemplateListByCompanyId(companyId);
            var responseData = new List<HomepageTemplateResponse>();
            if (result.HasItem())
            {
                foreach (var homepageTemplateResponse in result)
                {
                    var homepageTemplate = new HomepageTemplateResponse { Id = homepageTemplateResponse.Id, TemplateName = homepageTemplateResponse.TemplateName, SharingType = homepageTemplateResponse.SharingType, IsShowThreeColumnsOnPhp = homepageTemplateResponse.IsShowThreeColumnsOnPhp };
                    homepageTemplate.SharingList.AddRange(HomepageTemplateSharingList(homepageTemplate.Id));
                    responseData.Add(homepageTemplate);
                }
            }
            return responseData;
        }



        /// <summary>
        /// Loads the shared homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns homepage template response model class
        /// </returns>
        public HomepageTemplateResponse LoadSharedHomepageTemplate(int homepageTemplateId, int companyId)
        {
            var responseData = new HomepageTemplateResponse();
            var isValidTemplate = IsValidTemplate(companyId, homepageTemplateId);
            if (!isValidTemplate)
            {
                responseData.Status = ResponseStatus.NoAccess;
            }
            else
            {
                var homepageTemplate = _homepageTemplateRepository.GetHomepageTemplateDetails(homepageTemplateId, companyId);
                if (homepageTemplate != null)
                {
                    responseData = new HomepageTemplateResponse { Id = homepageTemplate.Id, TemplateName = homepageTemplate.TemplateName, SharingType = homepageTemplate.SharingType, IsShowThreeColumnsOnPhp = homepageTemplate.IsShowThreeColumnsOnPhp, Status = ResponseStatus.Success };
                    responseData.SharingList.AddRange(HomepageTemplateSharingList(homepageTemplateId));
                }
            }
            return responseData;
        }

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted status
        /// </returns>
        public string DeleteHomepageTemplate(DeleteHomepageTemplateRequest request)
        {
            var status = ResponseStatus.Success;
            if (request == null)
            {
                return ResponseStatus.NoAccess;
            }
            var isValidTemplate = IsValidTemplate(request.CompanyId, request.HomepageTemplateId);
            if (!isValidTemplate)
            {
                status = ResponseStatus.NoAccess;
            }
            else
            {
                _homepageTemplateRepository.DeleteHomepageTemplate(request.HomepageTemplateId);
            }
            return status;
        }

        /// <summary>
        /// Saves the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns save homepage template response model class
        /// </returns>
        public SaveHomepageTemplateResponse SaveHomepageTemplate(HomepageTemplateRequest requestData)
        {
            var response = new SaveHomepageTemplateResponse();
            if (requestData == null)
            {
                return null;
            }
            var homepageTemplateData = new Data.Entity.HomepageTemplate { CompanyId = requestData.CompanyId, SharingType = requestData.SharingType, TemplateName = requestData.TemplateName, IsShowThreeColumnsOnPhp = requestData.IsShowThreeColumnsOnPhp, DateCreated = DateTime.Now };
            var isCompanySharingTemplateAlreadyExist = false;
            if (requestData.SharingType == SharingTypes.Group)
            {
                response.AlreadyAddedUserAndDepartmentList = CheckAlreadyAddedItemsForGroupSharingType(requestData.SharingList, requestData.CompanyId, requestData.HomepageTemplateId);
            }
            if (requestData.SharingType == SharingTypes.Company)
            {
                isCompanySharingTemplateAlreadyExist = _homepageTemplateRepository.CheckCompanySharingTemplateAlreadyExist(requestData.CompanyId, SharingTypes.Company, requestData.HomepageTemplateId);
            }

            if (response.AlreadyAddedUserAndDepartmentList.HasItem() || isCompanySharingTemplateAlreadyExist)
            {
                response.Status = ResponseStatus.AlreadyExist;
            }
            else
            {
                bool isTemplateAlreadyExist;
                if (requestData.HomepageTemplateId.HasValue)
                {
                    homepageTemplateData.Id = requestData.HomepageTemplateId.Value;
                    isTemplateAlreadyExist = _homepageTemplateRepository.CheckHomepageTemplateExist(requestData.CompanyId, requestData.TemplateName, homepageTemplateData.Id);
                    var isValidTemplate = IsValidTemplate(requestData.CompanyId, requestData.HomepageTemplateId.Value);
                    if (!isValidTemplate)
                    {
                        response.Status = ResponseStatus.Invalid;
                    }
                    if (!isTemplateAlreadyExist)
                    {
                        response.HomepageTemplateId = requestData.HomepageTemplateId.Value;
                        var template = _homepageTemplateRepository.GetTemplatePreference(requestData.HomepageTemplateId.Value);
                        if (template.IsShowThreeColumnsOnPhp != requestData.IsShowThreeColumnsOnPhp)
                        {
                            _homepageTemplateWidgetPositionRepository.DeleteAllWidgetPositionByTemplateId(requestData.HomepageTemplateId.Value);
                        }
                        _homepageTemplateRepository.EditHomepageTemplate(homepageTemplateData);

                    }
                }
                else
                {
                    isTemplateAlreadyExist = _homepageTemplateRepository.CheckHomepageTemplateExist(requestData.CompanyId, requestData.TemplateName, null);
                    if (!isTemplateAlreadyExist)
                    {
                        response.HomepageTemplateId = _homepageTemplateRepository.AddHomepageTemplate(homepageTemplateData);
                    }
                }

                if (!isTemplateAlreadyExist)
                {
                    switch (requestData.SharingType)
                    {
                        case SharingTypes.Group:
                            {
                                SaveIndividualUsers(requestData.SharingList, response.HomepageTemplateId.Value);
                                SaveDepartments(requestData.SharingList, response.HomepageTemplateId.Value);
                            }
                            break;
                        default:
                            _homepageTemplateRepository.RemoveShareHomepageTemplateDepartment(response.HomepageTemplateId.Value);
                            _homepageTemplateRepository.RemoveShareHomepageTemplateIndividual(response.HomepageTemplateId.Value);
                            break;
                    }
                    response.Status = ResponseStatus.Success;
                }
                else
                {
                    response.Status = ResponseStatus.PersonalHomepageTemplateAlreadyExist;
                }
            }
            return response;
        }

        /// <summary>
        /// Determines whether template exist in company id or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if template id exist in same company else return false
        /// </returns>
        private bool IsValidTemplate(int companyId, int homepageTemplateId)
        {
            var isValidTemplate = _homepageTemplateRepository.IsValidTemplate(companyId, homepageTemplateId);
            return isValidTemplate;
        }

        /// <summary>
        /// Checks the type of the already added items for group sharing.
        /// </summary>
        /// <param name="sharingList">The sharing list.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns already added user and department list
        /// </returns>
        private List<string> CheckAlreadyAddedItemsForGroupSharingType(ICollection<TemplateSharingData> sharingList, int companyId, int? homepageTemplateId)
        {
            var response = new List<string>();
            var shareHomepageTemplateIndividualUserIdList = new List<int>();
            var shareHomepageTemplateIndividualDepartmentList = new List<string>();
            if (sharingList.HasItem())
            {
                foreach (var templateSharingData in sharingList)
                {
                    if (string.Equals(templateSharingData.ItemType, SharingTypeFilter.User, StringComparison.Ordinal))
                    {
                        shareHomepageTemplateIndividualUserIdList.Add(templateSharingData.UserId);
                    }
                    else if (string.Equals(templateSharingData.ItemType, SharingTypeFilter.Department, StringComparison.Ordinal))
                    {
                        shareHomepageTemplateIndividualDepartmentList.Add(templateSharingData.Department);
                    }
                }
            }

            if (shareHomepageTemplateIndividualUserIdList.HasItem())
            {
                _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsUserDetails = _appUserRepository.AlreadyAddedAppUserListByCompanyId(companyId, SharingTypes.Group, homepageTemplateId);
                if (dsUserDetails.HasData())
                {
                    foreach (DataRow itm in dsUserDetails.Tables[0].Rows)
                    {
                        if (!shareHomepageTemplateIndividualUserIdList.Contains(Convert.ToInt32(itm["UserID"], CultureInfo.InvariantCulture))) continue;
                        response.Add(itm["FullName"].ToString());
                    }
                }
            }

            if (shareHomepageTemplateIndividualDepartmentList.HasItem())
            {
                _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsCompanyDetails = _appUserRepository.AlreadyAddedDepartmentListByCompanyId(companyId, SharingTypes.Group, homepageTemplateId);
                if (dsCompanyDetails.HasData())
                {
                    foreach (DataRow itm in dsCompanyDetails.Tables[0].Rows)
                    {
                        if (!shareHomepageTemplateIndividualDepartmentList.Contains(itm["DepartmentName"].ToString())) continue;
                        response.Add(itm["DepartmentName"].ToString());
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Saves the individual users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private void SaveIndividualUsers(ICollection<TemplateSharingData> requestData, int homepageTemplateId)
        {
            var shareHomepageTemplateIndividualUser = new List<Data.Entity.ShareHomepageTemplateIndividual>();
            var addShareHomepageTemplateIndividualUser = new List<Data.Entity.ShareHomepageTemplateIndividual>();
            var deleteShareHomepageTemplateIndividualUser = new List<Data.Entity.ShareHomepageTemplateIndividual>();
            var tempUser = new List<TemplateSharingData>();
            if (requestData.HasItem())
            {
                tempUser = requestData.Where(itm => itm.ItemType == SharingTypeFilter.User).Select(itm => new TemplateSharingData
                {
                    UserId = itm.UserId,
                    ItemType = itm.ItemType,
                    Department = string.Empty
                }).ToList();
            }
            if (tempUser.HasItem())
            {
                shareHomepageTemplateIndividualUser.AddRange(tempUser.Select(item => new Data.Entity.ShareHomepageTemplateIndividual { UserId = item.UserId, HomepageTemplateId = homepageTemplateId }));
            }

            var allreadyAddedUsers = _homepageTemplateRepository.GetAssignedShareHomepageTemplateIndividualList(homepageTemplateId);
            if (allreadyAddedUsers.HasItem())
            {
                //Initially there are some users to whom template is shared
                if (shareHomepageTemplateIndividualUser.HasItem())
                {
                    addShareHomepageTemplateIndividualUser.AddRange(from val in shareHomepageTemplateIndividualUser where !allreadyAddedUsers.Contains(val.UserId) select val);
                }

                foreach (var item in allreadyAddedUsers)
                {
                    if (shareHomepageTemplateIndividualUser.HasItem())
                    {
                        var selectedUserIdList = shareHomepageTemplateIndividualUser.Select(emailInfo => emailInfo.UserId).ToList();
                        if (!selectedUserIdList.Contains(item))
                        {
                            var deleteAllreadyAddedUser = new Data.Entity.ShareHomepageTemplateIndividual { UserId = item, HomepageTemplateId = homepageTemplateId };
                            deleteShareHomepageTemplateIndividualUser.Add(deleteAllreadyAddedUser);
                        }
                    }
                    else
                    {
                        var deleteAllreadyAddedUser = new Data.Entity.ShareHomepageTemplateIndividual { UserId = item, HomepageTemplateId = homepageTemplateId };
                        deleteShareHomepageTemplateIndividualUser.Add(deleteAllreadyAddedUser);
                    }
                }
            }
            else
            {
                if (shareHomepageTemplateIndividualUser.HasItem())
                {
                    addShareHomepageTemplateIndividualUser.AddRange(shareHomepageTemplateIndividualUser.Select(individualUser => new Data.Entity.ShareHomepageTemplateIndividual { UserId = individualUser.UserId, HomepageTemplateId = homepageTemplateId }));
                }
            }

            if (addShareHomepageTemplateIndividualUser.HasItem())
            {
                _homepageTemplateRepository.AddIndividualUserToHomepageTemplate(addShareHomepageTemplateIndividualUser);
            }

            if (deleteShareHomepageTemplateIndividualUser.HasItem())
            {
                _homepageTemplateRepository.RemoveIndividualSharingForHomepageTemplate(deleteShareHomepageTemplateIndividualUser);
            }
        }

        /// <summary>
        /// Saves the departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        private void SaveDepartments(ICollection<TemplateSharingData> requestData, int homepageTemplateId)
        {
            var shareHomepageTemplateDepartment = new List<Data.Entity.ShareHomepageTemplateDepartment>();
            var addShareHomepageTemplateDepartment = new List<Data.Entity.ShareHomepageTemplateDepartment>();
            var deleteShareHomepageTemplateDepartment = new List<Data.Entity.ShareHomepageTemplateDepartment>();
            var tempDepartment = new List<TemplateSharingData>();
            if (requestData.HasItem())
            {
                tempDepartment = requestData.Where(itm => itm.ItemType == SharingTypeFilter.Department).Select(itm => new TemplateSharingData
                {
                    UserId = itm.UserId,
                    ItemType = itm.ItemType,
                    Department = itm.Department
                }).ToList();
            }
            if (tempDepartment.HasItem())
            {
                shareHomepageTemplateDepartment.AddRange(tempDepartment.Select(item => new Data.Entity.ShareHomepageTemplateDepartment { DepartmentName = item.Department, HomepageTemplateId = homepageTemplateId }));
            }

            var allreadyAddedDepartments = _homepageTemplateRepository.GetAssignedShareHomepageTemplateDepartmentList(homepageTemplateId);
            if (allreadyAddedDepartments.HasItem())
            {
                if (shareHomepageTemplateDepartment.HasItem())
                {
                    addShareHomepageTemplateDepartment.AddRange(from val in shareHomepageTemplateDepartment where !allreadyAddedDepartments.Contains(val.DepartmentName) select val);
                }

                foreach (var item in allreadyAddedDepartments)
                {
                    if (shareHomepageTemplateDepartment.HasItem())
                    {
                        var selectedDepartmentList = shareHomepageTemplateDepartment.Select(emailInfo => emailInfo.DepartmentName).ToList();
                        if (!selectedDepartmentList.Contains(item))
                        {
                            var deleteAllreadyAddedDepartment = new Data.Entity.ShareHomepageTemplateDepartment { DepartmentName = item, HomepageTemplateId = homepageTemplateId };
                            deleteShareHomepageTemplateDepartment.Add(deleteAllreadyAddedDepartment);
                        }
                    }
                    else
                    {
                        var deleteAllreadyAddedDepartment = new Data.Entity.ShareHomepageTemplateDepartment { DepartmentName = item, HomepageTemplateId = homepageTemplateId };
                        deleteShareHomepageTemplateDepartment.Add(deleteAllreadyAddedDepartment);
                    }
                }
            }
            else
            {
                if (shareHomepageTemplateDepartment.HasItem())
                {
                    addShareHomepageTemplateDepartment.AddRange(shareHomepageTemplateDepartment.Select(individualUser => new Data.Entity.ShareHomepageTemplateDepartment { DepartmentName = individualUser.DepartmentName, HomepageTemplateId = homepageTemplateId }));
                }
            }

            if (addShareHomepageTemplateDepartment.HasItem())
            {
                _homepageTemplateRepository.AddDepartmentToHomepageTemplate(addShareHomepageTemplateDepartment);
            }

            if (deleteShareHomepageTemplateDepartment.HasItem())
            {
                _homepageTemplateRepository.RemoveDepartmentSharingForHomepageTemplate(deleteShareHomepageTemplateDepartment);
            }
        }

        /// <summary>
        /// Homepages the template sharing list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of template sharing data
        /// </returns>
        private ICollection<TemplateSharingData> HomepageTemplateSharingList(int homepageTemplateId)
        {
            var responseData = new List<TemplateSharingData>();
            var homepageTemplateUserList = GetHomepageTemplateUserList(homepageTemplateId);
            if (homepageTemplateUserList.HasItem())
            {
                responseData.AddRange(homepageTemplateUserList);
            }
            var homepageTemplateDepartmentList = GetHomepageTemplateDepartmentList(homepageTemplateId);
            if (homepageTemplateDepartmentList.HasItem())
            {
                foreach (var department in homepageTemplateDepartmentList)
                {
                    var displayText = department;
                    if (string.Equals(displayText, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                    }
                    var templateSharingData = new TemplateSharingData
                    {
                        Department = department,
                        ItemType = SharingTypeFilter.Department,
                        DisplayText = displayText
                    };
                    responseData.Add(templateSharingData);
                }
            }
            return responseData;
        }

        /// <summary>
        /// Gets the homepage template user list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of template sharing data model class
        /// </returns>
        private ICollection<TemplateSharingData> GetHomepageTemplateUserList(int homepageTemplateId)
        {
            var responseData = new List<TemplateSharingData>();
            var userList = _homepageTemplateRepository.GetHomepageTemplateIndividualUserList(homepageTemplateId);
            if (userList.HasItem())
            {
                responseData.AddRange(userList.Select(userDetail => new TemplateSharingData { UserId = userDetail.UserID, UserName = userDetail.FullName, ItemType = SharingTypeFilter.User }));
            }
            return responseData;
        }

        /// <summary>
        /// Gets the homepage template department list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of assign department name by homepage template id
        /// </returns>
        private ICollection<string> GetHomepageTemplateDepartmentList(int homepageTemplateId)
        {
            return _homepageTemplateRepository.GetAssignedShareHomepageTemplateDepartmentList(homepageTemplateId);
        }

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of user and department name by search text
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.SharingAutoCompleteData.set_Text(System.String)")]
        public ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int companyId)
        {
            var responseItems = new List<SharingAutoCompleteData>();
            if (string.Equals(searchText, DepartmentType.SearchText, StringComparison.OrdinalIgnoreCase))
            {
                responseItems = new List<SharingAutoCompleteData> { new SharingAutoCompleteData { ItemType = SharingTypeFilter.Department, Value = DepartmentType.SearchText, Text = DepartmentType.NoDepartmentv2.Trim(), DisplayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode) } };
                return responseItems;
            }

            var maxCountForUser = ConfigurationParameter.AutoCompleteSuggestionMaxCount;
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var autoCompleteData = _appUserRepository.GetUserAndDepartmentAutoCompleteListForTemplate(searchText, userId, maxCountForUser, companyId);

            if (autoCompleteData.HasData())
            {
                responseItems.AddRange(autoCompleteData.Tables[0].AsEnumerable().Select(item => new SharingAutoCompleteData { ItemType = item["Type"].ToString(), Text = item["Text"].ToString(), Value = item["Value"].ToString(), DisplayText = item["Value"].ToString() }));
            }
            return responseItems;
        }

        #endregion
    }
}