using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.User;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Alert adjustment class.
    /// </summary>
    public class AlertAdjustment : BusinessBase, IAlertAdjustment
    {

        #region Member variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The homepage awareness repository
        /// </summary>
        private readonly IHomepageAwarenessRepository _homepageAwarenessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertAdjustment"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="homepageAwarenessRepository">The homepage awareness repository.</param>
        public AlertAdjustment(string subSiteCode, IAlertRepository alertRepository, ISharedAlertRepository sharedAlertRepository, IHomepageAwarenessRepository homepageAwarenessRepository)
        {
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _homepageAwarenessRepository = homepageAwarenessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adjusts the alert ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="removeUserRequest">The remove user request.</param>
        public void AdjustAlertOwnership(int userId, RemoveUserRequest removeUserRequest)
        {
            if (removeUserRequest != null && removeUserRequest.AlertIds != null && removeUserRequest.AlertIds.Any() && removeUserRequest.AlertIds.ContainsKey(userId) && removeUserRequest.NewOwnerUserId != 0)
            {
                var alertIds = removeUserRequest.AlertIds[userId].ToList();
                if (alertIds.HasItem())
                {
                    _alertRepository.ChangeAlertOwnerOnDelete(userId, removeUserRequest.NewOwnerUserId, alertIds);
                    _sharedAlertRepository.ChangeAlertOwnerOnDelete(removeUserRequest.NewOwnerUserId, alertIds);
                    _sharedAlertRepository.RemoveHeaderMappingForDeletedUsers(removeUserRequest.NewOwnerUserId);
                }
            }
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
            if (dependencyAdjustmentInfo != null)
            {
                _sharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _homepageAwarenessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                if (dependencyAdjustmentInfo.IsNew) //A new employee is created in a company
                {
                    _sharedAlertRepository.AdjustAlertAccessForNewUser(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                }
                else
                {
                    if (dependencyAdjustmentInfo.IsEditWithMove) //Employee is moved to another company
                    {
                        _sharedAlertRepository.Delete(dependencyAdjustmentInfo.UserId);
                        _homepageAwarenessRepository.Delete(dependencyAdjustmentInfo.UserId);
                        _sharedAlertRepository.AdjustAlertAccessMoveToAnotherCompany(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId);
                        _sharedAlertRepository.RemoveHeaderMappingForDeletedUsers(dependencyAdjustmentInfo.UserId);
                        _sharedAlertRepository.AdjustAlertAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);

                    }
                    else //Employee is moved to another department of the same company
                    {
                        _homepageAwarenessRepository.DeleteByDepartment(dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.OldDepartmentName);
                        _sharedAlertRepository.DeleteByDepartment(dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.OldDepartmentName);
                        _sharedAlertRepository.RemoveHeaderMappingForDeletedUsers(dependencyAdjustmentInfo.UserId);
                        _sharedAlertRepository.AdjustAlertAccessMoveToAnotherDepartment(dependencyAdjustmentInfo.CompanyId, dependencyAdjustmentInfo.UserId, dependencyAdjustmentInfo.DepartmentName);
                    }
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.Failure;
        }

        #endregion
    }
}
