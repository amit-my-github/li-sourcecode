using System.Collections.Generic;
using LI.Model.BusinessModel.Reports;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Department and function list provider interface.
    /// </summary>
    public interface IDepartmentAndFunctionAreaListProviderServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns the list of department data.
        /// </returns>
        ICollection<string> GetDepartmentData(DepartmentRequest departmentRequest);

        /// <summary>
        /// Gets the function data.
        /// </summary>
        /// <param name="functionRequest">The function request.</param>
        /// <returns>
        /// Returns the function data.
        /// </returns>
        ICollection<string> GetFunctionData(FunctionRequest functionRequest);
    }
}
