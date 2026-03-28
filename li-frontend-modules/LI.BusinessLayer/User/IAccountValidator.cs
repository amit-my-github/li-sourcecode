using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the account validator.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAccountValidator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the account validation mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SendAccountValidationMail(AccountValidationMailRequest request);

        /// <summary>
        /// Sets as valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SetAsValidUser(int userId);

        #endregion
    }
}
