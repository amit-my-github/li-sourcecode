using Newtonsoft.Json;
using System;

namespace LI.BusinessLayer.Document.Data
{

    /// <summary>
    /// Claim custom metadata
    /// </summary>
    [Serializable]
    public class CustomMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        [JsonProperty("Key")]
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [JsonProperty("Value")]
        public string Value { get; set; }

        #endregion
    }
}
