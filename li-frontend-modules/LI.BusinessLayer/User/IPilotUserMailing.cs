using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the pilot user mailing.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPilotUserMailing : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the pilot user mailing response.
        /// </summary>
        /// <returns>
        /// Returns Pilot user mailing response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        PilotUserMailingResponse GetPilotUserMailingResponse();

        #endregion
    }
}
