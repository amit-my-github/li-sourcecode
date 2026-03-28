namespace LI.BusinessLayer.Integrations.MicrosoftTeams
{
    /// <summary>
    /// Interface for the microsoft teams client.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IMicrosoftTeamsClient : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Posts the message.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool PostMessage(MicrosoftTeamsConfiguration configuration, MicrosoftTeamsMessage message);

        #endregion
    }
}
