using LI.Core.Document;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Auto log on token verification interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAutoLogOnTokenVerification : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Verifies the specified automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns auto log on token verification response.
        /// </returns>
        AutoLogOnResponse Verify(int userId); 
        
        #endregion
    }
}
