using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{

    /// <summary>
    /// Content Api Access Rights Provider Test Class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ContentApiAccessRightsProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentApiAccessRightsProvider _target;

        /// <summary>
        /// The mock content API whitelisted ip address repository
        /// </summary>
        private Mock<IContentApiWhitelistedIpAddressRepository> _mockContentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The mock content API publisher access repository
        /// </summary>
        private Mock<IContentApiPublisherAccessRepository> _mockContentApiPublisherAccessRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;


        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockContentApiPublisherAccessRepository = new Mock<IContentApiPublisherAccessRepository>();
            _mockContentApiWhitelistedIpAddressRepository = new Mock<IContentApiWhitelistedIpAddressRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            InitializeTest();
            _target = new ContentApiAccessRightsProvider(SubSiteCode.LegalIntelligence, _mockContentApiWhitelistedIpAddressRepository.Object, _mockContentApiPublisherAccessRepository.Object, _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: The test method is verifying retrieval of content api publishers access.  
        /// Expectation: Expected result should contain access of publishers name. 
        /// </summary>
        [TestMethod]
        public void GetPublishersTest()
        {
            //Arrange 
            var companyId = 1;
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublishers(It.IsAny<int>())).Returns(new List<string>
            {
                "Publisher-1", "Publisher-2"
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Publishers);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("x-1,x-2");

            //Act
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual(true, actual.ElementAt(0).HasAccess);
            Assert.AreEqual("Publisher-1", actual.ElementAt(0).Publisher);
            Assert.AreEqual(true, actual.ElementAt(1).HasAccess);
            Assert.AreEqual("Publisher-2", actual.ElementAt(1).Publisher);
            Assert.AreEqual(false, actual.ElementAt(2).HasAccess);
            Assert.AreEqual("Publisher-3", actual.ElementAt(2).Publisher);
        }

        /// <summary>
        /// Scenario: The test method is verifying retrieval of content api publishers access.  
        /// Expectation: Expected result should contain access of publishers name. 
        /// </summary>
        [TestMethod]
        public void GetExcludedPublishersAccessTest()
        {
            //Arrange 
            var companyId = 1;
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublishers(It.IsAny<int>())).Returns(new List<string>
            {
                "Publisher-1", "Publisher-2","Publisher-5"
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Publishers);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("x-1,x-2");

            //Act
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(true, actual.ElementAt(0).HasAccess);
            Assert.AreEqual("Publisher-1", actual.ElementAt(0).Publisher);
            Assert.AreEqual(true, actual.ElementAt(1).HasAccess);
            Assert.AreEqual("Publisher-2", actual.ElementAt(1).Publisher);
            Assert.AreEqual(false, actual.ElementAt(2).HasAccess);
            Assert.AreEqual("Publisher-3", actual.ElementAt(2).Publisher);
            Assert.AreEqual(false, actual.ElementAt(3).HasAccess);
            Assert.AreEqual(true, actual.ElementAt(3).IsAccessExcluded);
            Assert.AreEqual("Publisher-5", actual.ElementAt(3).Publisher);
        }

        /// <summary>
        /// Scenario: The test method is verifying retrieval of content api ip-address access.   
        /// Expectation: Expected result should contain access of ip-address.
        /// </summary>
        [TestMethod]
        public void GetIpAddressTest()
        {
            //Arrange 
            var companyId = 1;
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.GetIpAddress(It.IsAny<int>())).Returns(new List<string> { "192.168.10.0", "192.168.10.1" });

            //Act
            var actual = _target.GetIpAddress(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(2, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static SolrResult Publishers
        {
            get
            {
                return new SolrResult
                {
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                        {
                            SearchIndex.Publisher,
                            new List<KeyValuePair<string, int>>
                            {
                                new KeyValuePair<string, int>("Publisher-1", 1),
                                new KeyValuePair<string, int>("Publisher-2", 1),
                                new KeyValuePair<string, int>("Publisher-3", 1)
                            }
                        }

                    }
                };
            }
        }

        #endregion
    }
}
