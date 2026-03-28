using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the activate user account.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IActivateUserAccount : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the activate user accounts.
        /// </summary>
        /// <returns>
        /// Returns Activate user response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ActivateUserResponse GetActivateUserAccounts();

        #endregion
    }
}
