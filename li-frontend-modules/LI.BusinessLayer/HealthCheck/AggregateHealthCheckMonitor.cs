using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Aggregate health check monitor class
    /// </summary>
    public class AggregateHealthCheckMonitor: BusinessBase, IHealthCheckMonitor
    {
        #region Member variables

        /// <summary>
        /// The components interface
        /// </summary>
        private readonly IHealthCheck[] _components;

        /// <summary>
        /// The build information parser interface
        /// </summary>
        private readonly IBuildInfoParser _buildInfoParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateHealthCheckMonitor"/> class.
        /// </summary>
        /// <param name="components">The components.</param>
        /// <param name="buildInfoParser">The build information parser.</param>
        public AggregateHealthCheckMonitor(IHealthCheck[] components, IBuildInfoParser buildInfoParser)
        {
            _components = components;
            _buildInfoParser = buildInfoParser;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Return health status model for business layer dependencies
        /// </returns>
        public HealthStatus CheckHealth()
        {
            var response = new HealthStatus {Components = new List<HealthInfo>(), Status = HealthCheckStatus.Ok};
            foreach (var component in _components.Select(item => item.CheckHealth()))
            {
                response.Components.Add(component);
                if (string.Equals(component.Name, Core.Common.Constants.HealthCheck.Database, StringComparison.Ordinal) && string.Equals(component.Status, HealthCheckStatus.Dead, StringComparison.Ordinal))
                {
                    response.Status = HealthCheckStatus.Dead;
                }
                else if (string.Equals(component.Status, HealthCheckStatus.Dead, StringComparison.Ordinal) && !string.Equals(response.Status, HealthCheckStatus.Dead, StringComparison.Ordinal))
                {
                    response.Status = HealthCheckStatus.Ill;
                }
            }
            response.BuildNumber =  _buildInfoParser.GetBuildNumber();
            response.MachineName = Environment.MachineName;
            return response;
        }

        #endregion
    }
}
