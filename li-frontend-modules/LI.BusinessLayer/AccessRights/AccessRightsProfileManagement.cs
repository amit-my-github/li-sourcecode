using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Repository.AccessRights;
using LI.Data.Entity;
using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Access rights profile management class.
    /// </summary>
    public class AccessRightsProfileManagement : BusinessBase, IAccessRightsProfileManagement
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsProfileManagement class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        public AccessRightsProfileManagement(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the access rights profile.
        /// </summary>
        /// <param name="accessRightProfileRequest">The access right profile request.</param>
        /// <returns>Returns response status.</returns>
        public string SaveAccessRightsProfile(AccessRightProfileRequest accessRightProfileRequest)
        {
            int profileId;
            if (accessRightProfileRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            if (accessRightProfileRequest.Id.HasValue && accessRightProfileRequest.Id.Value > 0)
            {
                var profileIds = new List<int> { accessRightProfileRequest.Id.Value };
                if (!accessRightProfileRequest.SubSiteId.HasValue && !IsValidProfileIds(profileIds, accessRightProfileRequest.PublisherId))
                {
                    return ResponseStatus.NotFound;
                }
                _accessRightUnitOfWork.AccessRightsProfileDetailRepository.Delete(profileIds);
                profileId = accessRightProfileRequest.Id.Value;
            }
            else
            {
                if (IsProfileNameExist(accessRightProfileRequest.Name))
                {
                    return ResponseStatus.Duplicate;
                }
                var accessRightsProfileData = Mapper.Map<AccessRightProfileRequest, AccessRightsProfile>(accessRightProfileRequest);
                if (accessRightProfileRequest.SubSiteId.HasValue)
                {
                    accessRightsProfileData.ProfileType = AccessRightProfileType.PublicSources;
                    accessRightsProfileData.SiteID = accessRightProfileRequest.SubSiteId;
                    accessRightsProfileData.PublisherID = null;
                }
                else
                {
                    if (accessRightProfileRequest.PublisherId == 0)
                    {
                        accessRightsProfileData.PublisherID = null;
                    }
                    accessRightsProfileData.ProfileType = AccessRightProfileType.CommercialSources;
                }
                profileId = _accessRightUnitOfWork.AccessRightsProfileRepository.Save(accessRightsProfileData);
            }
            if (profileId > 0)
            {
                var accessRightsProfileDetailsData = Mapper.Map<ICollection<AccessRightProfileDetail>, ICollection<AccessRightsProfileDetail>>(accessRightProfileRequest.AccessRightProfileDetail);
                _accessRightUnitOfWork.AccessRightsProfileDetailRepository.Save(accessRightsProfileDetailsData, profileId);
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Deletes the access rights profile.
        /// </summary>
        /// <param name="deleteAccessRightProfileRequest">The delete access right profile request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string DeleteAccessRightsProfile(DeleteAccessRightProfileRequest deleteAccessRightProfileRequest)
        {
            if (deleteAccessRightProfileRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            if (IsValidProfileIds(deleteAccessRightProfileRequest.Ids, deleteAccessRightProfileRequest.PublisherId))
            {
                _accessRightUnitOfWork.AccessRightsProfileRepository.Delete(deleteAccessRightProfileRequest.Ids);
                _accessRightUnitOfWork.AccessRightsProfileDetailRepository.Delete(deleteAccessRightProfileRequest.Ids);
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Determines whether is valid profile ids exist or not.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Return true if request is valid else false.</returns>
        private bool IsValidProfileIds(ICollection<int> ids, int? publisherId)
        {
            if (publisherId.HasValue && publisherId.Value == 0) 
            {
                publisherId = null;
            } 
            return _accessRightUnitOfWork.AccessRightsProfileRepository.IsValidProfileIds(ids, publisherId);
        }

        /// <summary>
        /// Determines whether the specified profile name exists or not.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <returns>Return true if exists else false.</returns>
        private bool IsProfileNameExist(string profileName)
        {
            return _accessRightUnitOfWork.AccessRightsProfileRepository.IsProfileNameExist(profileName);
        }

        #endregion
    }
}
