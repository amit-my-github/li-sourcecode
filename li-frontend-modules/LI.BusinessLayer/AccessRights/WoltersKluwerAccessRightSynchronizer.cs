using AutoMapper;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessRights;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access-rights synchronizer
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWoltersKluwerAccessRightSynchronizer" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public class WoltersKluwerAccessRightSynchronizer : BusinessBase, IWoltersKluwerAccessRightSynchronizer
    {
        #region Member variables

        /// <summary>
        /// The wolters kluwer access right report sender
        /// </summary>
        private readonly IWoltersKluwerAccessRightReportSender _woltersKluwerAccessRightReportSender;

        /// <summary>
        /// The wolters kluwer access right helper
        /// </summary>
        private readonly IWoltersKluwerAccessRightHelper _woltersKluwerAccessRightHelper;

        /// <summary>
        /// The wolters kluwer access right unit of work
        /// </summary>
        private readonly IWoltersKluwerAccessRightUnitOfWork _woltersKluwerAccessRightUnitOfWork;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerAccessRightSynchronizer" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="woltersKluwerAccessRightReportSender">The wolters kluwer access right report sender.</param>
        /// <param name="woltersKluwerAccessRightHelper">The wolters kluwer access right helper.</param>
        /// <param name="woltersKluwerAccessRightUnitOfWork">The wolters kluwer access right unit of work.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wolters")]
        public WoltersKluwerAccessRightSynchronizer(string subSiteCode, IWoltersKluwerAccessRightReportSender woltersKluwerAccessRightReportSender, IWoltersKluwerAccessRightHelper woltersKluwerAccessRightHelper, IWoltersKluwerAccessRightUnitOfWork woltersKluwerAccessRightUnitOfWork, IBatchJobManager batchJobManager)
        {
            _woltersKluwerAccessRightReportSender = woltersKluwerAccessRightReportSender;
            _woltersKluwerAccessRightHelper = woltersKluwerAccessRightHelper;
            _woltersKluwerAccessRightUnitOfWork = woltersKluwerAccessRightUnitOfWork;
            _batchJobManager = batchJobManager;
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
            _woltersKluwerAccessRightReportSender.SubSiteCode = subSiteCode;
            _woltersKluwerAccessRightHelper.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _woltersKluwerAccessRightReportSender.UiCultureCode = uiCultureCode;
            _woltersKluwerAccessRightHelper.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether wolters kluwer access rights deviation report service bach job active.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if wolters kluwer access rights deviation report service bach job is active; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBachJobActive()
        {
            return _woltersKluwerAccessRightHelper.IsBachJobActive();
        }

        /// <summary>
        /// Synchronizes this instance.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return access-rights synchronization status
        /// </returns>
        public string Synchronize(WoltersKluwerAccessRightSynchronizeRequest request)
        {
            string status;
            var executionModes = new List<string> { ExecutionMode.Process, ExecutionMode.ReadOnly };
            if (request != null && executionModes.Contains(request.Mode, StringComparer.OrdinalIgnoreCase))
            {
                if (!request.CompanyId.HasValue || request.CompanyId.Value > 0)
                {
                    var accessRightDeviationData = GetAccessRightDeviation(request.CompanyId, request.Mode, request.RequestedBy);
                    status = _woltersKluwerAccessRightReportSender.Send(accessRightDeviationData, request);
                    if (request.BatchJobRunId.HasValue)
                    {
                        var batchJobRunData = new BatchJobRunData
                        {
                            BatchJobCode = BatchJobCodes.KluwerAccessRightsDeviationReportService,
                            Status = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase) ? BatchJobExecutionStatus.Success : BatchJobExecutionStatus.Failed,
                            EndTime = DateTime.Now,
                            IsFileUploaded = request.IsFileUploaded,
                            FileName = request.FileName,
                            Id = request.BatchJobRunId.Value
                        };
                        _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
                    }
                }
                else
                {
                    status = ResponseStatus.InvalidCompanyId;
                }
            }
            else
            {
                status = ResponseStatus.InvalidMode;
            }
            return status;
        }


        /// <summary>
        /// Gets the access right deviation.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="requestedBy">The requested by.</param>
        /// <returns>Return access right deviation information</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private ICollection<WoltersKluwerAccessRightDeviation> GetAccessRightDeviation(int? companyId, string mode, int? requestedBy)
        {
            var woltersKluwerAccessRightDeviations = new List<WoltersKluwerAccessRightDeviation>();
            try
            {
                var woltersKluwerPublisherIds = GetWoltersKluwerPublisherIds();
                if (woltersKluwerPublisherIds.Count > 0)
                {
                    SetConnectionString();
                    var companies = GetCompanies(companyId, GetWoltersKluwerPublisherSsoId());
                    if (companies.Count > 0)
                    {
                        var companyAccessRightsMetadata = GetCompanyAccessRightsMetadata(woltersKluwerPublisherIds);
                        foreach (var company in companies)
                        {
                            SetCompanyMetadata(companyAccessRightsMetadata, company);
                            if (company.SsoId.HasValue && company.SsoId.Value > 0)
                            {
                                ProcessCompanyAccessRights(mode, company, companyAccessRightsMetadata, woltersKluwerAccessRightDeviations, woltersKluwerPublisherIds, requestedBy);
                            }
                            else if (companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.HasItem())
                            {
                                var accessRightsDeviations = companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Select(site => GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, null, site, GetDeviationReason(site.SiteID, company, woltersKluwerPublisherIds))).ToList();
                                AddAccessRightsDeviations(woltersKluwerAccessRightDeviations, accessRightsDeviations);
                            }
                        }
                    }
                }
            }
            finally
            {
                ExpireAccessCodeCaches(mode, companyId);
            }
            return woltersKluwerAccessRightDeviations;
        }

        /// <summary>
        /// Processes the company access rights.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="company">The company.</param>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="woltersKluwerPublisherIds">The wolters kluwer publisher ids.</param>
        /// <param name="requestedBy">The requested by.</param>
        private void ProcessCompanyAccessRights(string mode, CompanyDTO company, CompanyAccessRightsMetadata companyAccessRightsMetadata, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations, ICollection<int> woltersKluwerPublisherIds, int? requestedBy)
        {
            var addCompanyAccesses = new List<CompanyAccessDTO>();
            var removeCompanyAccesses = new List<CompanyAccessDTO>();
            if (!company.IsExcludeKluwerAccessRightsCheck && !(company.Contract_End.HasValue && company.Contract_End.Value < DateTime.Today))
            {
                if (companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Count > 0)
                {
                    companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = true;
                    var woltersKluwerAccessRightsInformation = GetWoltersKluwerAccessRights(companyAccessRightsMetadata.CompanyMetadata, company, woltersKluwerAccessRightDeviations);
                    if (woltersKluwerAccessRightsInformation != null && woltersKluwerAccessRightsInformation.IsSuccess)
                    {
                        companyAccessRightsMetadata.CompanyMetadata.WoltersKluwerAccessRights.AddRange(woltersKluwerAccessRightsInformation.WoltersKluwerAccessRights);
                        companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.AddRange(GetCompanyAccessRights(companyAccessRightsMetadata.CompanyMetadata.CompanyId, woltersKluwerPublisherIds));

                        if (companyAccessRightsMetadata.PublicationTitles.Count > 0)
                        {
                            foreach (var publicationTitle in companyAccessRightsMetadata.PublicationTitles)
                            {
                                ProcessPublicationTitleAccessRight(companyAccessRightsMetadata, publicationTitle, company, woltersKluwerAccessRightDeviations);
                            }
                        }
                        UpdateAccessRights(mode, companyAccessRightsMetadata.CompanyMetadata.CompanyId, company, companyAccessRightsMetadata.AdminUserId, companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation, woltersKluwerAccessRightDeviations, addCompanyAccesses, removeCompanyAccesses, requestedBy);
                        ProcessUnknownPublisherCode(company, companyAccessRightsMetadata, woltersKluwerAccessRightDeviations);

                        if (companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet)
                        {
                            var accessRightsDeviations = companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Select(site => GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, null, site, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceAccessRightsAlreadySet, UiCultureCode))).ToList();
                            AddAccessRightsDeviations(woltersKluwerAccessRightDeviations, accessRightsDeviations);
                        }
                    }
                }
                else
                {
                    woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, null, null, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceNoSiteAccess, UiCultureCode)));
                }
            }
            else
            {
                var accessRightsDeviations = companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Select(site => GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, null, site, company.Contract_End.HasValue && company.Contract_End.Value < DateTime.Today ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceContractExpired, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceCheckDisabled, UiCultureCode))).ToList();
                AddAccessRightsDeviations(woltersKluwerAccessRightDeviations, accessRightsDeviations);
            }
        }

        /// <summary>
        /// Processes the unknown publisher code.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        private void ProcessUnknownPublisherCode(CompanyDTO company, CompanyAccessRightsMetadata companyAccessRightsMetadata, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations)
        {
            foreach (var unknownPublisherCode in companyAccessRightsMetadata.CompanyMetadata.WoltersKluwerAccessRights.Where(x => x.PublicationTitleId == 0))
            {
                companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleExternalCode = unknownPublisherCode.ExternalCode;
                var accessRightDeviations = companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Select(site => GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, null, site, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceUnknownPublisherCode, UiCultureCode))).ToList();
                AddAccessRightsDeviations(woltersKluwerAccessRightDeviations, accessRightDeviations);
                companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
            }
        }

        /// <summary>
        /// Gets the deviation reason.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="company">The company.</param>
        /// <param name="woltersKluwerPublisherIds">The wolters kluwer publisher ids.</param>
        /// <returns>
        /// Return deviation reason for access rights of company
        /// </returns>
        private string GetDeviationReason(int subSiteId, CompanyDTO company, ICollection<int> woltersKluwerPublisherIds)
        {
            string difference;
            if (company.Contract_End.HasValue && company.Contract_End.Value < DateTime.Today)
            {
                difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceContractExpired, UiCultureCode);
            }
            else
            {
                var companyAccess = _woltersKluwerAccessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccesses(woltersKluwerPublisherIds, company.CompID);
                difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceNoWoltersKluwerContent, UiCultureCode);
                if (companyAccess != null && companyAccess.Count > 0 && companyAccess.Any(x => !x.IsExcluded && x.SiteID == subSiteId))
                {
                    difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceNoAccessToNavigator, UiCultureCode);
                }
            }

            return difference;
        }

        /// <summary>
        /// Sets the company metadata.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="company">The company.</param>
        private void SetCompanyMetadata(CompanyAccessRightsMetadata companyAccessRightsMetadata, CompanyDTO company)
        {
            companyAccessRightsMetadata.CompanyMetadata = new CompanyMetadata
            {
                CompanyId = company.CompID,
                CompanyName = company.Name,
                CustomerId = company.SessionRequestVariable,
                LegalIntelligenceContract = GetLegalIntelligenceContract(company.PilotType, company.IsPublisher, company.Contract_Start, company.Contract_End),
                FallbackStatus = !company.IsUseKluwerEIP ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportFallbackStatus, UiCultureCode) : string.Empty
            };
            companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.AddRange(_woltersKluwerAccessRightUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(companyAccessRightsMetadata.CompanyMetadata.CompanyId));
        }

        /// <summary>
        /// Gets the company access rights metadata.
        /// </summary>
        /// <param name="woltersKluwerPublisherIds">The wolters kluwer publisher ids.</param>
        /// <returns>Return company access rights metadata with all required information</returns>
        private CompanyAccessRightsMetadata GetCompanyAccessRightsMetadata(ICollection<int> woltersKluwerPublisherIds)
        {
            var companyAccessRightsMetadata = new CompanyAccessRightsMetadata
            {
                AdminUserId = _woltersKluwerAccessRightUnitOfWork.AppUserRepository.GetLiAdmin().UserID
            };
            companyAccessRightsMetadata.SiteAccessCodeMappings.AddRange(_woltersKluwerAccessRightUnitOfWork.SiteAccessCodeMappingRepository.GetAccessCodeSubSiteMappingData());
            companyAccessRightsMetadata.PublicationTitles.AddRange(GetPublicationTitleAccessDetail(woltersKluwerPublisherIds));
            companyAccessRightsMetadata.ExcludedPublisherCodes.AddRange(_woltersKluwerAccessRightUnitOfWork.ExcludedPublisherCodesRepository.GetExcludedPublisherCodes());
            companyAccessRightsMetadata.PublicationContract.AddRange(GetPublicationTitleContract(woltersKluwerPublisherIds));

            var publicationTitleIds = companyAccessRightsMetadata.PublicationTitles.Select(x => Convert.ToInt64(x.ID, CultureInfo.InvariantCulture)).ToList();
            if (publicationTitleIds.Count > 0)
            {
                companyAccessRightsMetadata.PublicationTitlesExternalCodes.AddRange(_woltersKluwerAccessRightUnitOfWork.PublicationTitleCodeRepository.GetPublicationTitleExternalCodes(publicationTitleIds));
            }
            return companyAccessRightsMetadata;
        }

        /// <summary>
        /// Gets the publication title access detail.
        /// </summary>
        /// <param name="woltersKluwerPublisherIds">The wolters kluwer publisher ids.</param>
        /// <returns>Return publication titles access details</returns>
        private ICollection<PublicationTitleDTO> GetPublicationTitleAccessDetail(ICollection<int> woltersKluwerPublisherIds)
        {
            var publicationTitles = new List<PublicationTitleDTO>();
            if (woltersKluwerPublisherIds != null && woltersKluwerPublisherIds.Count > 0)
            {
                var allPublicationTitles = _woltersKluwerAccessRightUnitOfWork.PublicationTitleRepository.GetPublicationTitleAccessDetail(woltersKluwerPublisherIds);
                if (allPublicationTitles.Count > 0)
                {
                    var filteredPublicationTitles = allPublicationTitles.Where(x => !(x.AccessCode != null && x.AccessCode.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase))).ToList();
                    if (filteredPublicationTitles.Count > 0)
                    {
                        publicationTitles.AddRange(filteredPublicationTitles);
                    }
                }
            }
            return publicationTitles;
        }

        /// <summary>
        /// Processes the publication title access right.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="publicationTitle">The publication title.</param>
        /// <param name="company">The company.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        private void ProcessPublicationTitleAccessRight(CompanyAccessRightsMetadata companyAccessRightsMetadata, PublicationTitleDTO publicationTitle, CompanyDTO company, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations)
        {
            companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata = new PublicationTitleMetadata
            {
                PublicationTitleAccessCodeId = publicationTitle.AccessCodeID ?? 0
            };
            companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.ExternalCodes.AddRange(companyAccessRightsMetadata.PublicationTitlesExternalCodes.FirstOrDefault(x => x.Key == publicationTitle.ID).Value);

            if (companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.ExternalCodes.Count > 0)
            {
                companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleExternalCode = string.Join(";", companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.ExternalCodes);

                foreach (var site in companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation)
                {
                    companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata = new SiteWiseAccessRightMetadata
                    {
                        SubSiteId = site.SiteID,
                        PublicationTitleContract = companyAccessRightsMetadata.PublicationContract.FirstOrDefault(x => x.Id == publicationTitle.ID && x.CompanyId == companyAccessRightsMetadata.CompanyMetadata.CompanyId && x.SiteId == site.SiteID && x.ContractStartDate != null && x.ContractEndDate != null),
                        AvailableCompanyAccessRight = companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.FirstOrDefault(x => x.AccessCodeId == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId && x.SubSiteId == site.SiteID)
                    };

                    if (IsSubSiteAccessCodeMappingExist(companyAccessRightsMetadata))
                    {
                        SetPublicationTitleExternalCode(companyAccessRightsMetadata.CompanyMetadata);
                        if (!string.IsNullOrWhiteSpace(companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleExternalCode) && !IsPublisherCodeExcluded(companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleExternalCode, companyAccessRightsMetadata.ExcludedPublisherCodes))
                        {
                            SetPublicationTitleAccessFlags(companyAccessRightsMetadata);
                            if (!companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.IsCompanyAlreadyHavingAccess)
                            {
                                ManageAccessRights(companyAccessRightsMetadata, company, publicationTitle, site, woltersKluwerAccessRightDeviations);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Manages the access rights.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="company">The company.</param>
        /// <param name="publicationTitle">The publication title.</param>
        /// <param name="companySiteAccess">The company site access.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        private void ManageAccessRights(CompanyAccessRightsMetadata companyAccessRightsMetadata, CompanyDTO company, PublicationTitleDTO publicationTitle, CompanySiteAccessDTO companySiteAccess, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations)
        {
            var siteWiseAccessRightsData = companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata;
            if (siteWiseAccessRightsData.IsLegalIntelligenceAccessExcluded && !siteWiseAccessRightsData.IsWoltersKluwerAccess)
            {
                woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, GetPublicationTitleDifference(string.Equals(publicationTitle.Status, "Y", StringComparison.OrdinalIgnoreCase), true)));
                companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
            }
            else if (siteWiseAccessRightsData.IsLegalIntelligenceAccess && !siteWiseAccessRightsData.IsWoltersKluwerAccess)
            {
                if (!IsAccessCodeExistWithAddOperation(woltersKluwerAccessRightDeviations, companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId, companyAccessRightsMetadata.CompanyMetadata.CompanyId, siteWiseAccessRightsData.SubSiteId))
                {
                    var operation = string.Empty;
                    ExcludeSimilarAccessRights(companyAccessRightsMetadata, company, publicationTitle);
                    var woltersKluwerAccessRightDeviation = GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, string.Empty);
                    woltersKluwerAccessRightDeviation.Difference = GetWoltersKluwerAccessRightDifference(company.IsNoAutocorrectKluwerAccessRights, siteWiseAccessRightsData, companyAccessRightsMetadata.CompanyMetadata.CompanyId, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceIncorrectAccess, UiCultureCode), ref operation, publicationTitle);
                    woltersKluwerAccessRightDeviation.Operation = operation;
                    woltersKluwerAccessRightDeviations.Add(woltersKluwerAccessRightDeviation);
                    companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
                }
            }
            else if (siteWiseAccessRightsData.IsLegalIntelligenceAccessExcluded && siteWiseAccessRightsData.IsWoltersKluwerAccess)
            {
                woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, GetPublicationTitleDifference(string.Equals(publicationTitle.Status, "Y", StringComparison.OrdinalIgnoreCase), false)));
            }
            else if (!siteWiseAccessRightsData.IsLegalIntelligenceAccess && siteWiseAccessRightsData.IsWoltersKluwerAccess)
            {
                if (companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId > 0)
                {
                    var operation = string.Empty;
                    RemoveRecordedAsDeletedAccessCode(woltersKluwerAccessRightDeviations, companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId, companyAccessRightsMetadata.CompanyMetadata.CompanyId, siteWiseAccessRightsData.SubSiteId);
                    if (string.Equals("Y", publicationTitle.Status, StringComparison.OrdinalIgnoreCase) && !company.IsNoAutocorrectKluwerAccessRights)
                    {
                        companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.Add(new CompanyAccessRight { AccessCodeId = companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId, IsExcluded = false, SubSiteId = siteWiseAccessRightsData.SubSiteId, Operation = WoltersKluwerAccessRightDeviationOperation.Add });
                    }

                    var woltersKluwerAccessRightDeviation = GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, string.Empty);
                    woltersKluwerAccessRightDeviation.Difference = GetWoltersKluwerAccessRightDifference(company.IsNoAutocorrectKluwerAccessRights, siteWiseAccessRightsData, companyAccessRightsMetadata.CompanyMetadata.CompanyId, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccess, UiCultureCode), ref operation, publicationTitle);
                    woltersKluwerAccessRightDeviation.Operation = operation;
                    woltersKluwerAccessRightDeviations.Add(woltersKluwerAccessRightDeviation);
                }
                else
                {
                    woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessNoAccessCode, UiCultureCode)));
                }

                companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
            }
            else if (siteWiseAccessRightsData.IsAccessCodeDeviation)
            {
                var isAlreadyExist = woltersKluwerAccessRightDeviations.Any(x => x.PublicationTitleId == publicationTitle.ID && x.CompanyId == companyAccessRightsMetadata.CompanyMetadata.CompanyId && x.SubSiteId == siteWiseAccessRightsData.SubSiteId);
                if (!isAlreadyExist)
                {
                    var woltersKluwerAccessRightDeviation = GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, string.Empty);
                    woltersKluwerAccessRightDeviation.Difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceAccessRightsSet, UiCultureCode);
                    woltersKluwerAccessRightDeviation.Operation = WoltersKluwerAccessRightDeviationOperation.Add;
                    woltersKluwerAccessRightDeviations.Add(woltersKluwerAccessRightDeviation);
                }
            }
            else if (siteWiseAccessRightsData.IsLegalIntelligenceAccess && siteWiseAccessRightsData.IsWoltersKluwerAccess)
            {

                if (string.Equals("Y", publicationTitle.Status, StringComparison.OrdinalIgnoreCase))
                {
                    var publicationTitleContract = GetPublisherContract(siteWiseAccessRightsData.PublicationTitleContract);
                    if (!string.IsNullOrWhiteSpace(publicationTitleContract))
                    {
                        woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferencePublisherContract, UiCultureCode)));
                        companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
                    }
                }
                else
                {
                    woltersKluwerAccessRightDeviations.Add(GetWoltersKluwerAccessRightDeviation(company, companyAccessRightsMetadata.CompanyMetadata, publicationTitle, companySiteAccess, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessInactive, UiCultureCode)));
                    companyAccessRightsMetadata.CompanyMetadata.IsAllAccessRightsAlreadySet = false;
                }

            }
        }

        /// <summary>
        /// Excludes the similar access rights.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <param name="company">The company.</param>
        /// <param name="publicationTitle">The publication title.</param>
        private static void ExcludeSimilarAccessRights(CompanyAccessRightsMetadata companyAccessRightsMetadata, CompanyDTO company, PublicationTitleDTO publicationTitle)
        {
            if (string.Equals("Y", publicationTitle.Status, StringComparison.OrdinalIgnoreCase) && !company.IsNoAutocorrectKluwerAccessRights)
            {
                var existingCompanyAccessRights = companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.Where(x => x.AccessCodeId == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId && x.SubSiteId == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.SubSiteId).ToList();
                if (existingCompanyAccessRights.Count > 0)
                {
                    existingCompanyAccessRights.ForEach(x => companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.Remove(x));
                }
            }
        }

        /// <summary>
        /// Sets the publication title access flags.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        private static void SetPublicationTitleAccessFlags(CompanyAccessRightsMetadata companyAccessRightsMetadata)
        {
            var siteWiseAccessRightMetadata = companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata;
            siteWiseAccessRightMetadata.IsLegalIntelligenceAccess = !siteWiseAccessRightMetadata.AvailableCompanyAccessRight?.IsExcluded ?? false;
            siteWiseAccessRightMetadata.IsLegalIntelligenceAccessExcluded = siteWiseAccessRightMetadata.AvailableCompanyAccessRight?.IsExcluded ?? false;
            siteWiseAccessRightMetadata.IsAccessCodeDeviation = string.Equals(WoltersKluwerAccessRightDeviationOperation.Add, siteWiseAccessRightMetadata.AvailableCompanyAccessRight?.Operation, StringComparison.OrdinalIgnoreCase);
            siteWiseAccessRightMetadata.IsWoltersKluwerAccess = IsWoltersKluwerAccess(companyAccessRightsMetadata);
            siteWiseAccessRightMetadata.IsCompanyAlreadyHavingAccess = IsCompanyAlreadyHavingAccessToAnySite(companyAccessRightsMetadata);
        }


        /// <summary>
        /// Determines whether the specified company access rights has wolters kluwer access.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <returns>
        ///   <c>true</c> if the specified company access rights has wolters kluwer access; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsWoltersKluwerAccess(CompanyAccessRightsMetadata companyAccessRightsMetadata)
        {
            return companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId == 0 ? companyAccessRightsMetadata.CompanyMetadata.WoltersKluwerAccessRights.Any(x => x.AccessCodeId == null && companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.ExternalCodes.Contains(x.ExternalCode)) : companyAccessRightsMetadata.CompanyMetadata.WoltersKluwerAccessRights.Any(x => x.AccessCodeId == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId && companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.ExternalCodes.Contains(x.ExternalCode));
        }

        /// <summary>
        /// Determines whether the company has already having access to any site.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <returns>
        ///   <c>true</c> if the company has already having access to any site; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsCompanyAlreadyHavingAccessToAnySite(CompanyAccessRightsMetadata companyAccessRightsMetadata)
        {
            return companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Count > 1 && companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.IsWoltersKluwerAccess && !companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.IsLegalIntelligenceAccess && !companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.IsLegalIntelligenceAccessExcluded && companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId > 0 && companyAccessRightsMetadata.CompanyMetadata.CompanyAccessRights.Any(x => x.AccessCodeId == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId && companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Select(y => y.SiteID).Contains(x.SubSiteId) && !string.Equals(WoltersKluwerAccessRightDeviationOperation.Add, x.Operation, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Sets the publication title external code.
        /// </summary>
        /// <param name="companyMetadata">The company metadata.</param>
        /// <returns>Set publication title external code</returns>
        private static void SetPublicationTitleExternalCode(CompanyMetadata companyMetadata)
        {
            if (companyMetadata.PublicationTitleMetadata.ExternalCodes.Count > 0)
            {
                var companyHasAccess = companyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.AvailableCompanyAccessRight != null && !companyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.AvailableCompanyAccessRight.IsExcluded;
                if (companyHasAccess)
                {
                    var woltersKluwerExternalCode = companyMetadata.WoltersKluwerAccessRights.FirstOrDefault(x => x.AccessCodeId == companyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId)?.ExternalCode;
                    if (!string.IsNullOrWhiteSpace(woltersKluwerExternalCode))
                    {
                        companyMetadata.PublicationTitleMetadata.PublicationTitleExternalCode = woltersKluwerExternalCode;
                    }
                }
            }
        }

        /// <summary>
        /// Updates the access rights.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="currentCompanyId">The current company identifier.</param>
        /// <param name="company">The company.</param>
        /// <param name="legalIntelligenceAdminUserId">The legal intelligence admin user identifier.</param>
        /// <param name="companySiteAccess">The company site access.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="addCompanyAccesses">The add company accesses.</param>
        /// <param name="removeCompanyAccesses">The remove company accesses.</param>
        /// <param name="requestedBy">The requested by.</param>
        private void UpdateAccessRights(string mode, int currentCompanyId, CompanyDTO company, int legalIntelligenceAdminUserId, ICollection<CompanySiteAccessDTO> companySiteAccess, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations, ICollection<CompanyAccessDTO> addCompanyAccesses, ICollection<CompanyAccessDTO> removeCompanyAccesses, int? requestedBy)
        {
            if (string.Equals(mode, ExecutionMode.Process, StringComparison.OrdinalIgnoreCase))
            {
                var deletedSubSiteIds = new List<int>();
                var deviationOperations = new[] { WoltersKluwerAccessRightDeviationOperation.Add, WoltersKluwerAccessRightDeviationOperation.Delete };
                foreach (var subSite in companySiteAccess)
                {
                    var updatedCompanyAccess = woltersKluwerAccessRightDeviations.Where(x => x.CompanyId == currentCompanyId && x.AccessCodeId > 0 && x.SubSiteId == subSite.SiteID && deviationOperations.Contains(x.Operation, StringComparer.OrdinalIgnoreCase)).ToList();
                    foreach (var companyAccess in updatedCompanyAccess)
                    {
                        ProcessCompanyAccess(currentCompanyId, companyAccess, subSite, deletedSubSiteIds, addCompanyAccesses, removeCompanyAccesses);
                    }
                }
                var uniqueSubSiteIds = addCompanyAccesses.Select(x => x.SiteID).Distinct().ToList();
                foreach (var deletedSubSiteId in deletedSubSiteIds)
                {
                    if (!uniqueSubSiteIds.Contains(deletedSubSiteId))
                    {
                        uniqueSubSiteIds.Add(deletedSubSiteId);
                    }
                }
                foreach (var subSiteId in uniqueSubSiteIds)
                {
                    var publisherChanges = new List<string>();
                    var addCompanyAccessSubSiteWise = addCompanyAccesses.Where(x => x.SiteID == subSiteId).ToList();
                    foreach (var companyAccess in addCompanyAccessSubSiteWise)
                    {
                        _woltersKluwerAccessRightUnitOfWork.CompanyAccessRepository.Add(new List<CompanyAccess> { Mapper.Map<CompanyAccessDTO, CompanyAccess>(companyAccess) });
                        SetPublisherChangeLog(companyAccess, publisherChanges, false);
                    }
                    var removeCompanyAccessSubSiteWise = removeCompanyAccesses.Where(x => x.SiteID == subSiteId).ToList();
                    foreach (var companyAccess in removeCompanyAccessSubSiteWise)
                    {
                        _woltersKluwerAccessRightUnitOfWork.CompanyAccessRepository.Delete(new List<CompanyAccess> { Mapper.Map<CompanyAccessDTO, CompanyAccess>(companyAccess) });
                        _woltersKluwerAccessRightUnitOfWork.PublicationTitleContractRepository.DeleteContractByAccessCode(companyAccess.AccessCodeID, companyAccess.CompID, companyAccess.SiteID);
                        _woltersKluwerAccessRightUnitOfWork.UserAccessRepository.RemoveAccessCodeByCompany(companyAccess.CompID, companyAccess.SiteID, new List<int> { companyAccess.AccessCodeID });
                        SetPublisherChangeLog(companyAccess, publisherChanges, true);
                    }
                    if (publisherChanges.HasItem())
                    {
                        var changeLog = new StringBuilder(AuditTrail.CompanyAccessToSource);
                        changeLog.Append(TextSymbol.Linefeed);
                        changeLog.Append(string.Concat(AuditTrail.SubSiteCode, companySiteAccess.FirstOrDefault(x => x.SiteID == subSiteId)?.SiteCode));
                        changeLog.Append(TextSymbol.Linefeed);
                        const int batchSize = 30;
                        var batchCount = publisherChanges.Count > batchSize ? publisherChanges.Count / batchSize : 0;
                        do
                        {
                            var publisherChangesMade = publisherChanges.Skip(batchCount * batchSize).Take(batchSize).ToList();
                            var publisherChangeLog = new StringBuilder();
                            foreach (var changes in publisherChangesMade)
                            {
                                publisherChangeLog.Append(changes + ", ");
                            }
                            changeLog.Append(publisherChangeLog);
                            LogAccessCodeRightsChange(company, legalIntelligenceAdminUserId, subSiteId, changeLog.ToString(), requestedBy);
                            batchCount--;
                        } while (batchCount >= 0);
                    }
                }
            }
        }

        /// <summary>
        /// Processes the company access.
        /// </summary>
        /// <param name="currentCompanyId">The current company identifier.</param>
        /// <param name="companyAccess">The company access.</param>
        /// <param name="companySiteAccess">The company site access.</param>
        /// <param name="deletedSubSiteIds">The deleted sub site ids.</param>
        /// <param name="addCompanyAccesses">The add company accesses.</param>
        /// <param name="removeCompanyAccesses">The remove company accesses.</param>
        private void ProcessCompanyAccess(int currentCompanyId, WoltersKluwerAccessRightDeviation companyAccess, CompanySiteAccessDTO companySiteAccess, ICollection<int> deletedSubSiteIds, ICollection<CompanyAccessDTO> addCompanyAccesses, ICollection<CompanyAccessDTO> removeCompanyAccesses)
        {
            var accessCodeId = companyAccess.AccessCodeId;
            if (string.Equals(companyAccess.Operation, WoltersKluwerAccessRightDeviationOperation.Add, StringComparison.OrdinalIgnoreCase))
            {
                var isAlreadyIncluded = addCompanyAccesses.Any(x => x.AccessCodeID == accessCodeId && x.SiteID == companySiteAccess.SiteID);
                var companyAlreadyHasAccess = GetCompanyAccess(currentCompanyId, companySiteAccess.SiteID, accessCodeId);
                if (!isAlreadyIncluded && companyAlreadyHasAccess == null)
                {
                    addCompanyAccesses.Add(new CompanyAccessDTO { AccessCodeID = accessCodeId, CompID = currentCompanyId, IsExcluded = false, SiteID = companySiteAccess.SiteID, IsAccessToAllUsers = true, PublicationTitleName = companyAccess.PublicationTitle, PublisherName = companyAccess.PublisherName });
                }
            }
            else
            {
                if (!deletedSubSiteIds.Contains(companySiteAccess.SiteID))
                {
                    deletedSubSiteIds.Add(companySiteAccess.SiteID);
                }
                removeCompanyAccesses.Add(new CompanyAccessDTO { AccessCodeID = accessCodeId, CompID = currentCompanyId, SiteID = companySiteAccess.SiteID, PublicationTitleName = companyAccess.PublicationTitle, PublisherName = companyAccess.PublisherName });
            }
        }

        /// <summary>
        /// Gets the wolters kluwer access rights.
        /// </summary>
        /// <param name="companyMetadata">The company metadata.</param>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="company">The company.</param>
        /// <returns>
        /// Return wolters kluwer access rights object
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private WoltersKluwerAccessRightInformation GetWoltersKluwerAccessRights(CompanyMetadata companyMetadata, CompanyDTO company, ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations)
        {
            var response = new WoltersKluwerAccessRightInformation { IsSuccess = false };
            if (!string.IsNullOrWhiteSpace(companyMetadata.CustomerId))
            {
                var attemptCount = 0;
                do
                {
                    attemptCount += 1;
                    try
                    {
                        var subscriptionInformation = _woltersKluwerAccessRightHelper.GetSubscription(companyMetadata.CompanyId, companyMetadata.CustomerId);
                        response.IsSuccess = true;
                        if (subscriptionInformation != null && subscriptionInformation.SubscriptionCodes?.Count > 0)
                        {
                            var accessRights = GetWoltersKluwerAccessRights(subscriptionInformation);
                            if (accessRights != null && accessRights.Count > 0)
                            {
                                response.WoltersKluwerAccessRights.AddRange(accessRights);
                            }
                        }
                        break;
                    }
                    catch (Exception ex)
                    {
                        var difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportNotSubscriptionServiceExceptionMessage, UiCultureCode);
                        var accessRightDeviations = companyMetadata.SubSitesInformation.Select(site => GetWoltersKluwerAccessRightDeviation(company, companyMetadata, null, site, difference)).ToList();
                        AddAccessRightsDeviations(woltersKluwerAccessRightDeviations, accessRightDeviations);
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "{0} for companyId:{1}, CompanyName: {2}, AttemptCount:{3}  Error Message:{4}", difference, companyMetadata.CompanyId, companyMetadata.CompanyName, attemptCount, ex.Message));
                    }
                } while (attemptCount < 2);
            }
            return response;
        }

        /// <summary>
        /// Gets the publication title difference.
        /// </summary>
        /// <param name="isPublicationTitleStatusActive">if publication title status active then set to <c>true</c> otherwise, <c>false</c></param>
        /// <param name="isIncorrectAccess">if incorrect access set to <c>true</c> otherwise, <c>false</c></param>
        /// <returns></returns>
        private string GetPublicationTitleDifference(bool isPublicationTitleStatusActive, bool isIncorrectAccess)
        {
            var incorrectAccessMessage = isPublicationTitleStatusActive ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceIncorrectAccessExcluded, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceIncorrectAccessInactive, UiCultureCode);
            var missingAccessMessage = isPublicationTitleStatusActive ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessExcluded, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessInactive, UiCultureCode);
            return isIncorrectAccess ? incorrectAccessMessage : missingAccessMessage;
        }

        /// <summary>
        /// Determines whether current publication external code is  excluded.
        /// </summary>
        /// <param name="publicationTitleExternalCode">The publication title external code.</param>
        /// <param name="excludedExternalCodes">The excluded external codes.</param>
        /// <returns>
        ///   <c>true</c> if current publication external code is excluded; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsPublisherCodeExcluded(string publicationTitleExternalCode, ICollection<string> excludedExternalCodes)
        {
            return excludedExternalCodes != null && excludedExternalCodes.Count > 0 && excludedExternalCodes.ContainsWithoutCase(publicationTitleExternalCode);
        }

        /// <summary>
        /// Determines whether company access-right data already mapped with any sub-site access-code.
        /// </summary>
        /// <param name="companyAccessRightsMetadata">The company access rights metadata.</param>
        /// <returns>
        ///   <c>true</c> if company access-right data already mapped with any sub-site access-code; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSubSiteAccessCodeMappingExist(CompanyAccessRightsMetadata companyAccessRightsMetadata)
        {
            var accessCodeMapped = true;
            if (companyAccessRightsMetadata.CompanyMetadata.SubSitesInformation.Count > 1 && companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId > 0 && companyAccessRightsMetadata.SiteAccessCodeMappings != null && companyAccessRightsMetadata.SiteAccessCodeMappings.Count > 0)
            {
                accessCodeMapped = companyAccessRightsMetadata.SiteAccessCodeMappings.Any(x => x.AccessCodeID == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.PublicationTitleAccessCodeId && x.SiteID == companyAccessRightsMetadata.CompanyMetadata.PublicationTitleMetadata.SiteWiseAccessRightMetadata.SubSiteId);
            }
            return accessCodeMapped;
        }

        /// <summary>
        /// Gets the wolters kluwer access rights.
        /// </summary>
        /// <param name="subscriptionInformation">The subscription information.</param>
        /// <returns>Return wolters kluwer access rights</returns>
        private static ICollection<WoltersKluwerAccessRight> GetWoltersKluwerAccessRights(SubscriptionInformation subscriptionInformation)
        {
            var woltersKluwerAccessRights = new List<WoltersKluwerAccessRight>();
            foreach (var subscriptionCode in subscriptionInformation.SubscriptionCodes)
            {
                if (subscriptionCode.Titles != null && subscriptionCode.Titles.Count > 0)
                {
                    woltersKluwerAccessRights.AddRange(subscriptionCode.Titles.Select(publicationTitleInfo => new WoltersKluwerAccessRight
                    {
                        PublicationTitleId = publicationTitleInfo.Id,
                        PublicationTitle = publicationTitleInfo.Name,
                        DisplayCode = publicationTitleInfo.DisplayCode,
                        AccessCodeId = publicationTitleInfo.AccessCodeId,
                        ExternalCode = subscriptionCode.Code
                    }));
                }
                else
                {
                    woltersKluwerAccessRights.Add(new WoltersKluwerAccessRight { ExternalCode = subscriptionCode.Code });
                }
            }
            return woltersKluwerAccessRights;
        }

        /// <summary>
        /// Gets the company access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>
        /// Returns company access rights
        /// </returns>
        private ICollection<CompanyAccessRight> GetCompanyAccessRights(int companyId, ICollection<int> publisherIds)
        {
            var companyAccessRights = new List<CompanyAccessRight>();
            var companyAccess = _woltersKluwerAccessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccesses(publisherIds, companyId);
            if (companyAccess != null && companyAccess.Count > 0)
            {
                companyAccessRights.AddRange(Mapper.Map<ICollection<CompanyAccessDTO>, ICollection<CompanyAccessRight>>(companyAccess));
            }
            return companyAccessRights;
        }

        /// <summary>
        /// Adds the access rights deviations.
        /// </summary>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="accessRightsDeviations">The access rights deviations.</param>
        private static void AddAccessRightsDeviations(ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations, ICollection<WoltersKluwerAccessRightDeviation> accessRightsDeviations)
        {
            if (accessRightsDeviations.Count > 0)
            {
                woltersKluwerAccessRightDeviations.AddRange(accessRightsDeviations);
            }
        }

        /// <summary>
        /// Gets the wolters kluwer access right deviation.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <param name="companyMetadata">The company metadata.</param>
        /// <param name="publicationTitle">The publication title.</param>
        /// <param name="site">The site.</param>
        /// <param name="difference">The difference.</param>
        /// <returns>
        /// Returns wolters kluwer access rights deviation record
        /// </returns>
        private WoltersKluwerAccessRightDeviation GetWoltersKluwerAccessRightDeviation(CompanyDTO company, CompanyMetadata companyMetadata, PublicationTitleDTO publicationTitle, CompanySiteAccessDTO site, string difference)
        {
            var woltersKluwerAccessRightDeviation = new WoltersKluwerAccessRightDeviation
            {
                CompanyId = company.CompID,
                CompanyName = company.Name,
                SubSiteId = site?.SiteID ?? 0,
                SubSiteCode = site?.SiteCode,
                LegalIntelligenceContract = companyMetadata.LegalIntelligenceContract,
                SessionRequestVariable = company.SessionRequestVariable,
                IsAutocorrectAccessRights = !company.IsNoAutocorrectKluwerAccessRights,
                Fallback = companyMetadata.FallbackStatus,
                Difference = difference,
                CompanyContractStartDate = company.Contract_Start,
                CompanyContractEndDate = company.Contract_End,
                PublicationTitleCode = companyMetadata.PublicationTitleMetadata?.PublicationTitleExternalCode,
            };
            if (publicationTitle != null)
            {
                woltersKluwerAccessRightDeviation.PublicationTitleId = publicationTitle.ID;
                woltersKluwerAccessRightDeviation.PublicationTitle = !string.IsNullOrWhiteSpace(publicationTitle.Displaycode) && !string.Equals(publicationTitle.Displaycode, publicationTitle.Name, StringComparison.OrdinalIgnoreCase) ? string.Format(CultureInfo.InvariantCulture, "{0}-{1}", publicationTitle.Displaycode, publicationTitle.Name) : publicationTitle.Name;
                woltersKluwerAccessRightDeviation.PublicationStatus = string.Equals(publicationTitle.Status, "Y", StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportStatusActive, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportStatusInactive, UiCultureCode);
                woltersKluwerAccessRightDeviation.AccessCodeId = publicationTitle.AccessCodeID ?? 0;
                woltersKluwerAccessRightDeviation.PublisherContract = companyMetadata.PublicationTitleMetadata?.SiteWiseAccessRightMetadata?.PublicationTitleContract != null ? GetPublisherContract(companyMetadata.PublicationTitleMetadata?.SiteWiseAccessRightMetadata?.PublicationTitleContract) : string.Empty;
                woltersKluwerAccessRightDeviation.PublisherName = publicationTitle.PublisherName;
            }
            return woltersKluwerAccessRightDeviation;
        }

        /// <summary>
        /// Gets the publisher contract.
        /// </summary>
        /// <param name="publicationTitleContract">The publication title contract.</param>
        /// <returns>
        /// Return publisher contract
        /// </returns>
        private string GetPublisherContract(PublicationTitleContract publicationTitleContract)
        {
            var contract = string.Empty;
            if (publicationTitleContract != null)
            {
                if (publicationTitleContract.ContractStartDate.HasValue && publicationTitleContract.ContractStartDate.Value > DateTime.Today)
                {
                    contract = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportContractNotYetActive, UiCultureCode);
                }
                if (publicationTitleContract.ContractEndDate.HasValue && publicationTitleContract.ContractEndDate.Value < DateTime.Today)
                {
                    contract = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportContractExpired, UiCultureCode);
                }
            }
            return contract;
        }

        /// <summary>
        /// Gets the wolters kluwer publisher identifiers.
        /// </summary>
        /// <returns>Return wolters kluwer publisher identifiers</returns>
        private ICollection<int> GetWoltersKluwerPublisherIds()
        {
            var woltersKluwerPublisherIds = new List<int>();
            var publisherIds = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.KluwerPublisherIds, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(publisherIds))
            {
                woltersKluwerPublisherIds.AddRange(publisherIds.Split(',').Select(int.Parse));
            }
            return woltersKluwerPublisherIds;
        }

        /// <summary>
        /// Gets the wolters kluwer publisher sso identifier.
        /// </summary>
        /// <returns>Return wolters kluwer publisher sso identifier</returns>
        private long GetWoltersKluwerPublisherSsoId()
        {
            return ApplicationConfigurationManager.GetKey<long>(ConfigKeys.KluwerSsoDetailsId, SubSiteCode);
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherSsoId">The publisher sso identifier.</param>
        /// <returns>Return companies</returns>
        private ICollection<CompanyDTO> GetCompanies(int? companyId, long publisherSsoId)
        {
            var companies = new List<CompanyDTO>();
            if (publisherSsoId > 0)
            {
                var ssoCompanies = _woltersKluwerAccessRightUnitOfWork.CompanyRepository.GetCompanies(companyId, publisherSsoId);
                if (ssoCompanies.HasData())
                {
                    foreach (DataRow company in ssoCompanies.Tables[0].Rows)
                    {
                        companies.Add(new CompanyDTO
                        {
                            CompID = company.Field<int>("CompID"),
                            Name = company.Field<string>("Name"),
                            PilotType = company.Field<string>("PilotType"),
                            Contract_Start = company.Field<DateTime>("ContractStart"),
                            Contract_End = company.Field<DateTime?>("ContractEnd"),
                            IsUseKluwerEIP = company.Field<bool>("IsKluwerEIP"),
                            IsExcludeKluwerAccessRightsCheck = company.Field<bool>("IsExcludeKluwerAccessrightsCheck"),
                            IsPublisher = company.Field<bool>("IsPublisher"),
                            IsNoAutocorrectKluwerAccessRights = company.Field<bool>("IsNoAutoCorrectKluwerAccessRights"),
                            SessionRequestVariable = company.Field<string>("SessionRequestVariable"),
                            SsoId = company.Field<long?>("CompanySsoId")
                        });
                    }
                }
            }
            return companies;
        }

        /// <summary>
        /// Gets the publication title contract.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>Return publication title contract</returns>
        private ICollection<PublicationTitleContract> GetPublicationTitleContract(ICollection<int> publisherIds)
        {
            var publicationTitleContract = new List<PublicationTitleContract>();
            var contracts = _woltersKluwerAccessRightUnitOfWork.PublisherContractRepository.GetPublisherContract(publisherIds);
            if (contracts.HasData())
            {
                foreach (DataRow titleContract in contracts.Tables[0].Rows)
                {
                    publicationTitleContract.Add(
                        new PublicationTitleContract
                        {
                            CompanyId = titleContract.Field<int>("CompID"),
                            SiteId = titleContract.Field<int>("SiteID"),
                            Id = titleContract.Field<int>("PublicationTitleID"),
                            ContractStartDate = titleContract.Field<DateTime?>("PublicationTitleStartDate"),
                            ContractEndDate = titleContract.Field<DateTime?>("PublicationTitleEndDate")
                        });
                }
            }
            return publicationTitleContract;
        }

        /// <summary>
        /// Gets the legal intelligence contract.
        /// </summary>
        /// <param name="pilotType">Type of the pilot.</param>
        /// <param name="isPublisher">if set to <c>true</c> when current company is of publisher.</param>
        /// <param name="companyContractStartDate">The company contract start date.</param>
        /// <param name="companyContractEndDate">The company contract end date.</param>
        /// <returns>Return legal intelligence contract</returns>
        private string GetLegalIntelligenceContract(string pilotType, bool? isPublisher, DateTime companyContractStartDate, DateTime? companyContractEndDate)
        {
            var contract = new StringBuilder();
            if (string.Equals(pilotType, PilotType.Internal, StringComparison.OrdinalIgnoreCase))
            {
                contract.Append(TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportInternalPilot, UiCultureCode));
            }
            else if (string.Equals(pilotType, PilotType.Customer, StringComparison.OrdinalIgnoreCase))
            {
                contract.Append(TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportCustomerPilot, UiCultureCode));
            }
            else if (isPublisher.HasValue && isPublisher.Value)
            {
                contract.Append(TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportPublisher, UiCultureCode));
            }
            else
            {
                contract.Append(TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportCustomer, UiCultureCode));
            }

            if (companyContractStartDate > DateTime.Today)
            {
                contract.Append(string.Format(CultureInfo.InvariantCulture, "({0})", TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportContractNotYetActive, UiCultureCode)));
            }
            else if (companyContractEndDate.HasValue && companyContractEndDate.Value < DateTime.Today)
            {
                contract.Append(string.Format(CultureInfo.InvariantCulture, "({0})", TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportContractExpired, UiCultureCode)));
            }
            return contract.ToString();
        }

        /// <summary>
        /// Gets the wolters kluwer access right difference.
        /// </summary>
        /// <param name="isNoAutoCorrectKluwerAccessRights">if set to <c>true</c> is no automatic correct kluwer access rights.</param>
        /// <param name="siteWiseAccessRightMetadata">The site wise access right metadata.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="primaryDifference">The primary difference.</param>
        /// <param name="operation">The operation.</param>
        /// <param name="publicationTitle">The publication title.</param>
        /// <returns>
        /// Return wolters kluwer access rights difference
        /// </returns>
        private string GetWoltersKluwerAccessRightDifference(bool isNoAutoCorrectKluwerAccessRights, SiteWiseAccessRightMetadata siteWiseAccessRightMetadata, int companyId, string primaryDifference, ref string operation, PublicationTitleDTO publicationTitle)
        {
            var difference = primaryDifference;
            var isPublicationTitleActive = string.Equals("Y", publicationTitle.Status, StringComparison.OrdinalIgnoreCase);
            if (!isPublicationTitleActive)
            {
                difference = string.Concat(difference, string.Format(CultureInfo.InvariantCulture, "({0})", TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportStatusInactive, UiCultureCode)));
            }

            if (!isNoAutoCorrectKluwerAccessRights)
            {
                if (siteWiseAccessRightMetadata.IsLegalIntelligenceAccess && !siteWiseAccessRightMetadata.IsWoltersKluwerAccess)
                {
                    if (isPublicationTitleActive)
                    {
                        var companyAccess = GetCompanyAccess(companyId, siteWiseAccessRightMetadata.SubSiteId, publicationTitle.AccessCodeID ?? 0);
                        difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceAccessRightsCleared, UiCultureCode);
                        if (companyAccess != null)
                        {
                            if (companyAccess.IsExcluded)
                            {
                                difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceIncorrectAccessExcluded, UiCultureCode);
                            }
                            else
                            {
                                operation = WoltersKluwerAccessRightDeviationOperation.Delete;
                            }
                        }
                    }
                    else
                    {
                        difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceIncorrectAccessInactive, UiCultureCode);
                    }
                }
                else if (siteWiseAccessRightMetadata.IsWoltersKluwerAccess && !siteWiseAccessRightMetadata.IsLegalIntelligenceAccess)
                {
                    if (isPublicationTitleActive)
                    {
                        operation = WoltersKluwerAccessRightDeviationOperation.Add;
                        var companyAccess = GetCompanyAccess(companyId, siteWiseAccessRightMetadata.SubSiteId, publicationTitle.AccessCodeID ?? 0);
                        difference = companyAccess != null && companyAccess.IsExcluded ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessExcluded, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceAccessRightsSet, UiCultureCode);
                    }
                    else
                    {
                        difference = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportDifferenceMissingAccessInactive, UiCultureCode);
                    }
                }
            }
            return difference;
        }

        /// <summary>
        /// Gets the company access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <returns>
        /// Return company access
        /// </returns>
        private CompanyAccess GetCompanyAccess(int companyId, int subSiteId, int accessCodeId)
        {
            CompanyAccess companyAccess = null;
            if (accessCodeId > 0)
            {
                companyAccess = _woltersKluwerAccessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccess(companyId, accessCodeId, subSiteId);
            }
            return companyAccess;
        }

        /// <summary>
        /// Removes the recorded as deleted access code.
        /// </summary>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="publicationTitleAccessCodeId">The publication title access code identifier.</param>
        /// <param name="currentCompanyId">The current company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        private static void RemoveRecordedAsDeletedAccessCode(ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations, int publicationTitleAccessCodeId, int currentCompanyId, int subSiteId)
        {
            var existingInDeleteDeviationRecords = woltersKluwerAccessRightDeviations.Where(x => x.AccessCodeId == publicationTitleAccessCodeId && x.CompanyId == currentCompanyId && x.SubSiteId == subSiteId && string.Equals(x.Operation, WoltersKluwerAccessRightDeviationOperation.Delete, StringComparison.OrdinalIgnoreCase)).ToList();
            if (existingInDeleteDeviationRecords.Count > 0)
            {
                foreach (var deviation in existingInDeleteDeviationRecords)
                {
                    woltersKluwerAccessRightDeviations.Remove(deviation);
                }
            }
        }

        /// <summary>
        /// Determines whether access code exist with add operation.
        /// </summary>
        /// <param name="woltersKluwerAccessRightDeviations">The wolters kluwer access right deviations.</param>
        /// <param name="publicationTitleAccessCodeId">The publication title access code identifier.</param>
        /// <param name="currentCompanyId">The current company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        ///   <c>true</c> if is access code exist with add operation; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAccessCodeExistWithAddOperation(ICollection<WoltersKluwerAccessRightDeviation> woltersKluwerAccessRightDeviations, int publicationTitleAccessCodeId, int currentCompanyId, int subSiteId)
        {
            return woltersKluwerAccessRightDeviations.Any(x => x.AccessCodeId == publicationTitleAccessCodeId && x.CompanyId == currentCompanyId && x.SubSiteId == subSiteId && string.Equals(x.Operation, WoltersKluwerAccessRightDeviationOperation.Add, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Sets the publisher change log.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        /// <param name="publisherChanges">The publisher changes.</param>
        /// <param name="isRemoved">if set to <c>true</c> is removed.</param>
        private static void SetPublisherChangeLog(CompanyAccessDTO companyAccess, ICollection<string> publisherChanges, bool isRemoved)
        {
            if (publisherChanges.Count > 0)
            {
                publisherChanges.Add(TextSymbol.Linefeed);
            }
            const string separator = ",";
            publisherChanges.Add(string.Concat(AuditTrail.PublisherName, companyAccess.PublisherName));
            publisherChanges.Add(string.Concat(separator, AuditTrail.PublicationTitleName, companyAccess.PublicationTitleName));
            if (isRemoved)
            {
                publisherChanges.Add(string.Concat(separator, CompanyLoggingInfo.AccessIndicator, CompanyLoggingInfo.UserAccessOff));
                publisherChanges.Add(string.Concat(separator, AuditTrail.AccessExcludedIndicator, AuditTrail.AccessExcludedOff));
                publisherChanges.Add(string.Concat(separator, CompanyLoggingInfo.UserDefaultIndicator, CompanyLoggingInfo.UserDefaultOff));
            }
            else
            {
                publisherChanges.Add(string.Concat(separator, CompanyLoggingInfo.AccessIndicator, companyAccess.IsExcluded ? CompanyLoggingInfo.UserAccessOff : CompanyLoggingInfo.UserAccessOn));
                publisherChanges.Add(string.Concat(separator, AuditTrail.AccessExcludedIndicator, companyAccess.IsExcluded ? AuditTrail.AccessExcludedOn : AuditTrail.AccessExcludedOff));
                publisherChanges.Add(string.Concat(separator, CompanyLoggingInfo.UserDefaultIndicator, companyAccess.IsAccessToAllUsers ? CompanyLoggingInfo.UserDefaultOn : CompanyLoggingInfo.UserDefaultOff));
            }
        }

        /// <summary>
        /// Logs the access code rights change.
        /// </summary>
        /// <param name="company">The company.</param>
        /// <param name="legalIntelligenceAdminUserId">The legal intelligence admin user identifier.</param>
        /// <param name="changeLog">The change log.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="requestedBy">The requested by.</param>
        private void LogAccessCodeRightsChange(CompanyDTO company, int legalIntelligenceAdminUserId, int subSiteId, string changeLog, int? requestedBy)
        {
            var adminName = "Wolters kluwer access-rights deviation report";
            if (requestedBy.HasValue)
            {
                var adminInfo = _woltersKluwerAccessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestedBy.Value);
                adminName = adminInfo?.FullName;
            }
            var applicationUsageLog = new ApplicationUsageLog
            {
                EventId = EventType.ChangeCompanyAccessRights,
                ChangesMadeByUserId = requestedBy ?? legalIntelligenceAdminUserId,
                CustomerCompanyId = company.CompID,
                CustomerCompanyName = company.Name,
                SubSiteId = subSiteId,
                ChangesMade = changeLog,
                AdministratorName = adminName
            };
            _woltersKluwerAccessRightHelper.LogAccessCodeRightsChange(applicationUsageLog);
        }

        /// <summary>
        /// Sets the connection string.
        /// </summary>
        private void SetConnectionString()
        {
            _woltersKluwerAccessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
        }


        /// <summary>
        /// Expires the access code caches.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="companyId">The company identifier.</param>
        private void ExpireAccessCodeCaches(string mode, int? companyId)
        {
            if (string.Equals(mode, ExecutionMode.Process, StringComparison.OrdinalIgnoreCase))
            {
                if (companyId.HasValue && companyId.Value > 0)
                {
                    _woltersKluwerAccessRightHelper.ExpireAccessCodeByCompany(companyId.Value);
                }
                else
                {
                    _woltersKluwerAccessRightHelper.ExpireAccessCodeCaches();
                }
            }
        }

        #endregion

    }
}
