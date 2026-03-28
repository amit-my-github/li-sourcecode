using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Health info class
    /// </summary>
    [DataContract]
    public class HealthInfo
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember(Order = 1, EmitDefaultValue = false)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember(Order = 2, EmitDefaultValue = false)]
        public string Status { get; set; }

        #endregion
    }
}
