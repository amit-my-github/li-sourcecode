namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature lookup content class
    /// </summary>
    public class SpecialFeatureLookupContent
    {
        #region Properties

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        [Newtonsoft.Json.JsonProperty("field")]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [Newtonsoft.Json.JsonProperty("value")]
        public string Value { get; set; }

        #endregion
    }
}
