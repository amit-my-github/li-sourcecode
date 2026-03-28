using LI.Core.Common.Constants;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Health;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.General;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Api service health check class
    /// </summary>
    public class ApiServiceHealthCheck : IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The health check service proxy
        /// </summary>
        private IHealthServiceProxy _healthCheckServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the health check service.
        /// </summary>
        /// <value>
        /// The health check service.
        /// </value>
        public IHealthServiceProxy HealthCheckService
        {
            get
            {
                return _healthCheckServiceProxy ?? (_healthCheckServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode.DefaultSubSiteCode).GetInstance<IHealthServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureCode.DutchNetherlands }));
            }
            set { _healthCheckServiceProxy = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health info model class with name and status for api service
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Call of this function never throw exception but it set status to dead.")]
        public HealthInfoViewModel CheckHealth(HttpContextBase httpContext)
        {
            var healthInfo = new HealthInfoViewModel { Name = LI.Core.Common.Constants.HealthCheck.ApiService };
            try
            {
                var apiStatusResponse = HealthCheckService.GetStatus();
                healthInfo.Status = string.Equals(apiStatusResponse.Status, HealthCheckStatus.Ok, StringComparison.OrdinalIgnoreCase) ? HealthCheckStatus.Ok : apiStatusResponse.Status;
                foreach (var component in apiStatusResponse.Components)
                {
                    var healthDetail = new HealthInfoViewModel
                    {
                        Name = component.Name,
                        Status = component.Status
                    };
                    healthInfo.Components.Add(healthDetail);
                }
                healthInfo.BuildNumber = apiStatusResponse.BuildNumber;
                healthInfo.MachineName = apiStatusResponse.MachineName;
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex, httpContext);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            return healthInfo;
        }

        #endregion
    }
}