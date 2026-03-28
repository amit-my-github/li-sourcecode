using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Department and function area list provider class.
    /// </summary>
    public class DepartmentAndFunctionAreaListProviderController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDepartmentData(DepartmentRequest departmentRequest)
        {

            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (departmentRequest != null)
                {
                    var departmentAndFunctionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDepartmentAndFunctionAreaListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = departmentAndFunctionProvider.GetDepartments(departmentRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(departmentRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the function data.
        /// </summary>
        /// <param name="functionRequest">The function request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetFunctionData(FunctionRequest functionRequest)
        {

            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (functionRequest != null)
                {
                    var departmentAndFunctionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDepartmentAndFunctionAreaListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = departmentAndFunctionProvider.GetFunctionAreas(functionRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(functionRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
