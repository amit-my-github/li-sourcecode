using LI.Core.Common.Constants;
using LI.Web.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Health check monitor class
    /// </summary>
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
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health status model
        /// </returns>
        public HealthStatusViewModel CheckHealth(HttpContextBase httpContext)
        {
            var response = new HealthStatusViewModel { Components = new List<HealthInfoViewModel>(), Status = HealthCheckStatus.Ok };
            foreach (var component in _components.Select(item => item.CheckHealth(httpContext)))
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