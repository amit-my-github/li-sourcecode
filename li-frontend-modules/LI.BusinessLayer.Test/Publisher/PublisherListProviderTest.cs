using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher list provider test class
    /// </summary>
    [TestClass]
    public class PublisherListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherListProvider _target;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockPublisherRepository.SetupAllProperties();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new PublisherListProvider(SubSiteCode.LegalIntelligence, _mockPublisherRepository.Object, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: tests publisher list display.
        /// Expectation: returns publisher list.
        /// </summary>
        [TestMethod]
        public void GetPublisherListTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublishers()).Returns(PublisherData);

            //Act
            var actual = _target.GetPublishers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(Publishers.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetAllPublishers
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void GetAllPublisherTest()
        {
            //Arrange 
            _mockPublisherRepository.Setup(x => x.GetAllPublishers()).Returns(AllPublisherData);

            //Act
            var actual = _target.GetAllPublisher();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test to get publisher data when logged-in user identifier is invalid.
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void GetPublisherWithInvalidUserIdTest()
        {
            //Arrange
            const int loggedInUserId = 0;

            //Act
            var actual = _target.GetPublisher(loggedInUserId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test to get publisher data when logged-in user identifier is invalid.
        /// Expectation: Actual output should be same as expected
        /// </summary>
        [TestMethod]
        public void GetPublisherTest()
        {
            //Arrange
            const int loggedInUserId = 1;
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(new PublisherDTO { ID = 1, Name = "Kluwer" });

            //Act
            var actual = _target.GetPublisher(loggedInUserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.IsNull(actual.Status);
            Assert.AreEqual("Kluwer", actual.Name);
        }

        /// <summary>
        /// Scenario: Test get publisher data from solr.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublishersFromSolrTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(GetPublisher);

            //Act
            var actual = _target.GetPublishersFromSolr();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get sources data
        /// Expectation: Response will be null.
        /// </summary>
        [TestMethod]
        public void GetSourcesFromSolrEmptyTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetPublishersFromSolr();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        private static SolrResult GetPublisher => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    SearchIndex.Publisher,
                    new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("Kluwer", 3)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public static ICollection<PublisherDetail> Publishers
        {
            get
            {
                var publisherList = new List<PublisherDetail>();
                var publisherData = new PublisherDetail
                {
                    Id = 1,
                    Name = "Ars Aequi",
                };
                publisherList.Add(publisherData);
                var publisherData1 = new PublisherDetail
                {
                    Id = 2,
                    Name = "c",
                };
                publisherList.Add(publisherData1);
                return publisherList;
            }
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static List<Data.Entity.Publisher> PublisherData
        {
            get
            {
                return new List<Data.Entity.Publisher>
                {
                    new Data.Entity.Publisher {ID = 1 ,Name = "Ars Aequi"},
                    new Data.Entity.Publisher {ID = 2 ,Name = "Ars Aequis"},
                };
            }

        }

        /// <summary>
        /// Gets all publisher data.
        /// </summary>
        /// <value>
        /// All publisher data.
        /// </value>
        private static List<PublisherDTO> AllPublisherData
        {
            get
            {
                return new List<PublisherDTO>
                {
                    new PublisherDTO {ID = 1 ,Name = "Ars Aequi", Status = "Y" , ArchiveUploadDirectory = "D:\\Test"},
                    new PublisherDTO {ID = 2 ,Name = "BJU", Status = "N" , ArchiveUploadDirectory = "D:\\Test1"}
                };
            }
        }

        #endregion
    }
}
