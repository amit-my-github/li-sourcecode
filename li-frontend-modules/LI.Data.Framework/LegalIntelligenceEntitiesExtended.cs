using LI.Configuration.ApplicationServer.Config;
using LI.Configuration.ApplicationServer.Constants;
using LI.Core.Common.Constants;

namespace LI.Data.Framework
{
    /// <summary>
    /// Legal intelligence entities extended class
    /// </summary>
    /// <seealso cref="LegalIntelligenceEntities" />
    public class LegalIntelligenceEntitiesExtended : LegalIntelligenceEntities
    {
        #region Member variables

        /// <summary>
        /// The connection string initialization status
        /// </summary>
        private static bool _isConnectionStringInitialized;

        /// <summary>
        /// The connection string
        /// </summary>
        private static string _connectionString;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LegalIntelligenceEntitiesExtended"/> class.
        /// </summary>
        public LegalIntelligenceEntitiesExtended()
            : base(GetConnectionString())
        {
            //To solve serialize and deserialize problem (Unable to find assembly 'EntityFrameworkDynamicProxies-LI.Data.Entity, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null'.)proxy creation must be disabled. see http://msdn.microsoft.com/en-us/library/dd456853.aspx
            Configuration.ProxyCreationEnabled = false;
            Database.CommandTimeout = 600;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetConnectionString()
        {
            if (_isConnectionStringInitialized) return _connectionString;
            IConfigManager manager = new ConfigManager();
            _connectionString = manager.GetKeyInternal<string>(ConfigurationData.ConfigFileName, ConfigKeys.EntityFrameworkDatabaseConnectionString, SubSiteCode.DefaultSubSiteCode);
            _isConnectionStringInitialized = true;
            return _connectionString;
        }

        #endregion
    }
}
