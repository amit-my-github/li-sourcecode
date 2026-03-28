using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Department and function area list provider class.
    /// </summary>
    public class DepartmentAndFunctionAreaListProviderServiceProxy : ServiceProxyBase, IDepartmentAndFunctionAreaListProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultCriteriaProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DepartmentAndFunctionAreaListProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/DepartmentAndFunctionAreaListProvider/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns the list of department data.
        /// </returns>
        public ICollection<string> GetDepartmentData(DepartmentRequest departmentRequest)
        {
            return MakeRequest<ICollection<string>, DepartmentRequest>("GetDepartmentData", ServiceRequestType.Post, departmentRequest);
        }

        /// <summary>
        /// Gets the function data.
        /// </summary>
        /// <param name="functionRequest">The function request.</param>
        /// <returns>
        /// Returns the function data.
        /// </returns>
        public ICollection<string> GetFunctionData(FunctionRequest functionRequest)
        {
            return MakeRequest<ICollection<string>, FunctionRequest>("GetFunctionData", ServiceRequestType.Post, functionRequest);
        }

        #endregion
    }
}
