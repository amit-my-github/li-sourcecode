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
    /// Homepage template awareness manager class
    /// </summary>
    public class HomepageTemplateAwarenessManager : BusinessBase, IHomepageTemplateAwarenessManager
    {
        #region Member variables

        /// <summary>
        /// Homepage template awareness repository
        /// </summary>
        private readonly IHomepageTemplateAwarenessRepository _homepageTemplateAwarenessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateAwarenessManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageTemplateAwarenessRepository">The homepage template awareness repository.</param>
        public HomepageTemplateAwarenessManager(string subSiteCode, IHomepageTemplateAwarenessRepository homepageTemplateAwarenessRepository)
        {
            _homepageTemplateAwarenessRepository = homepageTemplateAwarenessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template awareness
        /// </returns>
        public string AddHomepageTemplateAwareness(AddHomepageTemplateAwarenessRequest requestData)
        {
            string status;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess;
            }
            var awarenessIds = new List<int> { requestData.AwarenessId };
            _homepageTemplateAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var awarenessCount = string.Equals(requestData.AwarenessType, AwarenessFixFilterType.Alert, StringComparison.OrdinalIgnoreCase) ? _homepageTemplateAwarenessRepository.GetAddToAwarenessCount(awarenessIds, requestData.CompanyId) : _homepageTemplateAwarenessRepository.GetAddToCustomFilterCount(awarenessIds, requestData.CompanyId);
            if (awarenessCount == awarenessIds.Count)
            {
                var alreadyAddedAwarenessCount = _homepageTemplateAwarenessRepository.GetHomepageTemplateAwarenessCount(requestData.HomepageTemplateId,requestData.AwarenessType);
                if (alreadyAddedAwarenessCount < ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
                {
                    var homepageTemplateAwarenessRequest = new HomepageTemplateAwareness { HomepageTemplateId = requestData.HomepageTemplateId, AwarenessId = requestData.AwarenessId, AwarenessType = requestData.AwarenessType };
                    _homepageTemplateAwarenessRepository.AddHomepageTemplateAwareness(homepageTemplateAwarenessRequest);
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
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        public string DeleteHomepageTemplateAwareness(DeleteHomepageTemplateAwarenessRequest requestData)
        {
            string status;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess;
            }
            var awarenessIds = new List<int> { requestData.AwarenessId };
            _homepageTemplateAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var awarenessCount = string.Equals(requestData.AwarenessType, AwarenessFixFilterType.Alert, StringComparison.OrdinalIgnoreCase) ? _homepageTemplateAwarenessRepository.GetDeleteAwarenessCountCheck(awarenessIds, requestData.CompanyId, requestData.HomepageTemplateAwarenessId) : _homepageTemplateAwarenessRepository.GetDeleteCustomFilterCountCheck(awarenessIds, requestData.CompanyId, requestData.HomepageTemplateAwarenessId);
            if (awarenessCount == awarenessIds.Count)
            {
                _homepageTemplateAwarenessRepository.DeleteHomepageTemplateAwareness(requestData.HomepageTemplateAwarenessId);
                status = ResponseStatus.Success;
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
        public List<HomepageTemplateAwarenessListResponse> GetHomepageTemplateAwarenessList(int homepageTemplateId, int companyId)
        {
            var response = new List<HomepageTemplateAwarenessListResponse>();
            var awarenessItems = _homepageTemplateAwarenessRepository.GetHomepageTemplateAlertList(homepageTemplateId, companyId);
            if (awarenessItems != null && awarenessItems.Count > 0)
            {
                response.AddRange(awarenessItems.Select(awarenessItem => new HomepageTemplateAwarenessListResponse { HomepageTemplateAwarenessId = awarenessItem.Id, HomepageTemplateId = awarenessItem.HomepageTemplateId, AwarenessId = awarenessItem.AwarenessId, AwarenessName = awarenessItem.AwarenessName, AwarenessType = awarenessItem.AwarenessType }).OrderBy(a => a.AwarenessName));
            }
            return response;
        }

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add awareness to homepage template response class
        /// </returns>
        public AddAwarenessToHomepageTemplateResponse GetAddToHomepageTemplateAwarenessList(AddToHomepageTemplateAwarenessRequest request)
        {
            var responseData = new AddAwarenessToHomepageTemplateResponse();
            if (request == null)
            {
                return null;
            }
            var isCompanyAdmin = UserRoleManagement.IsAccessible(request.UserRoleList, new List<string>(new[] { UserRole.CompanyAdministrator }), null);
            var homepageTemplateRequest = new HomepageTemplateDTO { CompanyId = request.CompanyId, Id = request.HomepageTemplateId };
            var alreadyAddedAwarenessCount = _homepageTemplateAwarenessRepository.GetAddedHomepageTemplateAwarenessCount(request.HomepageTemplateId);
            if (alreadyAddedAwarenessCount < ConfigurationParameter.MaxPinnedAwarenessOnHomepage)
            {
                _homepageTemplateAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var liAdminAwarenessItems = _homepageTemplateAwarenessRepository.GetAddToHomepageTemplateAwarenessListByLiAdminUser(homepageTemplateRequest, request.UserId, request.SiteId);
                if (liAdminAwarenessItems.HasData())
                {
                    foreach (DataRow dr in liAdminAwarenessItems.Tables[0].Rows)
                    {
                        var addToHomepageTemplateAwarenessListResponse = new AddToHomepageTemplateAwarenessListResponse { Id = Convert.ToInt32(dr["AlertId"], CultureInfo.InvariantCulture), Name = dr["AlertName"].ToString(), AwarenessType = AwarenessFixFilterType.Alert };
                        responseData.AddToHomepageTemplateAwarenessListResponse.Add(addToHomepageTemplateAwarenessListResponse);
                    }
                }
                if (isCompanyAdmin)
                {
                    var companyAdminAwarenessItems = _homepageTemplateAwarenessRepository.GetAddToHomepageTemplateAwarenessListByCompanyAdminUser(homepageTemplateRequest, request.UserId, request.SiteId);
                    if (companyAdminAwarenessItems.HasData())
                    {
                        foreach (DataRow dr in companyAdminAwarenessItems.Tables[0].Rows)
                        {
                            var addToHomepageTemplateAwarenessListResponse = new AddToHomepageTemplateAwarenessListResponse { Id = Convert.ToInt32(dr["AlertId"], CultureInfo.InvariantCulture), Name = dr["AlertName"].ToString(), AwarenessType = AwarenessFixFilterType.Alert };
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
