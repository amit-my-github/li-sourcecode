using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Knowhow customer integration management class
    /// </summary>
    public class KnowhowCustomerIntegrationManagement : BusinessBase, IKnowhowCustomerIntegrationManagement
    {
        #region Member variables

        /// <summary>
        /// The knowhow customer integration repository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowCustomerIntegrationManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhow customer integration repository.</param>
        /// <param name="log">The logger.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        public KnowhowCustomerIntegrationManagement(string subSiteCode, IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, ILogger log, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader)
        {
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _log = log;
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
            _batchJobReportUploader = batchJobReportUploader;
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
            _log.SubSiteCode = subSiteCode;
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the customers of the deactivated knowhow.
        /// </summary>
        /// <returns>
        /// Returns the list of customers of the deactivated Knowhow.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Company.DeactivatedKnowhowCustomersResponse.set_Message(System.String)")]
        public DeactivatedKnowhowCustomersResponse GetDeactivatedKnowhowCustomers()
        {
            var deactivatedKnowhowCustomers = new DeactivatedKnowhowCustomersResponse();
            if (_batchJobProvider.GetStatus(BatchJobCodes.DeactivateKnowhowService))
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.DeactivateKnowhowService
                };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                var deactivateKnowhowCustomers = GetDeactivateKnowhowCustomers();
                if (deactivateKnowhowCustomers.Any())
                {
                    deactivatedKnowhowCustomers.DeactivatedKnowhowCustomers.AddRange(deactivateKnowhowCustomers);
                    var reportData = GenerateReport(deactivateKnowhowCustomers);
                    var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Txt);
                    var isFileUploaded = UploadReport(reportData, fileName);
                    batchJobRunData.FileName = fileName;
                    batchJobRunData.IsFileUploaded = isFileUploaded;
                }
                else
                {
                    deactivatedKnowhowCustomers.Message = ResponseStatus.DeactivatedKnowhowCustomerNotFound;
                }
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.DeactivateKnowhowService,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                deactivatedKnowhowCustomers.Message = ResponseStatus.BatchJobNotActive;
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            }
            return deactivatedKnowhowCustomers;
        }

        /// <summary>
        /// Gets the knowhow customer integration list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of knowhow customer integration details
        /// </returns>
        public ICollection<KnowhowCustomerIntegrationData> GetDataByCompanyId(int companyId)
        {
            var data = _knowhowCustomerIntegrationRepository.GetDataByCompanyId(companyId);
            if (data != null && data.Count > 0)
            {
                return data.Select(item => new KnowhowCustomerIntegrationData
                {
                    Id = item.Id,
                    AccountName = item.AccountName,
                    AccountPassword = item.AccountPassword,
                    AccessCode = item.AccessCode,
                    RemotePath = item.RemotePath,
                    CustomerBaseUrl = item.CustomerBaseUrl,
                    IsActive = item.IsActive,
                    KnowhowLibrarySystemId = item.KnowhowLibrarySystemId,
                    Priority = item.Priority,
                    Threshold = item.Threshold,
                    KnowhowCustomerId = item.KnowhowCustomerId,
                    LibrarySystemName = item.LibrarySystemName

                }).ToList();
            }
            return Enumerable.Empty<KnowhowCustomerIntegrationData>().ToList();
        }

        /// <summary>
        /// Saves the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationData">The knowhow customer integration data.</param>
        /// <param name="knowhowCustomerId">The knowhow customer identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string Save(ICollection<KnowhowCustomerIntegrationData> knowhowCustomerIntegrationData, int knowhowCustomerId)
        {
            if (knowhowCustomerIntegrationData == null) return ResponseStatus.Success;
            var knowhowData = knowhowCustomerIntegrationData.Where(x => x.KnowhowCustomerId <= 0).Select(x => x).ToList();
            if (knowhowData.Count > 0) 
            {
                foreach (var knowhow in knowhowData)
                {
                    knowhow.KnowhowCustomerId = knowhowCustomerId;
                }
            }
           
            var data = knowhowCustomerIntegrationData.Where(item => string.Equals(item.Operation, KnowhowOperationMode.Add, StringComparison.Ordinal)).ToList();
            if (data.Count > 0)
            {
                var addData = Mapper.Map<ICollection<KnowhowCustomerIntegrationData>, List<KnowhowCustomerIntegration>>(data);
                _knowhowCustomerIntegrationRepository.Save(addData);
            }
            data = knowhowCustomerIntegrationData.Where(item => string.Equals(item.Operation, KnowhowOperationMode.Edit, StringComparison.Ordinal)).ToList();
            if (data.Count > 0)
            {
                var updateData = Mapper.Map<ICollection<KnowhowCustomerIntegrationData>, List<KnowhowCustomerIntegration>>(data);
                _knowhowCustomerIntegrationRepository.Update(updateData);
            }
            var ids = knowhowCustomerIntegrationData.Where(item => string.Equals(item.Operation, KnowhowOperationMode.Delete, StringComparison.Ordinal)).Select(item => item.Id).ToList();
            if (ids.Count > 0)
            {
                _knowhowCustomerIntegrationRepository.Delete(ids);
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Automatically deactivates the Knowhow customers when company expires.
        /// </summary>
        /// <returns>
        /// Returns the list of  which has expired.
        /// </returns>
        private ICollection<DeactivatedKnowhowCustomer> GetDeactivateKnowhowCustomers()
        {
            var knowHowCustomers = _knowhowCustomerIntegrationRepository.DeactivateKnowhow();
            var deactivatedKnowhowCustomers = new Collection<DeactivatedKnowhowCustomer>();
            if (knowHowCustomers.Any())
            {
                deactivatedKnowhowCustomers.AddRange(knowHowCustomers.Select(item => new DeactivatedKnowhowCustomer
                {
                    CompanyName = item.Name,
                    CompanyId = item.CompID
                }).ToList());
            }
            return deactivatedKnowhowCustomers;
        }

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="deactivatedKnowhowCustomers">The deactivated knowhow customers.</param>
        /// <returns>
        /// Returns the report data.
        /// </returns>
        private byte[] GenerateReport(ICollection<DeactivatedKnowhowCustomer> deactivatedKnowhowCustomers)
        {
            byte[] reportData = null;
            using (var memoryStream = new MemoryStream())
            {
                var writer = new StreamWriter(memoryStream);
                if (deactivatedKnowhowCustomers.HasItem())
                {
                    writer.Write(TextResourceManager.GetResource(TextResourceKeys.DeactivatedKnowhowCompaniesCountText, UiCultureCode) + deactivatedKnowhowCustomers.Count.ToString(CultureInfo.InvariantCulture));
                    foreach (var deactivatedKnowhowCustomer in deactivatedKnowhowCustomers)
                    {
                        writer.Write(Environment.NewLine);
                        writer.Write(string.Format(CultureInfo.InvariantCulture, "{0}: {1}, ", TextResourceManager.GetResource(TextResourceKeys.Company, UiCultureCode), deactivatedKnowhowCustomer.CompanyName));
                        writer.Write(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResourceManager.GetResource(TextResourceKeys.CompanyIdText, UiCultureCode) , deactivatedKnowhowCustomer.CompanyId));
                    }
                    writer.Flush();
                    reportData = memoryStream.ToArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.DeactivateKnowhowService
                };
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(batchReportDetails);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(ex);
                }
            }
            return isFileUploaded;
        }

        #endregion
    }
}