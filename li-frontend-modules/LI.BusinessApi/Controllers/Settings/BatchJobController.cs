using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Settings;
using LI.Model.BusinessModel.Settings;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Settings
{
    /// <summary>
    /// Batch job controller class
    /// </summary>
    public class BatchJobController : BaseApiController
    {
        /// <summary>
        /// Gets the job data.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetBatchJobs()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var batchJobSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = batchJobSetting.GetBatchJobs();
                return response != null ? (IHttpActionResult) Ok(response) : NotFound();
            }

            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="batchJobStatus">The batch job status.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ChangeStatus(BatchJobStatusUpdateRequest batchJobStatus)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (batchJobStatus?.Id > 0)
                {
                    var batchJobManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var lastUpdatedOn = batchJobManagement.ChangeStatus(batchJobStatus);
                    return Ok(lastUpdatedOn);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(batchJobStatus.Id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetBatchJobRunDetails(long batchJobId, int startOffset)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (batchJobId > 0)
                {
                    var batchJobManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = batchJobManager.GetBatchJobRunDetails(batchJobId, startOffset);
                    return response != null ? (IHttpActionResult) Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(batchJobId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetBatchJobDetails(long batchJobId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var batchJobSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = batchJobSetting.GetBatchJobDetails(batchJobId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the public source mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveBatchJobDetails(BatchJobData requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var batchJobManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = batchJobManagement.SaveBatchJobDetails(requestData);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the batch job code.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetBatchJobCode(long batchJobId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (batchJobId > 0)
                {
                    var batchJobProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = batchJobProvider.GetBatchJobCode(batchJobId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(batchJobId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
