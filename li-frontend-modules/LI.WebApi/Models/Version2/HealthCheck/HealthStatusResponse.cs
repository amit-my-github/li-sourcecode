using System.Collections.Generic;

namespace LI.WebApi.Models.Version2.HealthCheck
{
    /// <summary>
    /// Health status response class
    /// </summary>
    public class HealthStatusResponse
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthStatusResponse"/> class.
        /// </summary>
        public HealthStatusResponse()
        {
            Components = new List<HealthInformation>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the components.
        /// </summary>
        /// <value>
        /// The components.
        /// </value>
        public ICollection<HealthInformation> Components { get; private set; }

        /// <summary>
        /// Gets or sets the build number.
        /// </summary>
        /// <value>
        /// The build number.
        /// </value>
        public string BuildNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the machine.
        /// </summary>
        /// <value>
        /// The name of the machine.
        /// </value>
        public string MachineName { get; set; }

        #endregion
    }
}