using LI.BusinessLayer.Search.Configuration;
using LI.Core.Caching.CustomCache;
using LI.Data.Repository.Company;
using LI.SolrClient;
using Moq;

namespace LI.BusinessLayer.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the mock application configuration manager.
        /// </summary>
        /// <value>
        /// The mock application configuration manager.
        /// </value>
        protected Mock<LI.Configuration.ApplicationServer.Config.IConfigManager> MockApplicationConfigurationManager { get; set; }

        
        /// <summary>
        /// Gets or sets the mock search configuration manager.
        /// </summary>
        /// <value>
        /// The mock search configuration manager.
        /// </value>
        protected Mock<ISearchParameterProvider> MockSearchConfigurationManager { get; set; }

        /// <summary>
        /// Gets or sets the mock custom cache client.
        /// </summary>
        /// <value>
        /// The mock custom cache client.
        /// </value>
        protected Mock<ICustomCacheClient> MockCustomCacheClient { get; set; }
        
        /// <summary>
        /// Gets or sets the mock solr searcher.
        /// </summary>
        /// <value>
        /// The mock solr searcher.
        /// </value>
        protected Mock<ISolrSearcher> MockSolrSearcher { get; set; }

        /// <summary>
        /// Gets or sets the mock company repository.
        /// </summary>
        /// <value>
        /// The mock company repository.
        /// </value>
        protected Mock<ICompanyRepository> MockCompanyRepository { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the test.
        /// </summary>
        protected void InitializeTest()
        {
            InitializeMock();
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void CleanupTest()
        {

        }

        /// <summary>
        /// Initializes the mock.
        /// </summary>
        private void InitializeMock()
        {
            MockApplicationConfigurationManager = Configuration.ApplicationConfiguration.GetMock();
            MockSearchConfigurationManager = Configuration.SearchConfiguration.GetMock();
            MockCustomCacheClient = new Mock<ICustomCacheClient>();
            MockSolrSearcher = new Mock<ISolrSearcher>();
            MockCompanyRepository = new Mock<ICompanyRepository>();
        }

        #endregion
    }
}