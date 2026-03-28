using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Health status class
    /// </summary>
    [DataContract]
    public class HealthStatus
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthStatus"/> class.
        /// </summary>
        public HealthStatus()
        {
            Components = new List<HealthInfo>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember(Order = 1, EmitDefaultValue = false)]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the components.
        /// </summary>
        /// <value>
        /// The components.
        /// </value>
        [DataMember(Order = 2, EmitDefaultValue = false)]
        public ICollection<HealthInfo> Components { get; private set; }

        /// <summary>
        /// Gets or sets the build number.
        /// </summary>
        /// <value>
        /// The build number.
        /// </value>
        [DataMember(Order = 3, EmitDefaultValue = false)]
        public string BuildNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the machine.
        /// </summary>
        /// <value>
        /// The name of the machine.
        /// </value>
        [DataMember(Order = 4, EmitDefaultValue = false)]
        public string MachineName { get; set; }

        #endregion
    }
}
