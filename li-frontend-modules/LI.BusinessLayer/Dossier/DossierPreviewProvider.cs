using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier preview provider class
    /// </summary>
    public class DossierPreviewProvider : BusinessBase, IDossierPreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        public DossierPreviewProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierRepository dossierRepository, ISharedDossierRepository sharedDossierRepository)
        {
            _dossierRepository = dossierRepository;
            _sharedDossierRepository = sharedDossierRepository;
            _dossierAuthorization = dossierAuthorization;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="dossierPreviewRequest">The dossier preview request.</param>
        /// <returns>Returns the dossier preview</returns>
        public DossierPreviewResponse GetPreview(DossierPreviewRequest dossierPreviewRequest)
        {
            var dossierPreviewResponse = new DossierPreviewResponse();
            if (dossierPreviewRequest != null)
            {
                if (_dossierAuthorization.AuthorizeDossierAccess(dossierPreviewRequest.UserId, new List<long> { dossierPreviewRequest.DossierId }, DossierAuthorizationMode.Access))
                {
                    _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var dossierInfomation = _dossierRepository.GetDossierPreviewInformation(dossierPreviewRequest.DossierId, dossierPreviewRequest.UserId, dossierPreviewRequest.CompanyId);
                    if (dossierInfomation.HasData())
                    {
                        var dataRow = dossierInfomation.Tables[0].Rows[0];
                        dossierPreviewResponse.DossierType = dataRow.Field<string>("DossierType");
                        dossierPreviewResponse.DossierUserId = dataRow.Field<int>("UserID");
                        dossierPreviewResponse.TotalUserShared = dataRow.Field<int>("TotalUserShared");
                        dossierPreviewResponse.TotalDepartmentShared = dataRow.Field<int>("TotalDeptShared");
                        dossierPreviewResponse.IsExternalCompanySharing = !dataRow.IsNull("EnableSharingWithExternalCompany") && dataRow.Field<bool>("EnableSharingWithExternalCompany");
                        dossierPreviewResponse.Remarks = !dataRow.IsNull("Remarks") ? dataRow.Field<string>("Remarks") : null;
                        dossierPreviewResponse.ToMeSharedAsUser = !dataRow.IsNull("ToMeSharedAsUser") ? dataRow.Field<string>("ToMeSharedAsUser") : null;
                        dossierPreviewResponse.CompanyAccessRights = !dataRow.IsNull("CompanyAccessRights") ? dataRow.Field<string>("CompanyAccessRights") : null;
                        dossierPreviewResponse.ParentNewsletterId = !dataRow.IsNull("ParentNewsletterId") ? dataRow.Field<long>("ParentNewsletterId") : (long?)null;
                        dossierPreviewResponse.ArchiveOwner = !dataRow.IsNull("ArchiveOwner") ? dataRow.Field<string>("ArchiveOwner") : null;
                        dossierPreviewResponse.IsPublicDossier = dataRow.Field<bool>("IsPublic");
                        dossierPreviewResponse.LastChangeDate = dataRow.Field<DateTime?>("LastChangedDate");
                        dossierPreviewResponse.LastNewsletterSentDate = dataRow.Field<DateTime?>("LastNewsletterSentOn");
                        if (dossierPreviewRequest.UserId == dossierPreviewResponse.DossierUserId || _dossierRepository.CheckSharedDossier(dossierPreviewRequest.UserId, dossierPreviewRequest.DossierId) > 0)
                        {
                            dossierPreviewResponse.IsPublicDossier = false;
                        }
                        if (dataRow.IsNull("IsExternal"))
                        {
                            dossierPreviewResponse.IsExternalDossier = false;
                            dossierPreviewResponse.Owner = dataRow.Field<string>("Owner");
                        }
                        else
                        {
                            dossierPreviewResponse.IsExternalDossier = true;
                            if (string.Equals(dataRow.Field<string>("IsExternal"), "1", StringComparison.OrdinalIgnoreCase) && !dataRow.IsNull("ExternCompName"))
                            {
                                dossierPreviewResponse.Owner = dataRow.Field<string>("ExternCompName");
                            }
                        }
                        GetDossierAccessRightInfo(dossierPreviewRequest, dossierPreviewResponse);
                        if (dataRow.Field<int>("TypeID") == SharingTypes.Group)
                        {
                            GetDossierShareInfo(dossierPreviewRequest.DossierId, dossierPreviewRequest.CompanyId, dossierPreviewResponse);
                        }
                        dossierPreviewResponse.Status = ResponseStatus.Success;
                    }
                }
                else
                {
                    dossierPreviewResponse.Status = ResponseStatus.NoAccess;
                }
            }
            return dossierPreviewResponse;
        }

        /// <summary>
        /// Gets the dossier access right information.
        /// </summary>
        /// <param name="dossierPreviewRequest">The dossier preview request.</param>
        /// <param name="dossierPreviewResponse">The dossier preview response.</param>
        private void GetDossierAccessRightInfo(DossierPreviewRequest dossierPreviewRequest, DossierPreviewResponse dossierPreviewResponse)
        {
            dossierPreviewResponse.ShowTagLink = true;
            var parentNewsletterId = _dossierRepository.GetParentNewsletterIdByDossierId(dossierPreviewRequest.DossierId);
            dossierPreviewResponse.ShowPublicDossierLink = dossierPreviewResponse.IsPublicDossier;
            if (dossierPreviewResponse.IsPublicDossier || (parentNewsletterId.HasValue && parentNewsletterId.Value > 0))
            {
                dossierPreviewResponse.ShowTagLink = false;
            }
            else if (dossierPreviewRequest.UserId != dossierPreviewResponse.DossierUserId)
            {
                var dossierRights = _dossierRepository.GetDossierAccessRights(dossierPreviewRequest.UserId, dossierPreviewRequest.DossierId) ?? SharingAccessType.Read;
                if (string.Equals(dossierRights, SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))
                {
                    dossierPreviewResponse.ShowTagLink = false;
                }
            }
            if (dossierPreviewRequest.UserId == dossierPreviewResponse.DossierUserId && !parentNewsletterId.HasValue)
            {
                dossierPreviewResponse.ShowChangeOwner = _sharedDossierRepository.GetSharedUsersCountHavingWriteAccess(dossierPreviewRequest.DossierId) > 0;
            }
        }

        /// <summary>
        /// Gets the dossier share information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierPreviewResponse">The dossier preview response.</param>
        private void GetDossierShareInfo(long dossierId, int companyId, DossierPreviewResponse dossierPreviewResponse)
        {
            _sharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sharedUserDepartment = _sharedDossierRepository.GetUserSharedByDepartment(dossierId, companyId);
            var departments = sharedUserDepartment.Tables[1].AsEnumerable().Select(x => x.Field<string>("Department")).ToList();
            if (sharedUserDepartment.HasData())
            {
                foreach (DataRow dr in sharedUserDepartment.Tables[0].Rows)
                {
                    if (dossierPreviewResponse.IsExternalDossier)
                    {
                        dossierPreviewResponse.SharedUsers.Add(SetCurrentCultureForDossierDepartmentName(dr.Field<string>("Name")));
                    }
                    else
                    {
                        if (dr.Field<int>("CompanyId") == companyId)
                        {
                            if (dr.Field<int>("IsUser") == 0)
                            {
                                if (departments.ContainsAnyWithoutCase(new List<string> { dr.Field<string>("Name").Trim() }))
                                {
                                    dossierPreviewResponse.SharedUsers.Add(SetCurrentCultureForDossierDepartmentName(dr.Field<string>("Name")));
                                }
                                else
                                {
                                    dossierPreviewResponse.SharedUserCountWithAnotherCompany++;
                                    dossierPreviewResponse.ShowMoreLink = true;
                                }
                            }
                            else
                            {
                                dossierPreviewResponse.SharedUsers.Add(SetCurrentCultureForDossierDepartmentName(dr.Field<string>("Name")));
                            }
                        }
                        else
                        {
                            dossierPreviewResponse.SharedUserCountWithAnotherCompany++;
                            dossierPreviewResponse.ShowMoreLink = true;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the name of the current culture for dossier sharing department.
        /// </summary>
        /// <param name="departmentName">Name of the department.</param>
        /// <returns>Return department name</returns>
        private string SetCurrentCultureForDossierDepartmentName(string departmentName)
        {
            var returnValue = string.Empty;
            if (!string.IsNullOrEmpty(departmentName))
            {
                if (string.Equals(departmentName, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                {
                    returnValue = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                }
                else
                {
                    returnValue = departmentName;
                }
            }
            return returnValue;
        }

        #endregion
    }
}