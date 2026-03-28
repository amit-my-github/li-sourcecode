using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.HealthCheck;
using System;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Database health check class
    /// </summary>
    public class DatabaseHealthCheck : BusinessBase, IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseHealthCheck"/> class.
        /// </summary>
        /// <param name="companyRepository">The company repository.</param>
        public DatabaseHealthCheck(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health info model for database dependency
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public HealthInfo CheckHealth()
        {
            var healthInfo = new HealthInfo { Name = Core.Common.Constants.HealthCheck.Database };
            try
            {
                _companyRepository.CheckHealth();
                healthInfo.Status = HealthCheckStatus.Ok;
            }
            catch (Exception ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                healthInfo.Status = HealthCheckStatus.Dead;
            }

            return healthInfo;
        }

        #endregion
    }
}
