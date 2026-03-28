namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for generate password link verification
    /// </summary>
    public interface IGeneratePasswordLinkVerification : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Verifies the generate password link.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns true if link is valid otherwise false
        /// </returns>
        bool Verify(int userId, string token); 

        #endregion
    }
}