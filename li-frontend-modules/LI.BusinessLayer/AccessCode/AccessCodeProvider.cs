using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AccessCode;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Access code provider class
    /// </summary>
    public class AccessCodeProvider : BusinessBase, IAccessCodeProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier note public access code suffix
        /// </summary>
        public const string DossierNotePublicAccessCodeSuffix = "PUBLIC";

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessCodeUnitOfWork _accessCodeUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The internal knowhow access code provider
        /// </summary>
        private readonly IInternalKnowhowAccessCodeProvider _internalKnowhowAccessCodeProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="accessCodeUnitOfWork">The access code unit of work.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="internalKnowhowAccessCodeProvider">The internal knowhow access code provider.</param>
        public AccessCodeProvider(string subSiteCode, IAccessCodeCache accessCodeCache, IAccessCodeUnitOfWork accessCodeUnitOfWork, ISubSiteInformation subSiteInformation, IInternalKnowhowAccessCodeProvider internalKnowhowAccessCodeProvider)
        {
            _accessCodeCache = accessCodeCache;
            _accessCodeUnitOfWork = accessCodeUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _internalKnowhowAccessCodeProvider = internalKnowhowAccessCodeProvider;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
            _internalKnowhowAccessCodeProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _internalKnowhowAccessCodeProvider.UiCultureCode = uiCultureCode;
        }


        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        public AccessCodeDetail GetAccessCodesByUser(int userId, int companyId)
        {
            return GetAccessCodes(companyId, userId, false);
        }

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        public AccessCodeDetail GetAccessCodesByCompany(int companyId)
        {
            return GetAccessCodes(companyId, null, false);
        }

        /// <summary>
        /// Gets all sub site access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        public AccessCodeDetail GetAllSubSiteAccessCodesByUser(int userId, int companyId)
        {
            return GetAccessCodes(companyId, userId, true);
        }

        /// <summary>
        /// Gets all sub site access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        public AccessCodeDetail GetAllSubSiteAccessCodesByCompany(int companyId)
        {
            return GetAccessCodes(companyId, null, true);
        }

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        public ICollection<string> GetFreeAccessCodes(int companyId)
        {
            return GetFreeAccessCodes(companyId, false);
        }

        /// <summary>
        /// Gets all sub site free access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        public ICollection<string> GetAllSubSiteFreeAccessCodes(int companyId)
        {
            return GetFreeAccessCodes(companyId, true);
        }

        /// <summary>
        /// Gets the excluded access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        public ICollection<string> GetExcludedAccessCodesByCompany(int companyId)
        {
            return GetExcludedAccessCodesByCompany(companyId, false);
        }

        /// <summary>
        /// Gets all sub site excluded access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        public ICollection<string> GetAllSubSiteExcludedAccessCodesByCompany(int companyId)
        {
            return GetExcludedAccessCodesByCompany(companyId, true);
        }

        /// <summary>
        /// Gets the internal content access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns internal content access code
        /// </returns>
        public static string GetInternalContentAccessCode(int companyId, string subSiteCode)
        {
            var template = ApplicationConfigurationManager.GetKey(ConfigKeys.AccessCodeTemplateUpload, subSiteCode, string.Empty);
            return Regex.Replace(template, "@COMPID@", companyId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Gets the excluded sources.
        /// </summary>
        /// <returns>
        /// Returns exclude sources.
        /// </returns>
        public ICollection<int> GetExcludedSourcesId()
        {
            List<int> sourcesId = null;
            _accessCodeUnitOfWork.PublicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var data = _accessCodeUnitOfWork.PublicationTitleRepository.GetExcludedSourcesId();
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                sourcesId = data.Tables[0].AsEnumerable().Select(dr => dr.Field<int>("SourceId")).Distinct().ToList();
            }
            return sourcesId;
        }

        /// <summary>
        /// Gets the dossier note public access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier note public access code
        /// </returns>
        public string GetDossierNotePublicAccessCode(long dossierId)
        {
            return GetDossierNoteAccessCode(dossierId, DossierNotePublicAccessCodeSuffix);
        }

        /// <summary>
        /// Gets the dossier note private access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier note private access code
        /// </returns>
        public string GetDossierNotePrivateAccessCode(long dossierId, int userId)
        {
            return GetDossierNoteAccessCode(dossierId, userId.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Gets the dossier note access codes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier note access codes
        /// </returns>
        public ICollection<string> GetDossierNoteAccessCodes(long dossierId, int userId)
        {
            return new List<string> {GetDossierNotePublicAccessCode(dossierId), GetDossierNotePrivateAccessCode(dossierId, userId)};
        }

        /// <summary>
        /// Gets the library catalog access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns company catalog access code
        /// </returns>
        public static string GetLibraryCatalogAccessCode(int companyId, string subSiteCode)
        {
            var template = ApplicationConfigurationManager.GetKey(ConfigKeys.AccessCodeTemplateLibraryCatalog, subSiteCode, string.Empty);
            return Regex.Replace(template, "@COMPID@", companyId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Gets the user deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="enableEnhancedInternalKnowhowAccess">The enable enhanced internal knowhow access.</param>
        /// <returns>
        /// Returns Deviation cache
        /// </returns>
        public DeviationCache GetUserDeviation(int userId, int companyId, bool? enableEnhancedInternalKnowhowAccess)
        {
            return _accessCodeCache.GetUserDeviation(userId) ?? FillUserDeviationCache(userId, companyId, enableEnhancedInternalKnowhowAccess);
        }

        /// <summary>
        /// Gets the excluded access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        private ICollection<string> GetExcludedAccessCodesByCompany(int companyId, bool fetchAllSubSiteCode)
        {
            var subSiteCodeForCache = fetchAllSubSiteCode ? null : SubSiteCode;
            var cache = _accessCodeCache.GetCompanyExcludedAccessCodeCache(companyId, subSiteCodeForCache) ?? FillExcludedAccessCodeCache(companyId, fetchAllSubSiteCode);
            return cache.AccessCodes;
        }

        /// <summary>
        /// Fills the excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> [fetch all sub site code].</param>
        /// <returns>
        /// Returns Excluded access code cache
        /// </returns>
        private ExcludedAccessCodeCache FillExcludedAccessCodeCache(int companyId, bool fetchAllSubSiteCode)
        {
            var excludedAccessCodeCache = new ExcludedAccessCodeCache
                {
                    Timestamp = DateTime.Now
                };
            int? subSiteId = null;
            if (!fetchAllSubSiteCode)
            {
                subSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            }
            _accessCodeUnitOfWork.CompanyAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var data = _accessCodeUnitOfWork.CompanyAccessRepository.GetExcludedAccessCodes(companyId, subSiteId);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                excludedAccessCodeCache.AccessCodes = data.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("AccessCode")).ToList();
            }
            _accessCodeCache.SetCompanyExcludedAccessCodeCache(companyId, fetchAllSubSiteCode ? null : SubSiteCode, excludedAccessCodeCache);
            return excludedAccessCodeCache;
        }

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        private ICollection<string> GetFreeAccessCodes(int companyId, bool fetchAllSubSiteCode)
        {
            var companyCache = _accessCodeCache.GetCompanyFreeAccessCodeCache(companyId) ?? FillCompanyFreeAccessCodeCache(companyId);
            return companyCache != null && companyCache.AccessCodes != null && companyCache.AccessCodes.Count > 0
                ? fetchAllSubSiteCode ? companyCache.AccessCodes.Select(c => c.AccessCode).Distinct().ToList() : companyCache.AccessCodes.Where(c => string.Equals(SubSiteCode, c.SubSiteCode, StringComparison.Ordinal)).Select(c => c.AccessCode).Distinct().ToList()
                : new List<string>();
        }

        /// <summary>
        /// Fills the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Free access code cache data
        /// </returns>
        private FreeAccessCodeCache FillCompanyFreeAccessCodeCache(int companyId)
        {
            var freeAccessCodeCacheData = new FreeAccessCodeCache
                {
                    Timestamp = DateTime.Now
                };
            _accessCodeUnitOfWork.AccessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var data = _accessCodeUnitOfWork.AccessCodeRepository.GetFreeAccessCodeWithSubSite(companyId);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                var subSites = _accessCodeUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccess(companyId);
                freeAccessCodeCacheData.AccessCodes = data.Tables[0].AsEnumerable().Where(dr => subSites.Contains(dr.Field<string>("Code"))).Select(dr => new FreeAccessCodeCacheItem {AccessCode = dr.Field<string>("AccessCode"), SubSiteCode = dr.Field<string>("Code")}).ToList();
            }
            _accessCodeCache.SetCompanyFreeAccessCodeCache(companyId, freeAccessCodeCacheData);
            return freeAccessCodeCacheData;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns access detail
        /// </returns>
        private AccessCodeDetail GetAccessCodes(int companyId, int? userId, bool fetchAllSubSiteCode)
        {
            var subSiteCodeForCache = fetchAllSubSiteCode ? null : SubSiteCode;
            var companyCache = _accessCodeCache.GetCompanyAccessCode(companyId, subSiteCodeForCache) ?? FillCompanyAccessCodeCache(companyId, fetchAllSubSiteCode);
            if (userId.HasValue && userId.Value > 0)
            {
                var deviationCache = GetUserDeviation(userId.Value, companyId, companyCache.EnableEnhancedInternalKnowhowAccess);
                var hasDeviation = deviationCache != null && deviationCache.HasDeviation;
                if (hasDeviation)
                {
                    var userCache = _accessCodeCache.GetUserAccessCode(userId.Value, subSiteCodeForCache);
                    if (userCache == null || userCache.Timestamp < companyCache.Timestamp)
                    {
                        userCache = FillUserAccessCodeCache(companyId, userId.Value, fetchAllSubSiteCode, companyCache);
                    }
                    return new AccessCodeDetail
                    {
                        AccessCodes = userCache != null ? userCache.All() : companyCache.All()
                    };
                }
            }
            return new AccessCodeDetail
            {
                AccessCodes = companyCache.All()
            };
        }

        /// <summary>
        /// Fills the user deviation cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="enableEnhancedInternalKnowhowAccess">if set to <c>true</c> enable enhanced internal knowhow access.</param>
        /// <returns>
        /// Returns Deviation cache
        /// </returns>
        private DeviationCache FillUserDeviationCache(int userId, int companyId, bool? enableEnhancedInternalKnowhowAccess)
        {
            if (!enableEnhancedInternalKnowhowAccess.HasValue)
            {
                var companySettings = _accessCodeUnitOfWork.CompanyRepository.GetAccessCodeRelatedSettings(companyId);
                enableEnhancedInternalKnowhowAccess = companySettings != null && companySettings.EnableEnhancedInternalKnowHowAccess;
            }
            _accessCodeUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _accessCodeUnitOfWork.UserLevelAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var hasDeviation = _accessCodeUnitOfWork.UserAccessRepository.HasDeviationForUser(userId, null);
            var hasUserLevelDeviation = _accessCodeUnitOfWork.UserLevelAccessRepository.HasDeviationForUser(userId, null);
            var hasInternalKnowHowAccessCodes = false;
            if (enableEnhancedInternalKnowhowAccess.Value)
            {
                var internalKnowHowAccessCodes = GetInternalKnowhowAccessCodes(companyId, userId, true);
                hasInternalKnowHowAccessCodes = internalKnowHowAccessCodes != null && internalKnowHowAccessCodes.Count > 0;
            }
            var deviationCache = new DeviationCache
            {
                Timestamp = DateTime.Now,
                HasDeviation = hasDeviation || hasUserLevelDeviation || hasInternalKnowHowAccessCodes
            };
            _accessCodeCache.SetUserDeviationCache(userId, deviationCache);
            return deviationCache;
        }

        /// <summary>
        /// Fills the company access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code cache data
        /// </returns>
        private AccessCache FillCompanyAccessCodeCache(int companyId, bool fetchAllSubSiteCode)
        {
            ICollection<string> accessCodes = new List<string>();
            int? subSiteId = null;
            if (!fetchAllSubSiteCode)
            {
                subSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            }
            var companySettings = _accessCodeUnitOfWork.CompanyRepository.GetAccessCodeRelatedSettings(companyId);
            if (companySettings.IsAllowInternalContent)
            {
                accessCodes = SetInternalContentAccessCode(accessCodes, companyId);
            }
            if (companySettings.IsAllowAccessToLibraryCatalog)
            {
                accessCodes = SetLibraryCatalogAccessCode(accessCodes, companyId);
            }
            _accessCodeUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _accessCodeUnitOfWork.UserLevelAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            ICollection<string> internalKnowHowAccessCodes = null;
            if (companySettings.EnableEnhancedInternalKnowHowAccess)
            {
                internalKnowHowAccessCodes = GetInternalKnowhowAccessCodes(companyId, null, fetchAllSubSiteCode);
            }
            var data = _accessCodeUnitOfWork.UserAccessRepository.GetAccessCodesWithContract(companyId, null, subSiteId, companySettings.EnableEnhancedInternalKnowHowAccess);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                accessCodes.AddRange(data.Tables[0].AsEnumerable().Select(dr => dr["AccessCode"].ToString().Trim()).ToList());
            }
            var accessCodeCacheData = new AccessCache
                {
                    Timestamp = DateTime.Now,
                    EnableEnhancedInternalKnowhowAccess = companySettings.EnableEnhancedInternalKnowHowAccess,
                    AllowInternalContent = companySettings.IsAllowInternalContent,
                    AccessCodes = accessCodes,
                    InternalKnowhowAccessCodes = internalKnowHowAccessCodes,
                    AllowAccessToLibraryCatalog = companySettings.IsAllowAccessToLibraryCatalog
            };
            _accessCodeCache.SetCompanyAccessCodeCache(companyId, fetchAllSubSiteCode ? null : SubSiteCode, accessCodeCacheData);
            return accessCodeCacheData;
        }

        /// <summary>
        /// Fills the user access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <param name="companyCache">The company cache.</param>
        /// <returns>
        /// Returns Access code cache data
        /// </returns>
        private AccessCache FillUserAccessCodeCache(int companyId, int userId, bool fetchAllSubSiteCode, AccessCache companyCache)
        {
            ICollection<string> accessCodes = new List<string>();
            int? subSiteId = null;
            if (!fetchAllSubSiteCode)
            {
                subSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            }
            _accessCodeUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _accessCodeUnitOfWork.UserLevelAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            ICollection<string> internalKnowHowAccessCodes = null;
            if (companyCache.EnableEnhancedInternalKnowhowAccess)
            {
                internalKnowHowAccessCodes = GetInternalKnowhowAccessCodes(companyId, userId, fetchAllSubSiteCode);
            }
            var accessCodeCacheData = new AccessCache
                {
                Timestamp = DateTime.Now,
                EnableEnhancedInternalKnowhowAccess = companyCache.EnableEnhancedInternalKnowhowAccess,
                AllowInternalContent = companyCache.AllowInternalContent,
                AllowAccessToLibraryCatalog = companyCache.AllowAccessToLibraryCatalog
            };
            if (companyCache.AllowInternalContent)
            {
                accessCodes = SetInternalContentAccessCode(accessCodes, companyId);
            }
            if (companyCache.AllowAccessToLibraryCatalog)
            {
                accessCodes = SetLibraryCatalogAccessCode(accessCodes, companyId);
            }
            var data = _accessCodeUnitOfWork.UserAccessRepository.GetAccessCodesWithContract(companyId, userId, subSiteId, companyCache.EnableEnhancedInternalKnowhowAccess);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                accessCodes.AddRange(data.Tables[0].AsEnumerable().Select(dr => dr["AccessCode"].ToString().Trim()).ToList());
            }
            var userLevelAccessCodes = GetUserLevelAccessCodes(userId, subSiteId);
            accessCodeCacheData.AccessCodes = accessCodes;
            accessCodeCacheData.InternalKnowhowAccessCodes = internalKnowHowAccessCodes;
            accessCodeCacheData.UserLevelAccessCodes = userLevelAccessCodes;
            _accessCodeCache.SetUserAccessCodeCache(userId, fetchAllSubSiteCode ? null : SubSiteCode, accessCodeCacheData);
            return accessCodeCacheData;
        }

        /// <summary>
        /// Sets the internal content access code.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content access code
        /// </returns>
        private ICollection<string> SetInternalContentAccessCode(ICollection<string> accessCodes, int companyId)
        {
            var accessCode = GetInternalContentAccessCode(companyId, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(accessCode))
            {
                accessCodes.Add(accessCode);
            }
            return accessCodes;
        }

        /// <summary>
        /// Sets the library catalog access code.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns library catalog access code
        /// </returns>
        private ICollection<string> SetLibraryCatalogAccessCode(ICollection<string> accessCodes, int companyId)
        {
            var accessCode = GetLibraryCatalogAccessCode(companyId, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(accessCode))
            {
                accessCodes.Add(accessCode);
            }
            return accessCodes;
        }

        /// <summary>
        /// Gets the internal knowhow access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns internal knowhow access codes
        /// </returns>
        private ICollection<string> GetInternalKnowhowAccessCodes(int companyId, int? userId, bool fetchAllSubSiteCode)
        {
            return _internalKnowhowAccessCodeProvider.GetAccessCodes(companyId, userId, fetchAllSubSiteCode);
        }

        /// <summary>
        /// Gets the dossier note access code.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="suffix">The suffix.</param>
        /// <returns>Returns dossier note access code</returns>
        private string GetDossierNoteAccessCode(long dossierId, string suffix)
        {
            var accessCodeTemplate = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AccessCodeTemplateDossierNote, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(accessCodeTemplate))
            {
                accessCodeTemplate = Regex.Replace(accessCodeTemplate, "@DOSSIERID@", dossierId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                accessCodeTemplate = Regex.Replace(accessCodeTemplate, "@USERID@", suffix, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return accessCodeTemplate;
        }

        /// <summary>
        /// Gets the user level access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns user level access codes
        /// </returns>
        private ICollection<string> GetUserLevelAccessCodes(int userId, int? subSiteId)
        {
            ICollection<string> userLevelAccessCodes = null;
            var data = _accessCodeUnitOfWork.UserLevelAccessRepository.GetAccessCodesByUserId(userId, subSiteId);
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
            {
                userLevelAccessCodes = data.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("AccessCode").Trim()).ToList();
            }
            return userLevelAccessCodes;
        }

        #endregion
    }
}
