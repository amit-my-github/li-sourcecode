using LI.BusinessLayer.Company;
using LI.Model.BusinessModel.Company;
using LI.StatisticsAggregator.Log;
using StructureMap;
using System;
using System.Globalization;

namespace LI.StatisticsAggregator
{
    /// <summary>
    /// Audit trail processor class
    /// </summary>
    public class AuditTrailProcessor : IAuditTrailProcessor
    {

        #region Member variables

        /// <summary>
        /// The log manager.
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The company statistics aggregator.
        /// </summary>
        private ICompanyStatisticsAggregator _companyStatisticsAggregator;

        #endregion

        #region Property

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the statistics aggregator.
        /// </summary>
        /// <value>
        /// The dossier.
        /// </value>
        public ICompanyStatisticsAggregator CompanyStatisticsAggregator
        {
            get { return _companyStatisticsAggregator ?? ObjectFactory.GetInstance<ICompanyStatisticsAggregator>(); }
            set { _companyStatisticsAggregator = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get the administrative audit trail report.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.StatisticsAggregator.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "CompanyID")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "MaximumUsers")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "TotalFreeUsers")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "TotalPaidUsers")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void Process()
        {
            try
            {
                var administrativeAuditTrailData = CompanyStatisticsAggregator.GetStatistics();
                if (administrativeAuditTrailData?.Count > 0)
                {
                    Logger.Info(new LogData { OtherDetails = @"CompanyStatisticsAggregator process started" });
                    foreach (var data in administrativeAuditTrailData)
                    {
                        if (CommandLineArgument.ProcessMode == ProcessModeType.Process)
                        {
                            var companyStatistics = new CompanyStatistic
                            {
                                CompanyId = data.CompanyId,
                                MaximumUsers = data.MaximumUsers,
                                Year = DateTime.Now.Year,
                                Month = DateTime.Now.Month,
                                TotalPaidUsers = data.TotalPaidUsers,
                                TotalFreeUsers = data.TotalFreeUsers
                            };
                            CompanyStatisticsAggregator.Save(companyStatistics);
                        }
                        Logger.Info(new LogData { Message = " [COMPANY ID]= " + data.CompanyId.ToString(CultureInfo.InvariantCulture) + ", [MAXIMUM USERS]= " + data.MaximumUsers.ToString(CultureInfo.InvariantCulture) + ", [TOTAL PAID USERS]= " + data.TotalPaidUsers.ToString(CultureInfo.InvariantCulture) + ", [TOTAL FREE USERS] = " + data.TotalFreeUsers.ToString(CultureInfo.InvariantCulture) });
                    }
                    Logger.Info(new LogData { OtherDetails = @"CompanyStatisticsAggregator process completed" });
                }
                else
                {
                    Console.WriteLine(@"There is no data for processing.");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        #endregion
    }
}
