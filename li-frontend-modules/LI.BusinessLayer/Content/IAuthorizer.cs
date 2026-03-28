namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the authorization.
    /// </summary>
    public interface IAuthorizer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether is authorized to access news the specified news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true if having access else false.</returns>
        bool IsAuthorizedToAccessNews(int? newsId, int loggedInUserId, int? companyId);

        #endregion
    }
}
