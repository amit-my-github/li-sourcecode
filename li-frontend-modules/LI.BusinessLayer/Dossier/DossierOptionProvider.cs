using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier option provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDossierOptionProvider" />
    public class DossierOptionProvider : BusinessBase, IDossierOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier option unit of work
        /// </summary>
        private readonly IDossierOptionUnitOfWork _dossierOptionUnitOfWork;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        #endregion

        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        /// <param name="dossierOptionUnitOfWork">The dossier option unit of work.</param>
        public DossierOptionProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IFeatureAccessProvider featureAccessProvider, IDossierOptionUnitOfWork dossierOptionUnitOfWork)
        {
            _dossierOptionUnitOfWork = dossierOptionUnitOfWork;
            _dossierAuthorization = dossierAuthorization;
            _featureAccessProvider = featureAccessProvider;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the dossier option.
        /// </summary>
        /// <param name="dossierRequest">The dossier request.</param>
        /// <returns>
        /// Returns dossier option response
        /// </returns>
        public DossierOptionResponse GetDossierOption(DossierOptionRequest dossierRequest)
        {
            DossierOptionResponse dossierResponse = null;
            if (dossierRequest != null && dossierRequest.DossierIds.Count > 0)
            {
                var dossierList = dossierRequest.DossierIds.ToList();
                if (_dossierAuthorization.AuthorizeDossierAccess(dossierRequest.UserId, dossierList, DossierAuthorizationMode.Access))
                {
                    _dossierOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var dossierInfo = _dossierOptionUnitOfWork.DossierRepository.GetDossierOptionInformation(dossierList, dossierRequest.UserId);
                    if (dossierInfo.HasData())
                    {
                        _dossierOptionUnitOfWork.HomepageDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var homepageDossiers = _dossierOptionUnitOfWork.HomepageDossierRepository.GetDossiers(dossierRequest.UserId);
                        dossierResponse = new DossierOptionResponse();
                        var companyType = _dossierOptionUnitOfWork.CompanyRepository.GetCompanyType(dossierRequest.CompanyId);
                        foreach (DataRow dataRow in dossierInfo.Tables[0].Rows)
                        {
                            var dossierOptionResponseMetadata = new DossierOptionResponseMetadata
                            {
                                ShowTagLink = true,
                                ShowPublicDossierLink = dataRow.Field<bool>("IsPublic"),
                                ShowDelete = true,
                                DossierId = dataRow.Field<long>("ID")
                            };
                            if (dossierRequest.UserId == dataRow.Field<int>("UserID") || _dossierOptionUnitOfWork.DossierRepository.CheckSharedDossier(dossierRequest.UserId, dataRow.Field<long>("ID")) > 0)
                            {
                                dossierOptionResponseMetadata.ShowPublicDossierLink = false;
                            }
                            GetDossierAccessRightInfo(dossierRequest.UserId, dataRow.Field<int>("UserID"), dossierOptionResponseMetadata, companyType);
                            SetDossierOption(dossierOptionResponseMetadata, dataRow, dossierRequest, companyType);
                            dossierOptionResponseMetadata.ShowAddToHomepage = !dataRow.Field<long?>("ParentNewsletterId").HasValue;
                            dossierOptionResponseMetadata.IsDossierOnHomepage = CheckDossierOnHomePage(homepageDossiers, dataRow.Field<long>("ID"));
                            dossierOptionResponseMetadata.IsDossierMappedWithAlert = dossierOptionResponseMetadata.ShowLinkToAlert && _dossierOptionUnitOfWork.DossierHeaderAlertMappingRepository.IsDossierMappedWithAlert(dossierOptionResponseMetadata.DossierId, null);
                            dossierResponse.DossierOptionResponseMetadata.Add(dossierOptionResponseMetadata);
                        }
                    }
                }
            }
            return dossierResponse;
        }

        /// <summary>
        /// Sets the dossier option.
        /// </summary>
        /// <param name="dossierOptionResponseMetadata">The dossier option response metadata.</param>
        /// <param name="dataRow">The data row.</param>
        /// <param name="dossierRequest">The dossier request.</param>
        /// <param name="companyType">Type of the company.</param>
        private void SetDossierOption(DossierOptionResponseMetadata dossierOptionResponseMetadata, DataRow dataRow, DossierOptionRequest dossierRequest, string companyType)
        {
            var isBasicDossier = string.Equals(dataRow.Field<string>("DossierType"), DossierType.Dossier, StringComparison.OrdinalIgnoreCase);
            var userRoles = _dossierOptionUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(dossierRequest.UserId);
            if (dossierRequest.UserId == dataRow.Field<int>("UserID") && !dataRow.Field<long?>("ParentNewsletterId").HasValue)
            {
                dossierOptionResponseMetadata.ShowChangeFeatures = true;
                dossierOptionResponseMetadata.ShowShare = !string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase);
                dossierOptionResponseMetadata.IsShared = dataRow.Field<int>("TotalUserShared") > 0 || dataRow.Field<bool>("IsPublic");
                dossierOptionResponseMetadata.ShowNewsletter = isBasicDossier && !string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase);
                dossierOptionResponseMetadata.IsNewsletterSubscribed = dossierOptionResponseMetadata.ShowNewsletter && Convert.ToBoolean(dataRow.Field<int>("IsNewsletterSubscribed"), CultureInfo.InvariantCulture);
                dossierOptionResponseMetadata.ShowLinkToAlert = isBasicDossier;
            }
            else if ((!string.IsNullOrWhiteSpace(dataRow.Field<string>("ToMeSharedAsUser")) && string.Equals(dataRow.Field<string>("ToMeSharedAsUser"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(dataRow.Field<string>("ToMeSharedAsDept")) && string.Equals(dataRow.Field<string>("ToMeSharedAsDept"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase) && !dataRow.Field<long?>("ParentNewsletterId").HasValue))
            {
                dossierOptionResponseMetadata.ShowChangeFeatures = true;
                dossierOptionResponseMetadata.ShowNewsletter = isBasicDossier && !string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase);
                dossierOptionResponseMetadata.IsNewsletterSubscribed = dossierOptionResponseMetadata.ShowNewsletter && Convert.ToBoolean(dataRow.Field<int>("IsNewsletterSubscribed"), CultureInfo.InvariantCulture);
                dossierOptionResponseMetadata.ShowLinkToAlert = isBasicDossier;
            }
            dossierOptionResponseMetadata.ShowPdf = true;
            dossierOptionResponseMetadata.ShowXml = !dataRow.Field<long?>("ParentNewsletterId").HasValue && userRoles != null && (userRoles.Contains(UserRole.CompanyAdministrator) || userRoles.Contains(UserRole.LegalIntelligenceAdministrator));
            SetDossierOption(dossierOptionResponseMetadata, dataRow, dossierRequest.UserId);
        }

        /// <summary>
        /// Gets the dossier access right information.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierOptionResponseMetadata">The dossier option response meta data.</param>
        /// <param name="companyType">Type of the company.</param>
        private void GetDossierAccessRightInfo(int loggedInUserId, int userId, DossierOptionResponseMetadata dossierOptionResponseMetadata, string companyType)
        {
            var parentNewsletterId = _dossierOptionUnitOfWork.DossierRepository.GetParentNewsletterIdByDossierId(dossierOptionResponseMetadata.DossierId);
            if (dossierOptionResponseMetadata.ShowPublicDossierLink || (parentNewsletterId.HasValue && parentNewsletterId.Value > 0))
            {
                dossierOptionResponseMetadata.ShowTagLink = false;
            }
            else if (loggedInUserId != userId)
            {
                var dossierRights = _dossierOptionUnitOfWork.DossierRepository.GetDossierAccessRights(loggedInUserId, dossierOptionResponseMetadata.DossierId) ?? SharingAccessType.Read;
                if (string.Equals(dossierRights, SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))
                {
                    dossierOptionResponseMetadata.ShowTagLink = false;
                }
            }
            if (loggedInUserId == userId && !parentNewsletterId.HasValue && !string.Equals(companyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase))
            {
                dossierOptionResponseMetadata.ShowChangeOwner = _dossierOptionUnitOfWork.SharedDossierRepository.GetSharedUsersCountHavingWriteAccess(dossierOptionResponseMetadata.DossierId) > 0;
            }
        }

        /// <summary>
        /// Checks the dossier on home page.
        /// </summary>
        /// <param name="homepageDossiers">The homepage dossiers.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns, true if dossier is on personal home page; else, false.
        /// </returns>
        private static bool CheckDossierOnHomePage(DataSet homepageDossiers, long dossierId)
        {
            return homepageDossiers.HasData() && homepageDossiers.Tables[0].AsEnumerable().Any(x => x.Field<long>("DossierId") == dossierId && x.Field<long?>("SubDossierDocId") == null && x.Field<bool>("IsPinned"));
        }

        /// <summary>
        /// Sets the dossier option.
        /// </summary>
        /// <param name="dossierOptionResponseMetadata">The dossier option response meta data.</param>
        /// <param name="dataRow">The data row.</param>
        /// <param name="userId">The user identifier.</param>
        private static void SetDossierOption(DossierOptionResponseMetadata dossierOptionResponseMetadata, DataRow dataRow, int userId)
        {
            var isNewsletterDossier = dataRow.Field<long?>("ParentNewsletterId").HasValue && dataRow.Field<long>("ParentNewsletterId") > 0;
            if (dossierOptionResponseMetadata.ShowPublicDossierLink || isNewsletterDossier)
            {
                dossierOptionResponseMetadata.ShowPdf = false;
                dossierOptionResponseMetadata.ShowChangeFeatures = false;
                dossierOptionResponseMetadata.ShowNewsletter = false;
                dossierOptionResponseMetadata.IsNewsletterSubscribed = false;
                dossierOptionResponseMetadata.ShowLinkToAlert = false;
            }
            var hideDeleteOptionToSharedUser = isNewsletterDossier && userId != dataRow.Field<int>("UserID") && ((!string.IsNullOrWhiteSpace(dataRow.Field<string>("ToMeSharedAsUser")) && (string.Equals(dataRow.Field<string>("ToMeSharedAsUser"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase) || string.Equals(dataRow.Field<string>("ToMeSharedAsUser"), SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))) || (!string.IsNullOrWhiteSpace(dataRow.Field<string>("ToMeSharedAsDept")) && (string.Equals(dataRow.Field<string>("ToMeSharedAsDept"), SharingAccessType.Write, StringComparison.OrdinalIgnoreCase) || string.Equals(dataRow.Field<string>("ToMeSharedAsDept"), SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))));
            if (hideDeleteOptionToSharedUser || dossierOptionResponseMetadata.ShowPublicDossierLink)
            {
                dossierOptionResponseMetadata.ShowDelete = false;
            }
        }

        #endregion
    }
}
