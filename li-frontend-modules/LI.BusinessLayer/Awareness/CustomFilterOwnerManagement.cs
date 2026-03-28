using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter owner management class
    /// </summary>
    public class CustomFilterOwnerManagement : BusinessBase, ICustomFilterOwnerManagement
    {
        #region Member variables

        /// <summary>
        /// The change owner unit of work
        /// </summary>
        private readonly IChangeOwnerUnitOfWork _changeOwnerUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The custom filter mail sender
        /// </summary>
        private readonly ICustomFilterMailSender _customFilterMailSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterOwnerManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="changeOwnerUnitOfWork">The change owner unit of work.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="customFilterMailSender">The custom filter mail sender.</param>
        public CustomFilterOwnerManagement(string subSiteCode, IChangeOwnerUnitOfWork changeOwnerUnitOfWork, ISubSiteInformation subSiteInformation, IAwarenessWidgetManager awarenessWidgetManager, ICustomFilterMailSender customFilterMailSender)
        {
            _changeOwnerUnitOfWork = changeOwnerUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _awarenessWidgetManager = awarenessWidgetManager;
            _customFilterMailSender = customFilterMailSender;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _customFilterMailSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _customFilterMailSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the owner information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns owner information
        /// </returns>
        public CustomFilterChangeOwnerResponse GetOwnerInformation(CustomFilterOwnerRequest request)
        {
            var response = new CustomFilterChangeOwnerResponse();
            if (request == null || !CustomFilterAuthorization(request.UserId, request.CompanyId, request.CustomFilterIds, CustomFilterAuthorizationMode.Access))
            {
                response.Status = ResponseStatus.NoAccess;
                return response;
            }
            var ownerlist = new List<CustomFilterOwnerDetail>();
            var preselectionProfiles = _changeOwnerUnitOfWork.PreSelectionProfilesRepository.GetCustomFilters(request.CustomFilterIds);
            if (preselectionProfiles != null)
            {
                foreach (var preselectionProfile in preselectionProfiles)
                {
                    var owner = new CustomFilterOwnerDetail { CustomFilterId = preselectionProfile.ID, Name = preselectionProfile.Name };
                    if (preselectionProfile.UserID == request.UserId)
                    {
                        owner.Owners = GetSharedUsersWithWriteAccess(preselectionProfile.ID, request.CompanyId);
                        owner.HasAccess = true;
                    }
                    else
                    {
                        owner.HasAccess = false;
                    }
                    ownerlist.Add(owner);
                }
            }
            response.CustomFilterOwnerDetails = ownerlist;
            response.Status = ResponseStatus.Success;
            return response;
        }

        /// <summary>
        /// Customs the filter change owner.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ChangeOwner(CustomFilterChangeOwnerRequest request)
        {
            var status = ResponseStatus.NoAccess;
            if (request != null)
            {
                var customFilterIds = request.Owners.Select(item => item.CustomFilterId).ToList();
                if (CustomFilterAuthorization(request.UserId, request.CompanyId, customFilterIds, CustomFilterAuthorizationMode.Owner))
                {
                    int failCount = 0;
                    foreach (var owner in request.Owners)
                    {
                        var sharedUsers = GetSharedUsersWithWriteAccess(owner.CustomFilterId, request.CompanyId);
                        if (!(sharedUsers != null && sharedUsers.ContainsKey(owner.NewOwnerId)))
                        {
                            failCount++;
                            continue;
                        }
                        ChangeOwner(request.UserId, owner.CustomFilterId, owner.NewOwnerId);
                        _customFilterMailSender.Send(request.UserId, owner.CustomFilterId, owner.NewOwnerId);
                        _awarenessWidgetManager.AddUnpinnedAwarenessOnHomepage(owner.NewOwnerId, owner.CustomFilterId, AwarenessFixFilterType.CustomFilter);
                    }
                    status = failCount != 0 && failCount == request.Owners.Count ? ResponseStatus.NoAccess : ResponseStatus.Success;
                }
            }
            return status;
        }

        /// <summary>
        /// Customs the filter authorization.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="authorizationMode">The authorization mode.</param>
        /// <returns>
        /// Returns true if authorized otherwise false
        /// </returns>
        private bool CustomFilterAuthorization(int userId, int companyId, ICollection<int> customFilterIds, CustomFilterAuthorizationMode authorizationMode)
        {
            _changeOwnerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var data = _changeOwnerUnitOfWork.PreSelectionProfilesRepository.CustomFilterAuthorization(userId, companyId, customFilterIds, authorizationMode, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (data.HasData())
            {
                var distinctIDs = data.Tables[0].AsEnumerable().Select(item => Convert.ToInt32(item["CustomFilterId"], CultureInfo.InvariantCulture)).ToList();
                return customFilterIds.Distinct().Count() >= distinctIDs.Distinct().Count();
            }
            return false;
        }

        /// <summary>
        /// Changes the owner.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        private void ChangeOwner(int userId, int customFilterId, int newOwnerId)
        {
            _changeOwnerUnitOfWork.PreSelectionProfilesRepository.UpdateOwner(customFilterId, newOwnerId);
            _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.Delete(customFilterId, newOwnerId);
            _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.Add(customFilterId, userId);
        }

        /// <summary>
        /// Gets the shared users with write access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns shared users with write access.</returns>
        private IDictionary<int, string> GetSharedUsersWithWriteAccess(int id, int companyId)
        {
            var usersFromCompanyData = new Dictionary<int, string>();
            var usersFromDepartmentData = new Dictionary<int, string>();
            _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var usersFromIndividual = _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.GetSharedUsersWithWriteAccessForIndividual(id);
            var usersFromDepartment = _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.GetSharedUsersWithWriteAccessForDepartment(id, companyId);
            var usersFromCompany = _changeOwnerUnitOfWork.SharePreSelectionProfileRepository.GetSharedUsersWithWriteAccessForCompany(id);
            if (usersFromCompany.HasData())
            {
                usersFromCompanyData = usersFromCompany.Tables[0].AsEnumerable().ToDictionary(
                       column => column.Field<int>("UserID"),
                       column => column.Field<string>("FullName"));
            }
            if (usersFromDepartment.HasData())
            {
                usersFromDepartmentData = usersFromDepartment.Tables[0].AsEnumerable().ToDictionary(
                    column => column.Field<int>("UserID"),
                    column => column.Field<string>("FullName"));
            }
            var concatUsers = usersFromDepartmentData.Concat(usersFromCompanyData).Concat(usersFromIndividual);
            return concatUsers.Distinct().ToDictionary(m => m.Key, v => v.Value);
        }

        #endregion
    }
}