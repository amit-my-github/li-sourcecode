using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Repository.Settings;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Feature access setting class
    /// </summary>
    public class FeatureAccessSettings : BusinessBase, IFeatureAccessSettings
    {
        #region Member variables

        /// <summary>
        /// The features repository
        /// </summary>
        private readonly IFeatureRepository _featuresRepository;

        /// <summary>
        /// The feature role access repository
        /// </summary>
        private readonly IFeatureRoleAccessRepository _featureRoleAccessRepository;

        /// <summary>
        /// The feature user access repository
        /// </summary>
        private readonly IFeatureUserAccessRepository _featureUserAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeatureAccessSettings"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="featuresRepository">The features repository.</param>
        /// <param name="featureUserAccessRepository">The feature user access repository.</param>
        /// <param name="featureRoleAccessRepository">The feature role access repository.</param>
        public FeatureAccessSettings(string subSiteCode, IFeatureRepository featuresRepository, IFeatureUserAccessRepository featureUserAccessRepository, IFeatureRoleAccessRepository featureRoleAccessRepository)
        {
            _featuresRepository = featuresRepository;
            _featureRoleAccessRepository = featureRoleAccessRepository;
            _featureUserAccessRepository = featureUserAccessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the features list.
        /// </summary>
        /// <returns>Returns the list of features</returns>
        public ICollection<FeatureData> GetFeatures()
        {
            var featureData = _featuresRepository.GetFeatures();
            return Mapper.Map<ICollection<Data.Entity.Feature>, ICollection<FeatureData>>(featureData);
        }

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureSettingContent">Content of the feature setting.</param>
        /// <returns>Returns the status whether given data saved successfully or not</returns>
        public string SaveFeatureAccess(FeatureAccessSettingData featureSettingContent)
        {
            if (featureSettingContent != null)
            {
                var featureContent = Mapper.Map<FeatureAccessSettingData, Data.Entity.Feature>(featureSettingContent);
                _featuresRepository.SaveFeatureAccess(featureContent);
                return ResponseStatus.Success;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        public ICollection<FeatureCompanyAccess> GetCompaniesByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = _featureUserAccessRepository.GetCompaniesByFeatureId(featureId);
                return Mapper.Map<ICollection<FeatureUserAccessDTO>, ICollection<FeatureCompanyAccess>>(response);
            }
            return new List<FeatureCompanyAccess>();
        }

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        public ICollection<FeatureUserAccess> GetUsersByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = _featureUserAccessRepository.GetUsersByFeatureId(featureId);
                return Mapper.Map<ICollection<FeatureUserAccessDTO>, ICollection<FeatureUserAccess>>(response);
            }
            return new List<FeatureUserAccess>();
        }

        /// <summary>
        /// Gets the roles by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of roles accessing the given features</returns>
        public ICollection<FeatureRoleAccess> GetRolesByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = _featureRoleAccessRepository.GetRolesByFeatureId(featureId);
                return Mapper.Map<ICollection<FeatureRoleAccessDTO>, ICollection<FeatureRoleAccess>>(response);
            }
            return new List<FeatureRoleAccess>();
        }

        /// <summary>
        /// Deletes the feature access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        public string DeleteFeatureAccess(long id, string type)
        {
            var status = false;
            if (id > 0 && !string.IsNullOrWhiteSpace(type))
            {
                if (string.Equals(type, FeatureAccessWidget.Company) || string.Equals(type, FeatureAccessWidget.User))
                {
                    status = _featureUserAccessRepository.DeleteFeatureAccessCompanyOrUser(id);
                }
                else if (string.Equals(type, FeatureAccessWidget.Role))
                {
                    status = _featureRoleAccessRepository.DeleteFeatureAccessRole(id);
                }
                return status ? ResponseStatus.Success : ResponseStatus.NotFound;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessData">The feature role access data.</param>
        /// <returns>Returns the status weather given data saved successfully or not</returns>
        public string SaveFeatureRoleAccess(FeatureRoleAccessData featureRoleAccessData)
        {
            if (featureRoleAccessData != null)
            {
                var featureRoleAccessContent = Mapper.Map<FeatureRoleAccessData, Data.Entity.FeatureRoleAccess>(featureRoleAccessData);
                if (!_featureRoleAccessRepository.CheckFeatureRoleAccessAlreadyExist(featureRoleAccessContent.FeatureId, featureRoleAccessContent.CompanyId, featureRoleAccessContent.Role))
                {
                    _featureRoleAccessRepository.SaveFeatureRoleAccess(featureRoleAccessContent);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.AlreadyExist;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccess">The feature company access.</param>
        /// <returns>Returns status weather given companies data saved successfully</returns>
        public string SaveFeatureCompanyAccess(FeatureCompanyAccessData featureCompanyAccess)
        {
            if (featureCompanyAccess != null)
            {
                var featureCompanyAccessContent = Mapper.Map<FeatureCompanyAccessData, Data.Entity.FeatureUserAccess>(featureCompanyAccess);
                var featureAccessCompany = _featureUserAccessRepository.GetCompaniesByFeatureIdAndCompanyId(featureCompanyAccessContent.FeatureId, featureCompanyAccessContent.CompanyId);
                if (!featureAccessCompany.Any())
                {
                    var featureAccessUsers = _featureUserAccessRepository.GetUsersByFeatureIdAndCompanyId(featureCompanyAccessContent.FeatureId, featureCompanyAccessContent.CompanyId);
                    if (featureAccessUsers.Any())
                    {
                        foreach (var featureAccessUser in featureAccessUsers)
                        {
                            _featureUserAccessRepository.DeleteFeatureAccessCompanyOrUser(featureAccessUser.Id);
                        }
                    }
                    _featureUserAccessRepository.SaveFeatureUserAccess(featureCompanyAccessContent);
                    return  ResponseStatus.Success;
                }
                return ResponseStatus.AlreadyExist;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccess">The feature user access.</param>
        /// <returns>Returns status weather given users saved successfully</returns>
        public string SaveFeatureUserAccess(FeatureUserAccessData featureUserAccess)
        {
            if (featureUserAccess != null)
            {
                var featureUserAccessContent = Mapper.Map<FeatureUserAccessData, Data.Entity.FeatureUserAccess>(featureUserAccess);
                var featureAccessCompany = _featureUserAccessRepository.GetCompaniesByFeatureIdAndCompanyId(featureUserAccessContent.FeatureId, featureUserAccessContent.CompanyId);
                if (!featureAccessCompany.Any())
                {
                    var featureAccessUsers = _featureUserAccessRepository.GetUsersByFeatureIdAndUserId(featureUserAccessContent.FeatureId, featureUserAccess.UserId);
                    if (!featureAccessUsers.Any())
                    {
                        _featureUserAccessRepository.SaveFeatureUserAccess(featureUserAccessContent);
                        return ResponseStatus.Success;
                    }
                }
                return ResponseStatus.AlreadyExist;
            }
            return ResponseStatus.Invalid;
        }

        #endregion
    }
}