using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Access code sub site mapping management service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IAccessCodeSubSiteMappingManagementServiceProxy" />
    public class AccessCodeSubSiteMappingManagementServiceProxy : ServiceProxyBase, IAccessCodeSubSiteMappingManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeSubSiteMappingManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public AccessCodeSubSiteMappingManagementServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/AccessCodeSubSiteMappingManagement/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the paid access code sub site mapping details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns paid access code sub-site mapping details.
        /// </returns>
        public ICollection<AccessCodeSubSiteMappingDetail> GetPaidAccessCodeSubSiteMappingDetails(string filterOption, string filterText)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"filterOption", filterOption},
                    {"filterText", filterText}
                };
            return GetRequest<List<AccessCodeSubSiteMappingDetail>>("GetPaidAccessCodeSubSiteMappingDetails", queryParam);
        }

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns publisher name list.
        /// </returns>
        public ICollection<string> GetPublisherNameForAutoComplete(string prefix)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"prefix", prefix}
                };
            return GetRequest<List<string>>("GetPublisherNameForAutoComplete", queryParam);
        }

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns display code list.
        /// </returns>
        public ICollection<string> GetDisplayCodesForAutoComplete(string prefix)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"prefix", prefix}
                };
            return GetRequest<List<string>>("GetDisplayCodesForAutoComplete", queryParam);
        }

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns access code list.
        /// </returns>
        public ICollection<string> GetAccessCodeForAutoComplete(string prefix)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"prefix", prefix}
                };
            return GetRequest<List<string>>("GetAccessCodeForAutoComplete", queryParam);
        }

        /// <summary>
        /// Saves the specified access code sub site mapping request.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequest">The access code sub site mapping request.</param>
        /// <returns>
        /// Return status operation.
        /// </returns>
        public string Save(AccessCodeSubSiteMappingRequest accessCodeSubSiteMappingRequest)
        {
            return MakeRequest<string, AccessCodeSubSiteMappingRequest>("Save", ServiceRequestType.Post, accessCodeSubSiteMappingRequest);
        }

        #endregion
    }
}
