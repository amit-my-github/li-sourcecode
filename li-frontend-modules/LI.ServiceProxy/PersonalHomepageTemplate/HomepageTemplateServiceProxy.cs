using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template service proxy class
    /// </summary>
    public class HomepageTemplateServiceProxy : ServiceProxyBase, IHomepageTemplateServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplate/";
            SubSiteCode = siteCode;
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage template list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return list of homepage template model
        /// </returns>
        public ICollection<HomepageTemplateResponse> GetHomepageTemplateList(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<ICollection<HomepageTemplateResponse>>("GetHomepageTemplateList", queryParam);
        }

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns delete status
        /// </returns>
        public string DeleteHomepageTemplate(DeleteHomepageTemplateRequest request)
        {
            return MakeRequest<string, DeleteHomepageTemplateRequest>("DeleteHomepageTemplate", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Loads the shared homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Homepage template response
        /// </returns>
        public HomepageTemplateResponse LoadSharedHomepageTemplate(int homepageTemplateId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"homepageTemplateId", homepageTemplateId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<HomepageTemplateResponse>("LoadSharedHomepageTemplate", queryParam);
        }

        /// <summary>
        /// Saves the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return template response
        /// </returns>
        public SaveHomepageTemplateResponse SaveHomepageTemplate(HomepageTemplateRequest requestData)
        {
            return MakeRequest<SaveHomepageTemplateResponse, HomepageTemplateRequest>("SaveHomepageTemplate", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Apply the homepage template changes.
        /// </summary>
        /// <param name="request">The request.</param>
        public bool ApplyHomepageTemplateChanges(ApplyTemplateRequest request)
        {
            return MakeRequest<bool, ApplyTemplateRequest>("ApplyHomepageTemplateChanges", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the homepage layout columns by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template layout</returns>
        public int GetHomepageLayoutColumnsByTemplateId(int templateId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"templateId", templateId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<int>("GetHomepageLayoutColumnsByTemplateId", queryParam);
        }

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        public ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"templateId", templateId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<HomepageWidgetPosition>>("GetHomepageWidgetsPositionByTemplateId", queryParam);
        }

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of users and departments
        /// </returns>
        public ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteListForTemplate(string searchText,int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"searchText", searchText},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<ICollection<SharingAutoCompleteData>>("GetUserAndDepartmentAutoCompleteListForTemplate", queryParam);
        }

        #endregion
    }
}
