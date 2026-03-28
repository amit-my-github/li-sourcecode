using LI.BusinessLayer.AccessCode.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AccessCode;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Internal knowhow access code provider class
    /// </summary>
    public class InternalKnowhowAccessCodeProvider : BusinessBase, IInternalKnowhowAccessCodeProvider
    {
        #region Member variables

        /// <summary>
        /// The internal knowhow access configuration reader
        /// </summary>
        private readonly IInternalKnowhowAccessConfigReader _internalKnowhowAccessConfigReader;

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessCodeUnitOfWork _accessCodeUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalKnowhowAccessCodeProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="internalKnowhowAccessConfigReader">The internal knowhow access configuration reader.</param>
        /// <param name="accessCodeUnitOfWork">The access code unit of work.</param>
        public InternalKnowhowAccessCodeProvider(string subSiteCode, IInternalKnowhowAccessConfigReader internalKnowhowAccessConfigReader, IAccessCodeUnitOfWork accessCodeUnitOfWork)
        {
            _internalKnowhowAccessConfigReader = internalKnowhowAccessConfigReader;
            _accessCodeUnitOfWork = accessCodeUnitOfWork;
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
            _internalKnowhowAccessConfigReader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _internalKnowhowAccessConfigReader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public ICollection<string> GetAccessCodes(int companyId, int? userId, bool fetchAllSubSiteCode)
        {
            var internalAccessCodes = new List<string>();
            var companyAccessCodes = _accessCodeUnitOfWork.AccessCodeRepository.GetCompanyAccessCodes(companyId);
            if (companyAccessCodes != null && companyAccessCodes.Count > 0)
            {
                var internalKnowhowAccessData = _internalKnowhowAccessConfigReader.GetConfiguration(companyId);
                if (internalKnowhowAccessData != null && internalKnowhowAccessData.AccessCodes != null && internalKnowhowAccessData.AccessCodes.Count > 0)
                {
                    var expressionSafeCompanyAccessCodes = companyAccessCodes;
                    var validAccessCodes = internalKnowhowAccessData.AccessCodes.Where(a => expressionSafeCompanyAccessCodes.Contains(a.AccessCode)).Select(a => a).ToList();
                    if (validAccessCodes.Count > 0)
                    {
                        internalAccessCodes = FilterAccessCode(userId, fetchAllSubSiteCode, validAccessCodes);
                    }
                }
            }
            return internalAccessCodes;
        }

        /// <summary>
        /// Filters the access code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> [fetch all sub site code].</param>
        /// <param name="validAccessCodes">The valid access codes.</param>
        /// <returns>
        /// Returns access code
        /// </returns>
        private List<string> FilterAccessCode(int? userId, bool fetchAllSubSiteCode, List<InternalKnowhowAccessCode> validAccessCodes)
        {
            var internalAccessCodes = new List<string>();
            AppUserDTO user = null;
            List<AppUser_ExtraData> userData = null;
            if (userId.HasValue && userId.Value > 0)
            {
                user = _accessCodeUnitOfWork.AppUserRepository.GetBasicInformation(userId.Value);
                userData = _accessCodeUnitOfWork.AppUserExtraDataRepository.GetUserExtraData(userId.Value);
            }

            foreach (var accessCode in validAccessCodes)
            {
                if (!fetchAllSubSiteCode && accessCode.SubSiteCodes != null && !accessCode.SubSiteCodes.Contains(SubSiteCode)) continue;
                if (userId.HasValue && userId.Value > 0)
                {
                    if (string.Equals(accessCode.AllowType, InternalKnowhowAccessAllowType.All, StringComparison.OrdinalIgnoreCase))
                    {
                        internalAccessCodes.Add(accessCode.AccessCode);
                    }
                    else if (string.Equals(accessCode.AllowType, InternalKnowhowAccessAllowType.Restricted, StringComparison.OrdinalIgnoreCase) && accessCode.AllowFilters != null && accessCode.AllowFilters.Count > 0)
                    {
                        foreach (var filter in accessCode.AllowFilters)
                        {
                            if (!IsAllowedAccessCode(user, userData, filter)) continue;
                            internalAccessCodes.Add(accessCode.AccessCode);
                            break;
                        }
                    }
                }
                else
                {
                    internalAccessCodes.Add(accessCode.AccessCode);
                }
            }
            return internalAccessCodes;
        }

        /// <summary>
        /// Gets the access codes with sub site.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public IDictionary<int, ICollection<string>> GetAccessCodesWithSubSite(int companyId, int? userId)
        {
            var internalAccessCodes = new Dictionary<int, ICollection<string>>();
            var companyAccessCodes = _accessCodeUnitOfWork.AccessCodeRepository.GetCompanyAccessCodeData(companyId);
            if (companyAccessCodes != null && companyAccessCodes.Count > 0)
            {
                var internalKnowhowAccessData = _internalKnowhowAccessConfigReader.GetConfiguration(companyId);
                if (internalKnowhowAccessData != null && internalKnowhowAccessData.AccessCodes != null && internalKnowhowAccessData.AccessCodes.Count > 0)
                {
                    var lamdaExpressionSafecompanyAccessCodes = companyAccessCodes.Select(a => a.AccessCode1).ToList();
                    var validAccessCodes = internalKnowhowAccessData.AccessCodes.Where(a => lamdaExpressionSafecompanyAccessCodes.Contains(a.AccessCode)).Select(a => a).ToList();
                    if (validAccessCodes.Count > 0)
                    {
                        AppUserDTO user = null;
                        List<AppUser_ExtraData> userData = null;
                        if (userId.HasValue && userId.Value > 0)
                        {
                            user = _accessCodeUnitOfWork.AppUserRepository.GetBasicInformation(userId.Value);
                            userData = _accessCodeUnitOfWork.AppUserExtraDataRepository.GetUserExtraData(userId.Value);
                        }
                        foreach (var accessCode in validAccessCodes)
                        {
                            var loopSafeCode = accessCode.AccessCode;
                            var accessCodeDto = companyAccessCodes.Where(a => string.Equals(a.AccessCode1, loopSafeCode)).Select(a => a).First();
                            var subSites = internalAccessCodes.ContainsKey(accessCodeDto.AccessCodeID) && internalAccessCodes[accessCodeDto.AccessCodeID] != null ? internalAccessCodes[accessCodeDto.AccessCodeID] as List<string> : new List<string>();
                            FillSubSite(userId, accessCode, subSites, user, userData);
                            if (!subSites.HasItem()) continue;
                            if (internalAccessCodes.ContainsKey(accessCodeDto.AccessCodeID))
                            {
                                internalAccessCodes[accessCodeDto.AccessCodeID] = subSites;
                            }
                            else
                            {
                                internalAccessCodes.Add(accessCodeDto.AccessCodeID, subSites);
                            }
                        }
                    }
                }
            }
            return internalAccessCodes;
        }

        /// <summary>
        /// Fills the sub site.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCode">The access code.</param>
        /// <param name="subSites">The sub sites.</param>
        /// <param name="user">The user.</param>
        /// <param name="userData">The user data.</param>
        private static void FillSubSite(int? userId, InternalKnowhowAccessCode accessCode, List<string> subSites, AppUserDTO user, List<AppUser_ExtraData> userData)
        {
            if (userId.HasValue && userId.Value > 0)
            {
                if (string.Equals(accessCode.AllowType, InternalKnowhowAccessAllowType.All, StringComparison.OrdinalIgnoreCase))
                {
                    SetSubSite(accessCode, subSites);
                }
                else if (string.Equals(accessCode.AllowType, InternalKnowhowAccessAllowType.Restricted, StringComparison.OrdinalIgnoreCase) && accessCode.AllowFilters != null && accessCode.AllowFilters.Count > 0)
                {
                    foreach (var filter in accessCode.AllowFilters)
                    {
                        if (!IsAllowedAccessCode(user, userData, filter)) continue;
                        SetSubSite(accessCode, subSites);
                        break;
                    }
                }
            }
            else
            {
                SetSubSite(accessCode, subSites);
            }
        }

        /// <summary>
        /// Sets the sub site.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <param name="subSites">The sub sites.</param>
        private static void SetSubSite(InternalKnowhowAccessCode accessCode, List<string> subSites)
        {
            if (accessCode.SubSiteCodes.HasItem())
            {
                subSites.AddRange(accessCode.SubSiteCodes);
            }
            else
            {
                subSites.Add(InternalKnowhowAccessAllowType.All);
            }
        }

        /// <summary>
        /// Determines whether access code is allowed for the specified user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns true if allowed; otherwise false.</returns>
        private static bool IsAllowedAccessCode(AppUserDTO user, List<AppUser_ExtraData> userData, InternalKnowhowAccessFilter filter)
        {
            return IsUserInformationMatch(user, filter) || IsUserExtraDataMatch(userData, filter);
        }

        /// <summary>
        /// Determines whether the specified user's information match.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns true if match; otherwise false.</returns>
        private static bool IsUserInformationMatch(AppUserDTO user, InternalKnowhowAccessFilter filter)
        {
            var isMatch = false;
            if (user != null)
            {
                if (string.Equals(filter.Attribute, InternalKnowhowAccessFixedField.Department, StringComparison.OrdinalIgnoreCase) && string.Equals(filter.Value, user.Department, StringComparison.Ordinal))
                {
                    isMatch = true;
                }
                else if (string.Equals(filter.Attribute, InternalKnowhowAccessFixedField.Email, StringComparison.OrdinalIgnoreCase) && string.Equals(filter.Value, user.Email, StringComparison.Ordinal))
                {
                    isMatch = true;
                }
                else if (string.Equals(filter.Attribute, InternalKnowhowAccessFixedField.FullName, StringComparison.OrdinalIgnoreCase) && string.Equals(filter.Value, user.FullName, StringComparison.Ordinal))
                {
                    isMatch = true;
                }
                else if (string.Equals(filter.Attribute, InternalKnowhowAccessFixedField.FunctionArea, StringComparison.OrdinalIgnoreCase) && string.Equals(filter.Value, user.FunctionArea, StringComparison.Ordinal))
                {
                    isMatch = true;
                }
            }
            return isMatch;
        }

        /// <summary>
        /// Determines whether the specified user's extra data match.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns true if match; otherwise false.</returns>
        private static bool IsUserExtraDataMatch(List<AppUser_ExtraData> userData, InternalKnowhowAccessFilter filter)
        {
            if (userData != null && userData.Count > 0)
            {
                var count = userData.Count(data => string.Equals(filter.Attribute, data.FieldName, StringComparison.OrdinalIgnoreCase) && string.Equals(filter.Value, data.FieldValue, StringComparison.Ordinal));
                if (count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion
    }
}
