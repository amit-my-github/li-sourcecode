using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Access rights provider class
    /// </summary>
    public class AccessRightsProvider : BusinessBase, IAccessRightsProvider
    {
        #region Member variables

        /// <summary>
        /// The company access rights provider
        /// </summary>
        private readonly ICompanyAccessRightsProvider _companyAccessRightsProvider;

        /// <summary>
        /// The user access rights provider
        /// </summary>
        private readonly IUserAccessRightsProvider _userAccessRightsProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyAccessRightsProvider">The company access rights provider.</param>
        /// <param name="userAccessRightsProvider">The user access rights provider.</param>
        public AccessRightsProvider(string subSiteCode, ICompanyAccessRightsProvider companyAccessRightsProvider, IUserAccessRightsProvider userAccessRightsProvider)
        {
            _companyAccessRightsProvider = companyAccessRightsProvider;
            _userAccessRightsProvider = userAccessRightsProvider;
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
            _companyAccessRightsProvider.SubSiteCode = subSiteCode;
            _userAccessRightsProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyAccessRightsProvider.UiCultureCode = uiCultureCode;
            _userAccessRightsProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on company Id
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishersByCompany(int id)
        {
            return _companyAccessRightsProvider.GetPublishers(id);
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
            return _userAccessRightsProvider.GetPublishers(id, companyId);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information of publisher based on publisher Id
        /// </returns>
        public ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodesByPublisher(int? id, int companyId, int? userId, string searchText)
        {
            return userId.HasValue ? _userAccessRightsProvider.GetAccessCodes(id, userId.Value, companyId, searchText) : _companyAccessRightsProvider.GetAccessCodes(id, companyId, searchText);
        }

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile based on publisher Id
        /// </returns>
        public ICollection<AccessRightProfile> GetProfilesByPublisher(int? id)
        {
            return _companyAccessRightsProvider.GetProfilesByPublisher(id);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns deviated access codes
        /// </returns>
        public ICollection<string> UserDeviationAccessCodes(ICollection<int> accessCodeIds)
        {
            return _companyAccessRightsProvider.UserDeviationAccessCodes(accessCodeIds);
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
            return _companyAccessRightsProvider.GetCompanyAccessRightsDataByCompany(id);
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
            return _companyAccessRightsProvider.AccessRightProfiles(profileIds);
        }

        #endregion
    }
}