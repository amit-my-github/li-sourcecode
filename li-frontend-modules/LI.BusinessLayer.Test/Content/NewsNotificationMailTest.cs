using LI.BusinessLayer.Content;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// News notification mail test class.
    /// </summary>
    [TestClass]
    public class NewsNotificationMailTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsNotificationMail _target;

        /// <summary>
        /// The mock news repository
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock template
        /// </summary>
        private Mock<ITemplate> _mockTemplate;

        /// <summary>
        /// The mock news sent email report provider
        /// </summary>
        private Mock<IEmailStatusReportProvider> _mockNewsSentEmailReportProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock notification manager
        /// </summary>
        private Mock<INotificationManager> _mockNotificationManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _mockNewsRepository = new Mock<INewsRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockTemplate = new Mock<ITemplate>();
            _mockNewsSentEmailReportProvider = new Mock<IEmailStatusReportProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockNotificationManager = new Mock<INotificationManager>();
            _target = new NewsNotificationMail(SubSiteCode.DefaultSubSiteCode, _mockNewsRepository.Object, _mockSubSiteInformation.Object, _mockMailManager.Object, _mockTemplate.Object, _mockNewsSentEmailReportProvider.Object, _mockAppUserRepository.Object, _mockNotificationManager.Object)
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
        /// Scenario: Test method to sent notification mail for news.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmailTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockNewsSentEmailReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(NewsNotificationMailTestData.FileByte);
            _mockNotificationManager.Setup(x => x.AddNewsNotification(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.News);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockNotificationManager.Verify(x => x.AddNewsNotification(It.IsAny<List<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to sent notification mail for news with empty sub-site code.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmailEmptySubSiteCodeTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.EmptySiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockNewsSentEmailReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(NewsNotificationMailTestData.FileByte);
            _mockNotificationManager.Setup(x => x.AddNewsNotification(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.News);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockNotificationManager.Verify(x => x.AddNewsNotification(It.IsAny<List<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to sent notification mail for news with null sub-site.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmailNullSubSiteTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockNewsSentEmailReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(NewsNotificationMailTestData.FileByte);
            _mockNotificationManager.Setup(x => x.AddNewsNotification(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.NullSubSiteNews);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockNotificationManager.Verify(x => x.AddNewsNotification(It.IsAny<List<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to sent notification mail for news with null sub-site and empty sub-site code.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmailNullSubSiteEmptySubSiteCodeTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsNullSubSiteDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.EmptySiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockNewsSentEmailReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(NewsNotificationMailTestData.FileByte);
            _mockNotificationManager.Setup(x => x.AddNewsNotification(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.NullSubSiteNews);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockNotificationManager.Verify(x => x.AddNewsNotification(It.IsAny<List<int>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get internal news report data. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetReportInternalNewsDataTest()
        {
            //Act
            var po = new PrivateType(typeof(NewsNotificationMail));
            var actual = po.InvokeStatic("GetReportInternalNewsData", new object[] { NewsNotificationMailTestData.ReportInternalNewsData, NewsNotificationMailTestData.FailedRecipient }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to sent notification mail for news with empty news data set.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmptyDataTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsEmptyDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.News);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockNotificationManager.Verify(x=>x.AddNewsNotification(It.IsAny<List<int>>()),Times.Never);
        }

        /// <summary>
        /// Scenario: Test send mail with sub-site id value and email batch.
        /// Expectation: Result should not null and result should match with expected.
        /// </summary>
        [TestMethod]
        public void SendMailWithSubSiteIdValueAndEmailBatchTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SendMailWithSubSiteIdValue", new object[] { NewsNotificationMailTestData.News, NewsNotificationMailTestData.NewsEmailsDataSetForEmailBatch, NewsNotificationMailTestData.ReportInternalNewsData, new List<string>() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test send mail without sub-site id value and email batch.
        /// Expectation: Result should not null and result should match with expected.
        /// </summary>
        [TestMethod]
        public void SendMailWithoutSubSiteIdValueAndEmailBatchTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SendMailWithoutSubSiteIdValue", new object[] { NewsNotificationMailTestData.News, NewsNotificationMailTestData.NewsEmailsDataSetForEmailBatch, NewsNotificationMailTestData.ReportInternalNewsData, new List<string>() }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to sent notification mail for null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void SendNotificationEmailForNullRequestTest()
        {
            //Act
            var actualStatus = _target.SendNotificationEmail(null);

            //Assert
            Assert.AreEqual(false, actualStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: The test method is verifying exception handling case.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SendNotificationEmailExceptionHandlingTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetUserListForInternalNewsEmail(It.IsAny<News>(), It.IsAny<ICollection<string>>(), It.IsAny<ICollection<int>>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<long>>())).Returns(NewsNotificationMailTestData.NewsEmailsDataSet);
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(NewsNotificationMailTestData.SiteInformation);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockNewsSentEmailReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(NewsNotificationMailTestData.FileByte);
            _mockNotificationManager.Setup(x => x.AddNewsNotification(It.IsAny<List<int>>())).Throws(new Exception());

            //Act
            var actualStatus = _target.SendNotificationEmail(NewsNotificationMailTestData.News);

            //Assert
            Assert.AreEqual(true, actualStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockNotificationManager.Verify(x => x.AddNewsNotification(It.IsAny<List<int>>()), Times.Once);
        }

        #endregion
    }
}