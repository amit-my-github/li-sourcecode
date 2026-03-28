using System.Collections.Generic;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the user department service proxy.
    /// </summary>
    public interface IUserDepartmentAutoCompleteServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user department data by companyid and prefix.
        /// </returns>
        List<string> GetDepartment(int companyId, string prefix);

        #endregion
    }
}
