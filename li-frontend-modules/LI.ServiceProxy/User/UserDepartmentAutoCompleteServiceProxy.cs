using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// User department auto complete service proxy class
    /// </summary>
    public class UserDepartmentAutoCompleteServiceProxy : ServiceProxyBase, IUserDepartmentAutoCompleteServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDepartmentAutoCompleteServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserDepartmentAutoCompleteServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/UserDepartmentAutoComplete/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user department data.
        /// </summary>
        /// <param name="companyId">The comapny identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user department data by companyid and prefix.
        /// </returns>
        public List<string> GetDepartment(int companyId, string prefix)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"prefix", !string.IsNullOrWhiteSpace(prefix) ? prefix.ToString(CultureInfo.InvariantCulture) : string.Empty }
                };
            return GetRequest<List<string>>("GetDepartment", queryParam);
        }

        #endregion
    }
}
