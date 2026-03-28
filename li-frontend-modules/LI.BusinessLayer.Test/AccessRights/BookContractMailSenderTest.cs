using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Book Contract Mail Sender Test Class
    /// </summary>
    [TestClass]
    public class BookContractMailSenderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookContractMailSender _target;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        /// <summary>
        /// The mock book contract report generator
        /// </summary>
        private Mock<IBookContractReportGenerator> _mockBookContractReportGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBookContractReportGenerator = new Mock<IBookContractReportGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            InitializeTest();
            _target = new BookContractMailSender(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockBookContractReportGenerator.Object, _mockBatchJobRepository.Object, _mockBatchJobReportUploader.Object)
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
        /// Scenario: Test method send mail.
        /// Expectation: Expected result should be "Success".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendMailTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookPurchasedReportService
            };
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockBookContractReportGenerator.Setup(x => x.GetReportFile(It.IsAny<List<BookContractDocument>>(), It.IsAny<string>())).Returns(FileByte);

            //Act
            var actual = _target.SendMail(BookContractData, batchJobRunData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method send mail when fail to upload a file on Own-cloud.
        /// Expectation: Expected result should be "FailedToUploadFile".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendMailFailedToUploadFileTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookPurchasedReportService
            };
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(false);
            _mockBookContractReportGenerator.Setup(x => x.GetReportFile(It.IsAny<List<BookContractDocument>>(), It.IsAny<string>())).Returns(FileByte);

            //Act
            var actual = _target.SendMail(BookContractData, batchJobRunData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.FailedToUploadFile, actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying exception handling while uploading file in own cloud.
        /// Expectation: Expected result should be "FailedToUploadFile".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendMailExceptionHandlingTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookPurchasedReportService
            };
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());
            _mockBookContractReportGenerator.Setup(x => x.GetReportFile(It.IsAny<List<BookContractDocument>>(), It.IsAny<string>())).Returns(FileByte);

            //Act
            var actual = _target.SendMail(BookContractData, batchJobRunData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.FailedToUploadFile, actual);
        }

        /// <summary>
        /// Scenario: Test method send mail when no data to generate report.
        /// Expectation: Expected result should be "FailedToUploadFile".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendMailFailedToSendEmailTest()
        {
            //Arrange
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookPurchasedReportService
            };

            //Act
            var actual = _target.SendMail(new List<BookContractDocument>(), batchJobRunData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }


        #endregion

        #region Test Data

        private static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <value>
        /// The batch job details.
        /// </value>
        private static BatchJob BatchJobDetails =>
            new BatchJob
            {
                Id = 11,
                JobCode = BatchJobCodes.PilotUserMailingService,
                Description = "Pilot user mailing",
                ToRecipients = "reporting-NL@wk.comx,info@li.comx",
                CcRecipients = "abc@gmail.comx"
            };

        /// <summary>
        /// Gets the book contract data.
        /// </summary>
        /// <value>
        /// The book contract data.
        /// </value>
        private static ICollection<BookContractDocument> BookContractData => new List<BookContractDocument>
        {
            new BookContractDocument
            {
               AccessCode = "DIGIBIEB_9789013150991",
               PublicationDate= DateTime.Now,
               Publisher ="Kluwer",
               Source="Source-1",
               Price=new decimal(10.5),
               CompanyName="Company-X",
               SubSiteName="LI",
               SourceId=1
            },
            new BookContractDocument
            {
               AccessCode = "DIGIBIEB_9789013150992",
               PublicationDate= DateTime.Now,
               Publisher ="Kluwer",
               Source="Source-2",
               Price=new decimal(10.5),
               CompanyName="Company-X",
               SubSiteName="LI",
               SourceId=2
            }
        };

        #endregion
    }
}