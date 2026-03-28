using LI.Data.Repository.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User function area autocomplate class
    /// </summary>
    public class UserFunctionAreaAutoComplete : BusinessBase, IUserFunctionAreaAutoComplete
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFunctionAreaAutoComplete"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public UserFunctionAreaAutoComplete(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// The funtion area data.
        /// </returns>
        public ICollection<string> GetFunction(int companyId, string prefix)
        {
            return _appUserRepository.GetFunction(companyId, prefix);
        }

        #endregion
    }
}
