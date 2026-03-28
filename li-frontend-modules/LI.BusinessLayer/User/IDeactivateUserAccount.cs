using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the deactivate user account.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDeactivateUserAccount : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the deactivated user response.
        /// </summary>
        /// <returns>
        /// Returns Deactivated user response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DeactivatedUserResponse GetDeactivatedUserResponse();

        #endregion
    }
}
