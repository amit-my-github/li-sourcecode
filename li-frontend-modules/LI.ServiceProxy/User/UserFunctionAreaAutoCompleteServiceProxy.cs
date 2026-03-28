using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// User function area auto complete service proxy class
    /// </summary>
    public class UserFunctionAreaAutoCompleteServiceProxy : ServiceProxyBase, IUserFunctionAreaAutoCompleteServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFunctionAreaAutoCompleteServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserFunctionAreaAutoCompleteServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/UserFunctionAreaAutoComplete/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user function data.
        /// </summary>
        /// <param name="companyId">The comapny identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user function data by companyid and prefix.
        /// </returns>
        public List<string> GetFunction(int companyId, string prefix)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"prefix", !string.IsNullOrWhiteSpace(prefix) ? prefix.ToString(CultureInfo.InvariantCulture) : string.Empty }
                };
            return GetRequest<List<string>>("GetFunction", queryParam);
        }

        #endregion
    }
}
