using Newtonsoft.Json;

namespace LI.BusinessLayer.Integrations.MicrosoftTeams
{
    /// <summary>
    /// Microsoft teams message class
    /// </summary>
    public class MicrosoftTeamsMessage
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [JsonProperty("text")]
        public string Message { get; set; }

        #endregion
    }
}
