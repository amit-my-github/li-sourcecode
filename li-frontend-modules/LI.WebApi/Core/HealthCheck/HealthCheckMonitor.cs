using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Health check monitor class
    /// </summary>
    /// <seealso cref="IHealthCheckMonitor" />
    public class HealthCheckMonitor : IHealthCheckMonitor
    {
        #region Member variables

        /// <summary>
        /// The components
        /// </summary>
        private readonly IHealthCheck[] _components;

        /// <summary>
        /// The build information parser interface
        /// </summary>
        private readonly IBuildInfoParser _buildInfoParser;

        #endregion

        #region Methods

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthCheckMonitor"/> class.
        /// </summary>
        /// <param name="components">The components.</param>
        /// <param name="buildInfoParser">The build information parser.</param>
        public HealthCheckMonitor(IHealthCheck[] components, IBuildInfoParser buildInfoParser)
        {
            _components = components;
            _buildInfoParser = buildInfoParser;
        }

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="owinContext">The owin context.</param>
        /// <returns>
        /// Return health status response
        /// </returns>
        public HealthStatusResponse CheckHealth(OwinContext owinContext)
        {
            var response = new HealthStatusResponse { Status = HealthCheckStatus.Ok };
            response.Components.AddRange(new List<HealthInformation>());
            foreach (var component in _components.Select(item => item.CheckHealth(owinContext)))
            {
                response.Components.Add(component);
                if (string.Equals(component.Name, LI.Core.Common.Constants.HealthCheck.ApiService, StringComparison.Ordinal) && string.Equals(component.Status, HealthCheckStatus.Dead, StringComparison.Ordinal))
                {
                    response.Status = HealthCheckStatus.Dead;
                }
                else if ((string.Equals(component.Status, HealthCheckStatus.Dead, StringComparison.Ordinal) || string.Equals(component.Status, HealthCheckStatus.Ill, StringComparison.Ordinal)) && !string.Equals(response.Status, HealthCheckStatus.Dead, StringComparison.Ordinal))
                {
                    response.Status = HealthCheckStatus.Ill;
                }
            }
            response.BuildNumber = _buildInfoParser.GetBuildNumber();
            response.MachineName = Environment.MachineName;
            return response;
        }

        #endregion
    }
}