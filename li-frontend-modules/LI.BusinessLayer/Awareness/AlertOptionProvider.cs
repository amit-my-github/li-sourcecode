using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert option provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertOptionProvider" />
    public class AlertOptionProvider : BusinessBase, IAlertOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyRepository">The company repository.</param>
        public AlertOptionProvider(string subSiteCode, IAlertAuthorization alertAuthorization, IAlertRepository alertRepository, ISubSiteInformation subSiteInformation, ICompanyRepository companyRepository)
        {
            _alertAuthorization = alertAuthorization;
            _alertRepository = alertRepository;
            _subSiteInformation = subSiteInformation;
            _companyRepository = companyRepository;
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
            _alertAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the alert option.
        /// </summary>
        /// <param name="alertOptionRequest">The alert option request.</param>
        /// <returns>
        /// Returns alert option response
        /// </returns>
        public AlertOptionResponse GetAlertOption(AlertOptionRequest alertOptionRequest)
        {
            AlertOptionResponse alertResponse = null;
            if (alertOptionRequest != null && alertOptionRequest.AlertIds.Count > 0)
            {
                var alertList = alertOptionRequest.AlertIds.ToList();
                if (_alertAuthorization.AuthorizeAlertAccess(alertOptionRequest.UserId, alertList, AlertAuthorizationMode.Access))
                {
                    var alertInformation = _alertRepository.GetAlertsInformationForPreview(alertList, alertOptionRequest.UserId);
                    if (alertInformation.HasData())
                    {
                        var homepageAlertIds = GetHomepageAlertIds(alertOptionRequest.UserId);
                        alertResponse = new AlertOptionResponse();
                        var companyType = _companyRepository.GetCompanyType(alertOptionRequest.CompanyId);
                        foreach (DataRow row in alertInformation.Tables[0].Rows)
                        {
                            var alertPreviewInfo = new AlertOptionResponseMetadata
                            {
                                AlertId = row.Field<int>("AlertID"),
                                SearchType = (!row.IsNull("SearchType")) ? row.Field<string>("SearchType") : string.Empty,
                                IsSendAlertEmail = (!row.IsNull("SendAlertEmail")) && row.Field<bool>("SendAlertEmail"),
                                ShowDeleteAlertLink = true
                            };
                            SetAlertOption(alertOptionRequest, alertInformation, companyType, row, alertPreviewInfo);
                            IsEditOptionWhenUserIdsEquals(alertOptionRequest.UserId, row, alertPreviewInfo);
                            alertResponse.AlertOptionResponseMetadata.Add(alertPreviewInfo);
                            alertPreviewInfo.IsAlertOnHomepage = IsAlertOnHomePage(homepageAlertIds, alertPreviewInfo.AlertId);
                        }
                    }
                }
            }
            return alertResponse;
        }

        /// <summary>
        /// Determines whether is edit profile search link visible the specified search type .
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// True if is edit profile search link visible the specified search type; otherwise false.
        /// </returns>
        private static bool IsEditProfileSearchLinkVisible(string searchType)
        {
            return string.Equals(searchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether is show change search link the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// True if is show change search link the specified user identifier; otherwise false.
        /// </returns>
        private static bool IsShowChangeSearchLink(int userId, string searchType, DataRow row)
        {
            bool isHasWriteAccess = false;
            bool result = true;
            if (string.Equals(row.Field<int>("UserID").ToString(CultureInfo.InvariantCulture), userId.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase) || (!row.IsNull("ToMeSharedAsUser") && string.Equals(row.Field<string>("ToMeSharedAsUser"), "w", StringComparison.OrdinalIgnoreCase)) || (!row.IsNull("ToMeSharedAsDept") && string.Equals(row.Field<string>("ToMeSharedAsDept"), "w", StringComparison.OrdinalIgnoreCase)))
            {
                isHasWriteAccess = true;
            }
            if (!isHasWriteAccess)
            {
                result = false;
            }
            if (string.Equals(searchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Determines whether is show change owner the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="row">The row.</param>
        /// <returns>
        /// True if is show change owner the specified user identifier; otherwise false.
        /// </returns>
        private bool IsShowChangeOwner(int userId, DataRow row)
        {
            return string.Equals(userId.ToString(CultureInfo.InvariantCulture), row.Field<int>("UserID").ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(row.Field<int>("AlertId").ToString(CultureInfo.InvariantCulture)) && row.Field<int>("AlertId") > 0 && _alertRepository.GetAlertSharedUsersWithWriteAccess(row.Field<int>("AlertId")) > 0;
        }

        /// <summary>
        /// Determines whether is edit option when user ids equals the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="row">The row.</param>
        /// <param name="alertPreviewInfo">The alert preview information.</param>
        private static void IsEditOptionWhenUserIdsEquals(int userId, DataRow row, AlertOptionResponseMetadata alertPreviewInfo)
        {
            if (row.Field<int>("UserID") == userId)
            {
                alertPreviewInfo.ShowEditTag = true;
                alertPreviewInfo.IsEditableNote = true;
            }
        }

        /// <summary>
        /// Determines whether alert is there on home page or not for the specified homepage alerts.
        /// </summary>
        /// <param name="homepageAlertIds">The homepage alert ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        ///  <c>true</c> if alert is on home page for the specified homepage alerts; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAlertOnHomePage(ICollection<int> homepageAlertIds, int alertId)
        {
            return homepageAlertIds != null && homepageAlertIds.Count > 0 && homepageAlertIds.AsEnumerable().Any(x => x == alertId);
        }

        /// <summary>
        /// Gets the homepage alert ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns homepage alert ids.
        /// </returns>
        private ICollection<int> GetHomepageAlertIds(int userId)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            var alertData = _alertRepository.GetAwarenessDataForHomepage(userId, siteId);
            return alertData.HasData() ? alertData.Tables[0].AsEnumerable().Where(x => { var isPinned = x.Field<bool>("IsPinned"); var isDeleted = x.Field<bool?>("IsDeleted"); return (isDeleted == null || (!isDeleted.Value)) && isPinned; }).Select(x => x.Field<int>("AwarenessId")).ToList() : new List<int>();
        }

        /// <summary>
        /// Sets the alert option.
        /// </summary>
        /// <param name="alertOptionRequest">The alert option request.</param>
        /// <param name="alertInformation">The alert information.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="row">The row.</param>
        /// <param name="alertPreviewInfo">The alert preview information.</param>
        private void SetAlertOption(AlertOptionRequest alertOptionRequest, DataSet alertInformation, string companyType, DataRow row, AlertOptionResponseMetadata alertPreviewInfo)
        {
            if (!string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
            {
                alertPreviewInfo.ShowSharingLink = !row.IsNull("UserID") && alertOptionRequest.UserId == row.Field<int>("UserID");
                alertPreviewInfo.ShowChangeOwner = IsShowChangeOwner(alertOptionRequest.UserId, row);
            }
            alertPreviewInfo.IsAlertSharedWithOtherUser = alertPreviewInfo.ShowSharingLink && row.Field<int>("TotalUserShared") > 0;
            alertPreviewInfo.IsEditProfileSearchVisible = IsEditProfileSearchLinkVisible(alertPreviewInfo.SearchType);
            alertPreviewInfo.ShowChangeSearchLink = IsShowChangeSearchLink(alertOptionRequest.UserId, alertPreviewInfo.SearchType, row);
            if (!string.Equals(alertOptionRequest.UserId.ToString(CultureInfo.InvariantCulture), row["UserID"].ToString(), StringComparison.OrdinalIgnoreCase))
            {
                if ((!row.IsNull("ToMeSharedAsUser") && string.Equals(row.Field<string>("ToMeSharedAsUser"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)) || (!row.IsNull("ToMeSharedAsDept") && string.Equals(row.Field<string>("ToMeSharedAsDept"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)))
                {
                    alertPreviewInfo.IsEditableNote = true;
                    alertPreviewInfo.ShowEditTag = true;
                }
                if (alertInformation.Tables[1].HasRow())
                {
                    var row1 = row;
                    foreach (var rowItem in Enumerable.Where(alertInformation.Tables[1].AsEnumerable().Where(x => x.Field<int>("AlertID") == row1.Field<int>("AlertId") && x.Field<int>("UserID") == alertOptionRequest.UserId), rowItem => !rowItem.IsNull("IsSubscribedForEmail")))
                    {
                        alertPreviewInfo.IsSubscribedForEmail = rowItem.Field<bool>("IsSubscribedForEmail");
                    }
                }
                alertPreviewInfo.IsSharedAlert = true;
            }
        }

        #endregion
    }
}
