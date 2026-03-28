using System;
using Newtonsoft.Json;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature reference response
    /// </summary>
    [Serializable]
    public class SpecialFeatureReferenceResponse
    {
        
        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [JsonProperty("count")]
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is precise.
        /// </summary>
        /// <value>
        ///   <c>true</c> if precise; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty("precise")]
        public bool Precise { get; set; }


        /// <summary>
        /// Gets or sets the field query.
        /// </summary>
        /// <value>
        /// The field query.
        /// </value>
        [JsonProperty("fq")]
        public string FilterQuery { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        [JsonProperty("type")]
        public string Name { get; set; }

        #endregion
        
    }
}
