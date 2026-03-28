using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Metadata uploader test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class MetadataUploaderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMetadataUploader _target;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock SFTP uploader
        /// </summary>
        private Mock<ISftpUploader> _mockSftpUploader;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes
        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockSftpUploader = new Mock<ISftpUploader>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _target = new MetadataUploader(SubSiteCode.LegalIntelligence, _mockBatchJobProvider.Object, _mockSolrSearcher.Object, _mockPublisherRepository.Object, _mockDirectoryWrapper.Object, _mockFileWrapper.Object, _mockSftpUploader.Object, _mockBatchJobManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to test Upload method when no data is there.
        /// Expectation: Response status should be no data found.
        /// </summary>
        [TestMethod]
        public void UploadWhenNoDataFoundTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(Publishers);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(EmptySolrResult).Returns(EmptySolrResult);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.Upload();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test Upload method when no publisher is found.
        /// Expectation: Response should be publisher not found.
        /// </summary>
        [TestMethod]
        public void UploadWhenNoPublisherFoundTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>());
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.Upload();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.PublisherNotFound, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Upload method.
        /// Expectation: Response should be Success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UploadTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(Publishers);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AcademicBookCount).Returns(SolrResult);
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);
            _mockSftpUploader.Setup(x => x.Upload(It.IsAny<string>())).Verifiable();
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns("D:\\Temp\\AcademicBookshop");
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.Upload();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDirectoryWrapper.Verify(x => x.Exists(It.IsAny<string>()), Times.Once);
            _mockDirectoryWrapper.Verify(x => x.CreateDirectory(It.IsAny<string>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.Is<QueryBuilder>(y => y.Rows == 0)), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.Is<QueryBuilder>(y => y.Rows == AcademicBookCount.NumberFound)), Times.Once);
            _mockFileWrapper.Verify(x => x.WriteAllText(It.IsAny<string>(), It.IsAny<string>(), Encoding.UTF8), Times.Once);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Upload method when file path is empty.
        /// Expectation: Response should be Success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UploadWhenFilePathEmptyTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(Publishers);
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult).Returns(SolrResult);
            _mockDirectoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);
            _mockSftpUploader.Setup(x => x.Upload(It.IsAny<string>())).Verifiable();
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.TempDirectoryBasePath, It.IsAny<string>(), It.IsAny<string>())).Returns(string.Empty);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.Upload();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDirectoryWrapper.Verify(x => x.Exists(It.IsAny<string>()), Times.Never);
            _mockDirectoryWrapper.Verify(x => x.CreateDirectory(It.IsAny<string>()), Times.Never);
            _mockFileWrapper.Verify(x => x.WriteAllText(It.IsAny<string>(), It.IsAny<string>(), Encoding.UTF8), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Determines whether batch job service to upload academic bookshop metadata is active.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IsBatchJobInactiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Upload();

            //Assert
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        private static ICollection<string> Publishers => new List<string> { "Wolters Kluwer", "Ars Aequi" };

        /// <summary>
        /// Gets the empty solr result.
        /// </summary>
        /// <value>
        /// The empty solr result.
        /// </value>
        private static SolrResult EmptySolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 0
                };
            }
        }

        /// <summary>
        /// Gets the academic book count.
        /// </summary>
        /// <value>
        /// The academic book count.
        /// </value>
        private static SolrResult AcademicBookCount
        {
            get
            {
                return new SolrResult { NumberFound = 2 };
            }
        }

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                                new DocumentField(SearchIndex.PrimaryTitle, "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"),
                                new DocumentField(SearchIndex.BookPrice, 1f),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                                new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568")

                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                new DocumentField(SearchIndex.PrimaryTitle, "Belastingwetten - pocketeditie 2018 - druk: 1"),
                                new DocumentField(SearchIndex.BookPrice, 1f),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                                new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150995")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}