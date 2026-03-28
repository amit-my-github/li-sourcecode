using System.Collections.Generic;
using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Department and function area list provider interface.
    /// </summary>
    public interface IDepartmentAndFunctionAreaListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns the departments.
        /// </returns>
        ICollection<string> GetDepartments(DepartmentRequest departmentRequest);

        /// <summary>
        /// Gets the function areas.
        /// </summary>
        /// <param name="functionRequest">The function request.</param>
        /// <returns>
        /// Returns the function areas.
        /// </returns>
        ICollection<string> GetFunctionAreas(FunctionRequest functionRequest);

        #endregion
    }
}
