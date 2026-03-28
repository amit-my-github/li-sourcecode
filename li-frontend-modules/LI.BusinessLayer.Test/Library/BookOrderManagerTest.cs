using LI.BusinessLayer.Library;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Book order manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BookOrderManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookOrderManager _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockMailManager = new Mock<IMailManager>();
            _mockAccessRightsDetailRepository = new Mock<IAccessRightsDetailRepository>();
            _target = new BookOrderManager(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockMailManager.Object, _mockAccessRightsDetailRepository.Object)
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
        /// Scenario: Test "SendBookOrder" method to send book order.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Library.BookOrderRequest.set_Message(System.String)")]
        [TestMethod]
        public void SendBookOrderTest()
        {
            //Arrange
            var request = new BookOrderRequest
            {
                Title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11",
                BibisCode = "TS/24/2587",
                DocumentId = "10574106",
                UserName = "Test user",
                UserEmail = "test@li.comx",
                Department = "Technical",
                Message = "Test message",
                CompanyId = 1,
                CompanyName = "Test company"
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockAccessRightsDetailRepository.SetupSequence(x => x.GetContactEmailAddress(It.IsAny<int>())).Returns("admin@li.comx");
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //act
            _target.SendBookOrder(request);

            //Assert
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockAccessRightsDetailRepository.Verify(x => x.GetContactEmailAddress(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "SendBookOrder" method to send book order with null request.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void SendBookOrderWithNullRequestTest()
        {
            //act
            _target.SendBookOrder(null);

            //Assert
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockAccessRightsDetailRepository.Verify(x => x.GetContactEmailAddress(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "SendBookOrder" method to send book order with null document id.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Library.BookOrderRequest.set_Message(System.String)")]
        [TestMethod]
        public void SendBookOrderWithNullDocumentIdTest()
        {
            //Arrange
            var request = new BookOrderRequest
            {
                Title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11",
                BibisCode = "TS/24/2587",
                UserName = "Test user",
                UserEmail = "test@li.comx",
                Department = "Technical",
                Message = "Test message",
                CompanyId = 1,
                CompanyName = "Test company"
            };

            //act
            _target.SendBookOrder(request);

            //Assert
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockAccessRightsDetailRepository.Verify(x => x.GetContactEmailAddress(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "SendBookOrder" method to send book order without contact email.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Library.BookOrderRequest.set_Message(System.String)")]
        [TestMethod]
        public void SendBookOrderWithoutContactEmailTest()
        {
            //Arrange
            var request = new BookOrderRequest
            {
                Title = "Tijdschrift Recht en Arbeid TRA 2022, afl. 11",
                BibisCode = "TS/24/2587",
                DocumentId = "10574106",
                UserName = "Test user",
                UserEmail = "test@li.comx",
                Department = "Technical",
                Message = "Test message",
                CompanyId = 1,
                CompanyName = "Test company"
            };
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockAccessRightsDetailRepository.SetupSequence(x => x.GetContactEmailAddress(It.IsAny<int>())).Returns(string.Empty);

            //act
            _target.SendBookOrder(request);

            //Assert
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockAccessRightsDetailRepository.Verify(x => x.GetContactEmailAddress(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        #endregion

        #region Test Data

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
                var result = new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2008, 01, 01, 09, 25, 52), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.Authors, new[] {"Hendriks, A.C."}),
                                new DocumentField(SearchIndex.IssueYear, "2008")
                            }
                        }
                    }
                };
                return result;
            }
        }

        #endregion
    }
}
