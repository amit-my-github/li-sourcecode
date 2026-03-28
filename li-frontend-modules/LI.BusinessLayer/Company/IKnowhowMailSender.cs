using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the knowhow mail sender.
    /// </summary>
    public interface IKnowhowMailSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the knowhow mail.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SendKnowhowMail(KnowhowMailDetails mailDetails);

        /// <summary>
        /// Registrations the code available limit mail.
        /// </summary>
        void RegistrationCodeAvailableLimitMail();

        #endregion
    }
}