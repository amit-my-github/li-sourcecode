using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User role management class
    /// </summary>
    public class UserRoleManagement : BusinessBase, IUserRoleManagement
    {
        #region Member variables

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The security role repository
        /// </summary>
        private readonly ISecurityRoleRepository _securityRoleRepository;

        /// <summary>
        /// The custom filter adjustment
        /// </summary>
        private readonly ICustomFilterAdjustment _customFilterAdjustment;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRoleManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="securityRoleRepository">The security role repository.</param>
        /// <param name="customFilterAdjustment">The custom filter adjustment.</param>
        /// <param name="logger">The logger.</param>
        public UserRoleManagement(string subSiteCode, IUserManagementUnitOfWork userManagementUnitOfWork, IAppUserRoleRepository appUserRoleRepository, ISecurityRoleRepository securityRoleRepository, ICustomFilterAdjustment customFilterAdjustment, ILogger logger)
        {
            _userManagementUnitOfWork = userManagementUnitOfWork;
            _appUserRoleRepository = appUserRoleRepository;
            _securityRoleRepository = securityRoleRepository;
            _customFilterAdjustment = customFilterAdjustment;
            _logger = logger;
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
            _customFilterAdjustment.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAdjustment.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the user role assignment details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The login user identifier.</param>
        /// <returns>
        /// Returns user role details.
        /// </returns>
        public ICollection<SecurityRole> GetUserRoleAssignments(int userId, int loggedInUserId)
        {
            var userDetails = _userManagementUnitOfWork.AppUserRepository.GetUserDetailsForRoleAssignment(userId);
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(userId);
            var loggedInUserRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            var allRoles = GetAllRoles();
            var roleList = new List<SecurityRole>();
            if (userDetails != null)
            {
                roleList.AddRange(allRoles);
                if (roleList.HasItem())
                {
                    if (loggedInUserRoles.Contains(UserRole.CompanyAdministrator))
                    {
                        var companyAdminAllowedRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.InternalContentAdministrator, UserRole.LibraryCatalogAdministrator, UserRole.ContentApiUser };
                        roleList = roleList.Where(x => companyAdminAllowedRoles.Contains(x.Code)).ToList();
                        if (userRoles != null && userRoles.Any())
                        {
                            roleList.AddRange(allRoles.Where(x => userRoles.Contains(x.Code) && !companyAdminAllowedRoles.Contains(x.Code)).ToList());
                        }
                    }
                    roleList = FilteredRoles(roleList, userDetails);
                    if (userRoles != null && userRoles.Any())
                    {
                        foreach (var role in roleList.Where(role => userRoles.Contains(role.Code)))
                        {
                            role.IsAssigned = true;
                        }
                    }
                    roleList = DisableRoles(roleList);
                }
            }
            return roleList;
        }

        /// <summary>
        /// Saves the specified user role details.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <returns>
        /// return status as success if data save successfully in db otherwise invalid.
        /// </returns>
        public string Save(UserRoleAssignmentRequest userRoleAssignmentRequest)
        {
            if (userRoleAssignmentRequest == null)
            {
                return ResponseStatus.Invalid;
            }
            var userDetails = _userManagementUnitOfWork.AppUserRepository.GetUserDetailsForRoleAssignment(userRoleAssignmentRequest.UserId);
            var status = ResponseStatus.Success;
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(userRoleAssignmentRequest.UserId);
            var loggedInUserRoles = _appUserRoleRepository.GetUserRolesByUserId(userRoleAssignmentRequest.LoggedInUserId);
            List<string> assignedRoles = null;
            List<string> unassignedRoles = null;
            if (userRoleAssignmentRequest.Roles != null && userRoleAssignmentRequest.Roles.Any())
            {
                if (IsValidAssignment(userRoleAssignmentRequest.Roles, loggedInUserRoles, userRoles))
                {
                    if (userDetails != null)
                    {
                        if (!userDetails.AllowLibraryCatalog)
                        {
                            userRoleAssignmentRequest.Roles.Remove(UserRole.LibraryCatalogAdministrator);
                            userRoleAssignmentRequest.Roles.Remove(UserRole.LibraryCatalogPublicPageAdministrator);
                        }
                        if (!userDetails.AllowInternalContent)
                        {
                            userRoleAssignmentRequest.Roles.Remove(UserRole.InternalContentAdministrator);
                        }
                        if (!userDetails.AllowAccessToContentApi)
                        {
                            userRoleAssignmentRequest.Roles.Remove(UserRole.ContentApiUser);
                        }
                    }
                    if (userRoles != null && userRoles.Any())
                    {
                        assignedRoles = userRoleAssignmentRequest.Roles.Where(x => !userRoles.Contains(x)).ToList();
                        foreach (var role in assignedRoles)
                        {
                            _appUserRoleRepository.AddUserRole(userRoleAssignmentRequest.UserId, role);
                        }
                        unassignedRoles = userRoles.Where(x => !userRoleAssignmentRequest.Roles.Contains(x)).ToList();
                        foreach (var role in unassignedRoles)
                        {
                            _appUserRoleRepository.DeleteUserRole(userRoleAssignmentRequest.UserId, role);
                        }
                    }
                    else
                    {
                        foreach (var role in userRoleAssignmentRequest.Roles)
                        {
                            _appUserRoleRepository.AddUserRole(userRoleAssignmentRequest.UserId, role);
                        }
                        assignedRoles = userRoleAssignmentRequest.Roles.ToList();
                    }
                }
                else
                {
                    status = ResponseStatus.Invalid;
                }
            }
            else
            {
                _appUserRoleRepository.DeleteAllUserRolesByUserId(userRoleAssignmentRequest.UserId);
                unassignedRoles = userRoles.ToList();
            }
            if (status == ResponseStatus.Success)
            {
                Log(userRoleAssignmentRequest, assignedRoles, unassignedRoles);
            }
            return status;
        }

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>
        /// Returns list of security roles.
        /// </returns>
        public ICollection<SecurityRole> GetAllRoles()
        {
            var roles = _securityRoleRepository.GetAllRoles();
            return Mapper.Map<List<SecurityRoleDTO>, List<SecurityRole>>(roles);
        }

        /// <summary>
        /// Determines whether the specified user roles is accessible.
        /// </summary>
        /// <param name="userRoles">The user roles.</param>
        /// <param name="allowedRoles">The allowed roles.</param>
        /// <param name="excludedRoles">The excluded roles.</param>
        /// <returns>
        ///   <c>true</c> if the specified user roles is accessible; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsAccessible(ICollection<string> userRoles, ICollection<string> allowedRoles, ICollection<string> excludedRoles)
        {
            // NOTE: SEQUENCE OF THE CHECKS IN THIS METHOD MATTERS!
            if (userRoles != null && userRoles.Count > 0)
            {
                if (excludedRoles != null && excludedRoles.Count > 0 && excludedRoles.Any(userRoles.Contains))
                {
                    return false;
                }
                if (allowedRoles != null && allowedRoles.Count > 0 && allowedRoles.Any(userRoles.Contains))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Filtered the roles.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Returns filtered list of user roles
        /// </returns>
        private static List<SecurityRole> FilteredRoles(List<SecurityRole> roles, AppUserDTO userDetails)
        {
            if (!userDetails.AllowInternalContent)
            {
                roles.RemoveAll(x => x.Code == UserRole.InternalContentAdministrator);
            }
            if (!userDetails.AllowLibraryCatalog)
            {
                roles.RemoveAll(x => x.Code == UserRole.LibraryCatalogAdministrator);
                roles.RemoveAll(x => x.Code == UserRole.LibraryCatalogPublicPageAdministrator);
            }
            if (!userDetails.AllowAccessToContentApi)
            {
                roles.RemoveAll(x => x.Code == UserRole.ContentApiUser);
            }
            if (!(userDetails.IsPublisher.HasValue && userDetails.IsPublisher.Value))
            {
                roles.RemoveAll(x => x.Code == UserRole.PublisherShopAdministrator);
            }
            return roles;
        }

        /// <summary>
        /// Disables roles from one group depending on selection form another group.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <returns>
        /// Returns role details.
        /// </returns>
        private static List<SecurityRole> DisableRoles(List<SecurityRole> roles)
        {
            foreach (var code in roles.Where(role => role.IsAssigned).Select(r => r.Code))
            {
                if (UserRole.SuperAdministrators.Contains(code))
                {
                   SetRoleData(roles, UserRole.CompanyAdministrators);
                }
                else if (UserRole.CompanyAdministrators.Contains(code))
                {
                    SetRoleData(roles, UserRole.SuperAdministrators);
                }
            }
            return roles;
        }

        /// <summary>
        /// Determines whether is valid assignment for the specified roles.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="loggedInUserRoles">The logged in user roles.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <returns>
        /// returns true if valid assignment of roles for the specified user otherwise false.
        /// </returns>
        private bool IsValidAssignment(ICollection<string> roles, ICollection<string> loggedInUserRoles, ICollection<string> userRoles)
        {
            var allRoles = GetAllRoles();
            var isInList1 = roles.Any(role => UserRole.SuperAdministrators.Contains(role));
            var isInList2 = roles.Any(role => UserRole.CompanyAdministrators.Contains(role));
            var isValidRole = IsValidAssignmentForCompany(roles, loggedInUserRoles, isInList2, userRoles);
            foreach (var selectedRole in roles)
            {
                if (isValidRole)
                {
                    isValidRole = allRoles.Any(a => a.Code.Contains(selectedRole));
                }
            }
            if (roles.Any(role => string.Equals(role, UserRole.AcademicEBookshopAdministrator, StringComparison.OrdinalIgnoreCase)) && roles.Count > 1)
            {
                isValidRole = false;
            }
            else if (roles.Any(role => string.Equals(role, UserRole.SsoAdministrator, StringComparison.OrdinalIgnoreCase)) && roles.Count > 1)
            {
                isValidRole = false;
            }
            else if (loggedInUserRoles.Any(role => UserRole.CompanyAdministrators.Contains(role)) && isValidRole && roles.Any(r => UserRole.SuperAdministrators.Contains(r) && !userRoles.Contains(r)))
            {
                isValidRole = false;
            }
            return isValidRole && !(isInList1 && isInList2);
        }

        /// <summary>
        /// Determines whether is valid assignment if loggedin user is company admin.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="loggedInUserRoles">The logged in user roles.</param>
        /// <param name="isInCompanyAdministrators">if set to true if the role present in company administrators list</param>
        /// <param name="userRoles">The user roles.</param>
        /// <returns>
        /// Returns true check the role assignment for requested role to insert in db.
        /// </returns>
        private static bool IsValidAssignmentForCompany(IEnumerable<string> roles, IEnumerable<string> loggedInUserRoles, bool isInCompanyAdministrators, ICollection<string> userRoles)
        {
            var isValidRole = true;
            if (isInCompanyAdministrators && loggedInUserRoles.Any(x => x.Equals(UserRole.CompanyAdministrator)))
            {
                foreach (var role in roles)
                {
                    if (isValidRole)
                    {
                        isValidRole = UserRole.CompanyAdminAllowedRoles.Any(a => a.Contains(role)) || userRoles.Contains(role);
                    }
                }
            }
            return isValidRole;
        }

        /// <summary>
        /// Logs the specified user role assignment request.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <param name="assignedRoles">The assigned roles.</param>
        /// <param name="unassignedRoles">The unassigned roles.</param>
        private void Log(UserRoleAssignmentRequest userRoleAssignmentRequest, ICollection<string> assignedRoles, ICollection<string> unassignedRoles)
        {
            if ((assignedRoles != null && assignedRoles.Count > 0) || (unassignedRoles != null && unassignedRoles.Count > 0))
            {
                var assignedRolesText = assignedRoles != null && assignedRoles.Count > 0 ? "[Roles granted]: " + string.Join(", ", assignedRoles) : string.Empty;
                var unassignedRolesText = unassignedRoles != null && unassignedRoles.Count > 0 ? "[Roles revoked]: " + string.Join(", ", unassignedRoles) : string.Empty;
                var linefeedText = !string.IsNullOrWhiteSpace(assignedRolesText) && !string.IsNullOrWhiteSpace(unassignedRolesText) ? UsageLoggingControlCharacters.Linefeed : string.Empty;
                var logExternalDossierDetails = new ApplicationUsageLog
                {
                    EventId = EventType.UserRoleManagement,
                    UserId = userRoleAssignmentRequest.UserId,
                    ChangesMade = assignedRolesText + linefeedText + unassignedRolesText,
                    Timestamp = DateTime.Now,
                    ChangesMadeByUserId = userRoleAssignmentRequest.LoggedInUserId
                };
                _logger.LogApplicationUsage(logExternalDossierDetails);
            }
        }

        /// <summary>
        /// Sets the role data.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="adminRoles">The admin roles.</param>
        private static void SetRoleData(List<SecurityRole> roles, ICollection<string> adminRoles)
        {
            foreach (var first in roles.Where(role2 => adminRoles.Contains(role2.Code)).Select(role2 => roles.Find(x => x.Code == role2.Code)).Where(first => first != null))
            {
                first.IsEnable = false;
            }
        }

        #endregion
    }
}
