using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Password generator service proxy class
    /// </summary>
    public class PasswordGeneratorServiceProxy : ServiceProxyBase, IPasswordGeneratorServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordGeneratorServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PasswordGeneratorServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/PasswordGenerator/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified password request.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <returns>
        /// Generate password, change it and return password response.
        /// </returns>
        public PasswordResponse Generate(PasswordRequest passwordRequest)
        {
            return MakeRequest<PasswordResponse, PasswordRequest>("Generate", ServiceRequestType.Post, passwordRequest);
        }

        #endregion
    }
}
