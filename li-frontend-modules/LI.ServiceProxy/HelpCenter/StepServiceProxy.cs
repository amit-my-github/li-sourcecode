using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// step service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IStepServiceProxy" />
    public class StepServiceProxy : ServiceProxyBase, IStepServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="StepServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public StepServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/HelpCenter/Step";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified steps.
        /// </summary>
        /// <param name="steps">The steps.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Save(StepInformation steps)
        {
            return MakeRequest<string, StepInformation>("Save", ServiceRequestType.Post, steps);
        }

        /// <summary>
        /// Delete steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteStepImage(long stepId)
        {
            return MakeRequest<string, long>("DeleteStepImage", ServiceRequestType.Post, stepId);
        }

        /// <summary>
        /// Gets the step by identifier.
        /// </summary>
        /// <param name="stepId">The identifier.</param>
        /// <returns></returns>
        public StepInformation GetStepsById(long stepId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"stepId", stepId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<StepInformation>("GetStepsById", queryParam);
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns Step list response
        /// </returns>
        public StepResponse GetSteps(StepRequest stepListRequest)
        {
            return MakeRequest<StepResponse, StepRequest>("GetSteps", ServiceRequestType.Post, stepListRequest);
        }

        /// <summary>
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void Delete(long id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            GetRequest<object>("Delete", queryParam);
        }

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the step breadcrumb.
        /// </returns>
        public StepBreadcrumb GetStepBreadcrumb(long subtopicId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"subtopicId", subtopicId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<StepBreadcrumb>("GetStepBreadcrumb", queryParam);
        }

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        public string HelpCenterExport(HelpCenterExportRequest request)
        {
            return MakeRequest<string, HelpCenterExportRequest>("HelpCenterExport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the steps by subtopic identifier.
        /// </summary>
        /// <param name="stepRequest">The step request.</param>
        /// <returns>
        /// Returns Step response
        /// </returns>
        public StepResponse GetStepsBySubtopicId(StepRequest stepRequest)
        {
            return MakeRequest<StepResponse, StepRequest>("GetStepsBySubtopicId", ServiceRequestType.Post, stepRequest);
        }

        #endregion
    }
}
