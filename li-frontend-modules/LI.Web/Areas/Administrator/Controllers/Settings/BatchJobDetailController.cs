using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Batch job detail controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class BatchJobDetailController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The batch job service
        /// </summary>
        private IBatchJobServiceProxy _batchJobService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the batch job service.
        /// </summary>
        /// <value>
        /// The batch job service.
        /// </value>
        public IBatchJobServiceProxy BatchJobService
        {
            get { return _batchJobService ?? (_batchJobService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _batchJobService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for batch job detail page for the specified identifier.GetBatchJobCodes
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the view of batch job run history.
        /// </returns>
        public ActionResult Index(int id)
        {
            var batchJobDetailViewModel = new BatchJobDetailViewModel();
            if (id > 0)
            {
                batchJobDetailViewModel.BatchJobId = id;
                var batchJobList = GetConfigEnabledBatchJobCodes();
                var batchJobCode = BatchJobService.GetBatchJobCode(id);
                if (!string.IsNullOrWhiteSpace(batchJobCode))
                {
                    batchJobDetailViewModel.IsShowConfigTab = batchJobList.Contains(batchJobCode);
                }
            }
            return View(batchJobDetailViewModel);
        }

        /// <summary>
        /// Default action method for fetching batch job run history details for the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns the view of batch job run history.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int id, int? startOffset)
        {
            var response = new BatchJobRunHistoryResponse();
            if (id > 0)
            {
                response = BatchJobService.GetBatchJobRunDetails(id, startOffset ?? 0);
                response.BatchJobCode = response.BatchJobCode.Replace("_", " ");
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the batch job configuration details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the batch job configuration details.
        /// </returns>
        public ActionResult GetBatchJobConfigurationDetails(int id)
        {
            var viewModel = new BatchJobDetailViewModel();
            if (id > 0)
            {
                var batchJobDetails = BatchJobService.GetBatchJobDetails(id);
                if (batchJobDetails != null)
                {
                    viewModel = Mapper.Map<BatchJobData, BatchJobDetailViewModel>(batchJobDetails);
                    var batchJobList = GetConfigEnabledBatchJobCodes();
                    viewModel.IsShowConfigTab = batchJobList.Contains(batchJobDetails.JobCode);
                    if (!viewModel.IsShowConfigTab)
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
            }
            return View("Configuration", viewModel);
        }

        /// <summary>
        /// Saves the batch job configuration details.
        /// </summary>
        /// <param name="batchJobDetailViewModel">The batch job detail view model.</param>
        /// <returns>
        /// Returns the response status.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveBatchJobConfigurationDetails(BatchJobDetailViewModel batchJobDetailViewModel)
        {
            if (batchJobDetailViewModel != null)
            {
                var batchJobData = Mapper.Map<BatchJobDetailViewModel, BatchJobData>(batchJobDetailViewModel);
                var status = BatchJobService.SaveBatchJobDetails(batchJobData);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    batchJobDetailViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.BatchJobConfigurationSuccessMessage, MessageType = MessageType.Success };
                }
                else
                {
                    batchJobDetailViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.NoAccess, MessageType = MessageType.Error };
                    return Json(LightBoxResult.GetResult(false, false, false, batchJobDetailViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(true, false, false, batchJobDetailViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the batch job codes.
        /// </summary>
        /// <returns>Returns the batch job codes.</returns>
        private static ICollection<string> GetConfigEnabledBatchJobCodes()
        {            
            return new List<string> { BatchJobCodes.InternalAcademicBookPurchasedReportService, BatchJobCodes.CustomerExpiryReportService, BatchJobCodes.PilotCustomerExpiryReportService, BatchJobCodes.LibraryBookMismatchDataProviderService,BatchJobCodes.PublisherContractService, BatchJobCodes.PilotUserMailingService, BatchJobCodes.SourceAccessRightsChangeReportService, BatchJobCodes.KluwerAccessRightsDeviationReportService, BatchJobCodes.SduPublicationTitlesInformationReportService, BatchJobCodes.BookContract, BatchJobCodes.GDPRDataCleanupService };
        }

        #endregion
    }
}