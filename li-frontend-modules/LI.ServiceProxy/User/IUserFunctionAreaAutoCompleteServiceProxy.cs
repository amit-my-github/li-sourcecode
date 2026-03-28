using System.Collections.Generic;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the user function area service proxy.
    /// </summary>
    public interface IUserFunctionAreaAutoCompleteServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user function data by companyid and prefix.
        /// </returns>
        List<string> GetFunction(int companyId, string prefix);

        #endregion
    }
}
