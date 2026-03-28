namespace LI.Core.Security
{
    /// <summary>
    /// Interface for the i impersonate.
    /// </summary>
    public interface IImpersonate
    {
        #region Methods

        /// <summary>
        /// Impersonates the valid user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="password">The password.</param>
        /// <returns>
        /// Returns true if valid user for impersonate else false
        /// </returns>
        bool ImpersonateValidUser(string userName, string domain, string password);

        /// <summary>
        /// Reverts impersonation
        /// </summary>
        /// <remarks></remarks>
        void UndoImpersonation();

        #endregion
    }
}
