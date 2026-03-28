using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publication titles report sender test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PublicationTitlesReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublicationTitlesReportSender _target;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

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

            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _target = new PublicationTitlesReportSender(SubSiteCode.LegalIntelligence, _mockPublicationTitlesRepository.Object, _mockMailManager.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object, _mockBatchJobRepository.Object)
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
        /// Scenario: Test method to test Send method when batch job is inactive.
        /// Expectation: Should update the document ids.
        /// </summary>
        [TestMethod]
        public void SendWhenBatchJobIsInactiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            _target.Send();

            //Assert
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Send method when no data is there.
        /// Expectation: Response status should be no data found.
        /// </summary>
        [TestMethod]
        public void SendWhenNoDataFound()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>()));

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Send method.
        /// Expectation: Response should be Success.
        /// </summary>
        [TestMethod]
        public void Send()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>())).Returns(PublicationTitlesData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Send method when no mails are sent.
        /// Expectation: Response should be Failed to send email.
        /// </summary>
        [TestMethod]
        public void SendWhenMailIsNotSent()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.comx", CcRecipients = "infocc@mail.comx" });
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>())).Returns(PublicationTitlesData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(false);

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.FailedToSendEmail, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Send method when no mails are sent.
        /// Expectation: Response should be Failed to send email.
        /// </summary>
        [TestMethod]
        public void SendWhenMailIsSent()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.comx", CcRecipients = "infocc@mail.comx" });
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>())).Returns(PublicationTitlesData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method to test Send method when no publisher is found.
        /// Expectation: Response should be Publisher required.
        /// </summary>
        [TestMethod]
        public void SendWhenNoPublisherFound()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.SduPublisherIds, It.IsAny<string>())).Returns(string.Empty);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>())).Returns(PublicationTitlesData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.PublisherRequired, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method when exception is thrown.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SendExceptionTest()
        {
            //Arrange 
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesDetails(It.IsAny<ICollection<int>>())).Returns(PublicationTitlesData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.Send();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Publication titles data.
        /// </summary>
        /// <returns>
        /// Returns publication titles data.
        /// </returns>
        private static DataSet PublicationTitlesData()
        {
            var publicationTitlesData = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("AccessCode", typeof(string));
            dataTable.Columns.Add("PublisherCode", typeof(string));
            dataTable.Columns.Add("Type", typeof(string));

            var dataRow = dataTable.NewRow();
            dataRow["Name"] = "Commentaar Addendum Vreemdelingenrecht";
            dataRow["AccessCode"] = "SDU_COM_VREEMD_NW";
            dataRow["PublisherCode"] = "CAD";
            dataRow["Type"] = "Test";
            dataTable.Rows.Add(dataRow);
            publicationTitlesData.Tables.Add(dataTable);
            return publicationTitlesData;
        }

        #endregion
    }
}
