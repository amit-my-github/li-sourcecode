using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.HelpCenter
{
    /// <summary>
    /// Step controller class
    /// </summary>
    public class StepController : BaseApiController
    {
        #region Methods
        /// <summary>
        /// Saves the specified steps.
        /// </summary>
        /// <param name="steps">The steps.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(StepInformation steps)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (steps == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(steps)));
                }
                var stepsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = stepsManagement.Save(steps);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Delete steps image.
        /// </summary>
        /// <param name="stepId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteStepImage([FromBody] long stepId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (stepId > 0)
                {
                    var companyManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = companyManagement.DeleteStepImage(stepId);
                    return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(stepId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the steps by identifier.
        /// </summary>
        /// <param name="stepId">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetStepsById(int stepId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (stepId > 0)
                {
                    var stepsManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = stepsManagement.GetStepById(stepId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(stepId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetSteps(StepRequest stepListRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (stepListRequest != null)
                {
                    if (stepListRequest.SubtopicId > 0)
                    {
                        var stepListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var response = stepListProvider.GetSteps(stepListRequest);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(stepListRequest.SubtopicId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(stepListRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes step by identifier
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Delete(long id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var stepManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    stepManagement.Delete(id);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetStepBreadcrumb(long subtopicId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (subtopicId > 0)
                {
                    var stepListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = stepListProvider.GetStepBreadcrumb(subtopicId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(subtopicId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult HelpCenterExport(HelpCenterExportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var stepManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = stepManagement.HelpCenterExport(request);
                    return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the steps by subtopic identifier.
        /// </summary>
        /// <param name="stepRequest">The step request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetStepsBySubtopicId(StepRequest stepRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (stepRequest != null)
                {
                    if (stepRequest.SubtopicId > 0)
                    {
                        var stepListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IStepProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var response = stepListProvider.GetStepsBySubtopicId(stepRequest);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(stepRequest.SubtopicId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(stepRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
