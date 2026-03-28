using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Access rights service proxy class
    /// </summary>
    public class AccessCodeRightsServiceProxy : ServiceProxyBase, IAccessCodeRightsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public AccessCodeRightsServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/AccessCodeRights/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on company Id
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishersByCompany(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<AccessRightPublisher>>("GetPublishersByCompany", queryParam);
        }

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on user Id
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishersByUser(int id, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                   
                };
            return GetRequest<ICollection<AccessRightPublisher>>("GetPublishersByUser", queryParam);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The publisher identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code binding information of publisher based on publisher Id
        /// </returns>
        public ICollection<AccessCode> GetAccessCodesByPublisher(int? id, int companyId, int? userId, string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.HasValue ? id.Value.ToString(CultureInfo.InvariantCulture) : null },
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.HasValue ? userId.Value.ToString(CultureInfo.InvariantCulture) : null },
                {"searchText", searchText  },
            };
            return GetRequest<ICollection<AccessCode>>("GetAccessCodesByPublisher", queryParam);
        }

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        public ICollection<AccessRightProfile> GetProfilesByPublisher(int? id)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id.HasValue ? id.Value.ToString(CultureInfo.InvariantCulture) : null }
            };
            return GetRequest<ICollection<AccessRightProfile>>("GetProfilesByPublisher", queryParam);
        }

        /// <summary>
        /// Saves the access codes for company.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save company access right response
        /// </returns>
        public SaveCompanyAccessRightResponse SaveAccessCodesForCompany(SaveCompanyAccessRightRequest requestData)
        {
            return MakeRequest<SaveCompanyAccessRightResponse, SaveCompanyAccessRightRequest>("SaveAccessCodesForCompany", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveAccessCodesForUser(SaveUserAccessRightRequest requestData)
        {
            return MakeRequest<string, SaveUserAccessRightRequest>("SaveAccessCodesForUser", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the access right details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveAccessRightDetails(SaveAccessRightsDetailRequest requestData)
        {
            return MakeRequest<string, SaveAccessRightsDetailRequest>("SaveAccessRightDetails", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveDeviatedAccessCode(SaveAccessCodeDeviationRequest requestData)
        {
            return MakeRequest<string, SaveAccessCodeDeviationRequest>("SaveDeviatedAccessCode", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public ICollection<string> UserDeviationAccessCodes(ICollection<int> accessCodeIds)
        {
            return MakeRequest<ICollection<string>, ICollection<int>>("UserDeviationAccessCodes", ServiceRequestType.Post, accessCodeIds);
        }

        /// <summary>
        /// Gets the company access rights data by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns those access code which assigned to particular company 
        /// </returns>
        public ICollection<CompanyAccessCode> GetCompanyAccessRightsDataByCompany(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<CompanyAccessCode>>("GetCompanyAccessRightsDataByCompany", queryParam);
        }

        /// <summary>
        /// Gets the access right profile details.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details
        /// </returns>
        public ICollection<AccessRightProfileDetail> AccessRightProfiles(ICollection<int> profileIds)
        {
            return MakeRequest<ICollection<AccessRightProfileDetail>, ICollection<int>>("AccessRightProfiles", ServiceRequestType.Post, profileIds);
        }

        /// <summary>
        /// Generates the wolters kluwer access rights deviation report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns success if report generated successfully.
        /// </returns>
        public string GenerateWoltersKluwerAccessRightsDeviationReport(WoltersKluwerAccessRightsDeviationRequest request)
        {
            return MakeRequest<string, WoltersKluwerAccessRightsDeviationRequest>("GenerateWoltersKluwerAccessRightsDeviationReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        public string GetContactEmailAddress(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetContactEmailAddress", queryParam);
        }

        #endregion
    }
}