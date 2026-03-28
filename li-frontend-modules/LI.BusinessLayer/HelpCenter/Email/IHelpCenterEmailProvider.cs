using System.Data;

namespace LI.BusinessLayer.HelpCenter.Email
{
    /// <summary>
    /// Interface for help center email provider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IHelpCenterEmailProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the email.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        bool SendEmail(DataSet helpCenterDetails, int userId);

        #endregion
    }
}
