using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the password generator.
    /// </summary>
    public interface IPasswordGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified password request.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <returns>Generate password, change it and return password response.</returns>
        PasswordResponse Generate(PasswordRequest passwordRequest);

        /// <summary>
        /// Sso user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        void SsoUserPasswordGeneration(int userId, string password);

        #endregion

    }
}
