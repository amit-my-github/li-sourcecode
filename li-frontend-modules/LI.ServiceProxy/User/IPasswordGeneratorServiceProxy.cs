using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the password generator service proxy.
    /// </summary>
    public interface IPasswordGeneratorServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified password request.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <returns>Generate password, change it and return password response.</returns>
        PasswordResponse Generate(PasswordRequest passwordRequest);

        #endregion
    }
}
