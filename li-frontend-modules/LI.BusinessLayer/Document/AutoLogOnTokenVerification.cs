using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Data.Repository.User;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Auto log on token verification class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAutoLogOnTokenVerification" />
    public class AutoLogOnTokenVerification : BusinessBase, IAutoLogOnTokenVerification
    {

        #region Member variables
        
        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLogOnTokenVerification" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>

        public AutoLogOnTokenVerification(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Verifies the specified automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns auto log on token verification response.
        /// </returns>
        public AutoLogOnResponse Verify(int userId)
        {
            var autoLogOnResponse = new AutoLogOnResponse();
            if (userId > 0)
            {
                autoLogOnResponse.EmailAddress = _appUserRepository.GetAutoLogOnUserEmail(userId)?.Email;
                autoLogOnResponse.Status = !string.IsNullOrWhiteSpace(autoLogOnResponse.EmailAddress) ? ResponseStatus.Success : ResponseStatus.Failure;
            }
            return autoLogOnResponse;
        } 

        #endregion
    }
}
