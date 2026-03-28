using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Dependency adjustment class for dossier, alert and custom filter.
    /// </summary>
    public class DependencyAdjustment : BusinessBase, IDependencyAdjustment
    {
        #region Member variables

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The dossier adjustment
        /// </summary>
        private readonly IDossierAdjustment _dossierAdjustment;

        /// <summary>
        /// The alert adjustment
        /// </summary>
        private readonly IAlertAdjustment _alertAdjustment;

        /// <summary>
        /// The custom filter adjustment
        /// </summary>
        private readonly ICustomFilterAdjustment _customFilterAdjustment;

        #endregion

        #region Constructors & Finalizers


        /// <summary>
        /// Initializes a new instance of the <see cref="DependencyAdjustment"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="dossierAdjustment">The dossier adjustment.</param>
        /// <param name="alertAdjustment">The alert adjustment.</param>
        /// <param name="customFilterAdjustment">The custom filter adjustment.</param>
        public DependencyAdjustment(string subSiteCode, IAppUserRoleRepository appUserRoleRepository, IDossierAdjustment dossierAdjustment, IAlertAdjustment alertAdjustment, ICustomFilterAdjustment customFilterAdjustment)
        {
            _appUserRoleRepository = appUserRoleRepository;
            _dossierAdjustment = dossierAdjustment;
            _alertAdjustment = alertAdjustment;
            _customFilterAdjustment = customFilterAdjustment;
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
            _dossierAdjustment.SubSiteCode = subSiteCode;
            _alertAdjustment.SubSiteCode = subSiteCode;
            _customFilterAdjustment.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAdjustment.UiCultureCode = uiCultureCode;
            _alertAdjustment.UiCultureCode = uiCultureCode;
            _customFilterAdjustment.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adjusts the ownership.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        public void AdjustOwnership(RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest == null)
            {
                return;
            }
            foreach (var userId in removeUserRequest.UserIds)
            {
                var userRoles = _appUserRoleRepository.GetUserRolesByUserId(userId);
                UserManagement.AddDefaultRoles(userRoles);
                if (!UserRoleManagement.IsAccessible(userRoles, new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }), null))
                {
                    //Change dossier ownership
                    _dossierAdjustment.AdjustDossierOwnership(userId, removeUserRequest);

                    //Change dossier note ownership
                    _dossierAdjustment.AdjustDossierNoteOwnership(userId);

                    //Change alert ownership
                    _alertAdjustment.AdjustAlertOwnership(userId, removeUserRequest);

                    //Change preselection profile ownership
                    _customFilterAdjustment.AdjustCustomFilterOwnership(userId, removeUserRequest);
                }
            }
        }

        /// <summary>
        /// Adjusts the dossier access.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string AdjustDossierAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo)
        {
            return _dossierAdjustment.AdjustDossierAccess(dependencyAdjustmentInfo);
        }

        /// <summary>
        /// Adjusts the alert access.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string AdjustAlertAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo)
        {
            return _alertAdjustment.AdjustAlertAccess(dependencyAdjustmentInfo);
        }

        /// <summary>
        /// Resets the custom filter sharing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string ResetCustomFilterSharing(int userId, int companyId)
        {
            return _customFilterAdjustment.ResetCustomFilterSharing(userId, companyId);
        }

        #endregion
    }
}
