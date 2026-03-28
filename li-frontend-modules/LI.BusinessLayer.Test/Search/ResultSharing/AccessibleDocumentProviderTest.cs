using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.ResultSharing
{
    /// <summary>
    /// Accessible document provider test class
    /// </summary>
    [TestClass]
    public class AccessibleDocumentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessibleDocumentProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockAccessCodeFilterProvider.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _target = new AccessibleDocumentProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test get accessible documents for specific user.
        /// Expectation: The result should be list of documentIds.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdsTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentIds);

            //Act
            var actual = _target.GetDocumentIds(new List<string> { "1", "2", "3" }, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get accessible documents for specific user returns null.
        /// Expectation: The result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdsReturnsNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult {NumberFound = 0});

            //Act
            var actual = _target.GetDocumentIds(new List<string> { "1", "2", "3" }, 1);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get accessible documents for specific user with documentids null.
        /// Expectation: The result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdsWithDocumentIdsNullTest()
        {
            //Act
            var actual = _target.GetDocumentIds(null, 1);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get accessible documents for specific user with userId zero.
        /// Expectation: The result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdsWithUserIdZeroTest()
        {
            //Act
            var actual = _target.GetDocumentIds(null, 0);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static AppUserDTO UserData
        {
            get
            {
                return new AppUserDTO { UserID = 1, FullName = "Test", Email = "test@user.comx", CompanyName = "test", CompID = 1 };
            }
        }
        
        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public static SolrResult DocumentIds
        {
            get 
            {
                return new SolrResult
                    {
                        NumberFound = 3,
                        Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "1")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "2")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "3")
                                        }
                                }
                        }
                    }; 
            }
        }

        #endregion
    }
}