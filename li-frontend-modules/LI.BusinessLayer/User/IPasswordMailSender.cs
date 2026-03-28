namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the send mail for new password.
    /// </summary>
    public interface IPasswordMailSender : IBusinessBase
    {
        /// <summary>
        /// Sends the specified password mail information.
        /// </summary>
        /// <param name="passwordMailInfo">The password mail information.</param>
        /// <returns>Returns true if mail is sent successfully, otherwise returns false.</returns>
        bool Send(PasswordMailInfo passwordMailInfo);
    }
}
