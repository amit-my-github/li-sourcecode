using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using StructureMap;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Batch job controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class BatchJobController : BaseController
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
            get { return _batchJobService ?? (_batchJobService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBatchJobServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _batchJobService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for batch job setting page.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the job data.
        /// </summary>
        /// <returns>
        /// Returns the list of job
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        public JsonResult GetBatchJobs()
        {
            var response = BatchJobService.GetBatchJobs();
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8,JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="status">if set to <c>true</c> when status is on.</param>
        /// <param name="id">The identifier.</param>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult ChangeStatus(bool status, long id)
        {
            var batchJobChangeStatusResponse = new BatchJobChangeStatusResponseViewModel { Status = false};
            if (id > 0)
            {
                var userId = SessionManager.UserId ?? 0;
                var lastUpdatedOn = BatchJobService.ChangeStatus(new BatchJobStatusUpdateRequest {Id = id, Status = status, UserId = userId});
                batchJobChangeStatusResponse.Status = lastUpdatedOn != null;
                batchJobChangeStatusResponse.LastUpdatedOn = lastUpdatedOn;
            }
            return Json(batchJobChangeStatusResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion
    }
}