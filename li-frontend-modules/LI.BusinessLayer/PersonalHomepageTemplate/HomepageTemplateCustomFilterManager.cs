using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template customFilter manager class
    /// </summary>
    public class HomepageTemplateCustomFilterManager : BusinessBase, IHomepageTemplateCustomFilterManager
    {
        #region Member variables

        /// <summary>
        /// Homepage template customFilter repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateCustomFilterRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateCustomFilterManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateCustomFilterRepository">The homepage template customFilter repository.</param>
        public HomepageTemplateCustomFilterManager(string subSiteCode, IHomepageTemplateAwarenessRepository homepageTemplateCustomFilterRepository)
        {
            _homepageTemplateCustomFilterRepository = homepageTemplateCustomFilterRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template customFilter
        /// </returns>
        public string Add(AddToHomepageTemplateCustomFilterRequest requestData)
        {
            string status;
            if (requestData != null)
            {
                var alreadyAddedAwarenessCount = _homepageTemplateCustomFilterRepository.GetCustomFilterCount(requestData.HomepageTemplateId);
                if (alreadyAddedAwarenessCount < ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                {
                    var homepageTemplateAwarenessRequest = new HomepageTemplateAwareness { HomepageTemplateId = requestData.HomepageTemplateId, AwarenessId = requestData.CustomFilterId };
                    _homepageTemplateCustomFilterRepository.CustomFilter(homepageTemplateAwarenessRequest);
                    status = ResponseStatus.Success;
                }
                else
                {
                    status = ResponseStatus.MaxLimitReached;
                }
            }
            else
            {
                status = ResponseStatus.NoAccess;

            }
            return status;
        }

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        public ICollection<HomepageTemplateCustomFilterListResponse> GetHomepageTemplateCustomFilters(int homepageTemplateId, int companyId)
        {
            var response = new List<HomepageTemplateCustomFilterListResponse>();
            var awarenessItems = _homepageTemplateCustomFilterRepository.GetHomepageTemplateCustomFilters(homepageTemplateId, companyId);
            if (awarenessItems != null && awarenessItems.Count > 0)
            {
                response.AddRange(awarenessItems.Select(awarenessItem => new HomepageTemplateCustomFilterListResponse {  CustomFilterId= awarenessItem.Id, HomepageTemplateId = awarenessItem.HomepageTemplateId, Name = awarenessItem.AwarenessName}).OrderBy(a => a.Name));
            }
            return response;
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        public string Delete(AddToHomepageTemplateCustomFilterRequest requestData)
        {
            string status;
            if (requestData != null)
            {
                _homepageTemplateCustomFilterRepository.DeleteCustomFilter(requestData.CustomFilterId);
                status = ResponseStatus.Success;
            }
            else
            {
                status = ResponseStatus.NoAccess;

            }
            return status;
        }

        /// <summary>
        /// Gets the add to homepage template custom list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add custom to homepage template response class
        /// </returns>
        public AddAwarenessToHomepageTemplateResponse GetCustomFilters(AddToHomepageTemplateAwarenessRequest request)
        {
            var responseData = new AddAwarenessToHomepageTemplateResponse();
            if (request == null)
            {
                return null;
            }
            _homepageTemplateCustomFilterRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var isCompanyAdmin = UserRoleManagement.IsAccessible(request.UserRoleList, new List<string>(new[] { UserRole.CompanyAdministrator }), null);
            var homepageTemplate = new HomepageTemplateDTO { CompanyId = request.CompanyId, Id = request.HomepageTemplateId };
            var alreadyAddedAwarenessCount = _homepageTemplateCustomFilterRepository.GetAddedHomepageTemplateCustomFilterCount(request.HomepageTemplateId);
            if (alreadyAddedAwarenessCount < ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
            {
                var customFilterItems = _homepageTemplateCustomFilterRepository.GetCustomFiltersByLiAdmin(homepageTemplate, request.SiteId);
                if (customFilterItems.HasData())
                {
                    foreach (DataRow dr in customFilterItems.Tables[0].Rows)
                    {
                        var addToHomepageTemplateAwarenessListResponse = new AddToHomepageTemplateAwarenessListResponse { Id = Convert.ToInt32(dr["CustomFilterId"], CultureInfo.InvariantCulture), Name = dr["CustomFilterName"].ToString(), AwarenessType = AwarenessFixFilterType.CustomFilter };
                        responseData.AddToHomepageTemplateAwarenessListResponse.Add(addToHomepageTemplateAwarenessListResponse);
                    }
                }
                if (isCompanyAdmin)
                {
                    var companyAdminCustomFilterItems = _homepageTemplateCustomFilterRepository.GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(homepageTemplate, request.UserId, request.SiteId);
                    if (companyAdminCustomFilterItems.HasData())
                    {
                        foreach (DataRow dr in companyAdminCustomFilterItems.Tables[0].Rows)
                        {
                            var addToHomepageTemplateAwarenessListResponse = new AddToHomepageTemplateAwarenessListResponse { Id = Convert.ToInt32(dr["ID"], CultureInfo.InvariantCulture), Name = dr["Name"].ToString(), AwarenessType = AwarenessFixFilterType.CustomFilter };
                            responseData.AddToHomepageTemplateAwarenessListResponse.Add(addToHomepageTemplateAwarenessListResponse);
                        }
                    }
                }
                if (responseData.AddToHomepageTemplateAwarenessListResponse != null && responseData.AddToHomepageTemplateAwarenessListResponse.Count == 0)
                {
                    responseData.Status = ResponseStatus.AlertNotFound;
                }
                else
                {
                    responseData.Status = ResponseStatus.Success;
                    if (responseData.AddToHomepageTemplateAwarenessListResponse != null)
                    {
                        var addToHomepageTemplateAwarenessListResponse = responseData.AddToHomepageTemplateAwarenessListResponse.OrderBy(n => n.Name).Select(n => n).ToList();
                        responseData.AddToHomepageTemplateAwarenessListResponse.Clear();
                        responseData.AddToHomepageTemplateAwarenessListResponse.AddRange(addToHomepageTemplateAwarenessListResponse);
                    }
                }
            }
            else
            {
                responseData.Status = ResponseStatus.MaxLimitReached;
            }
            return responseData;
        }

        #endregion
    }
}
