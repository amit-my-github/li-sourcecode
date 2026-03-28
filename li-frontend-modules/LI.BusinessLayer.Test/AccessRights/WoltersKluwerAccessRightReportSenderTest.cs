using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Wolters kluwer access right report sender
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    [TestClass]
    public class WoltersKluwerAccessRightReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IWoltersKluwerAccessRightReportSender _target;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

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
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockMailManager = new Mock<IMailManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            InitializeTest();
            _target = new WoltersKluwerAccessRightReportSender(subSiteCode, _mockMailManager.Object, _mockBatchJobRepository.Object, _mockBatchJobReportUploader.Object)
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
        /// Scenario: Check send method while uploading file on cloud and throw an exception.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SendThrowExceptionOnUploadingTest()
        {
            //Arrange
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new WebException());
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com" });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Send(GetAccessRightsDeviation(), request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: When access-rights report generate for a company
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SendForSpecificCompanyTest()
        {
            //Arrange
            MailData mailData = null;
            var allAccessRightsDeviation = GetAccessRightsDeviation();
            var companyAccessRightsDeviation = allAccessRightsDeviation.Where(x => string.Equals("MS-WK-Access-Rights-Check", x.CompanyName, StringComparison.OrdinalIgnoreCase)).ToList();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com", CcRecipients = "info@mail.com" });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
            };

            //Act
            var actual = _target.Send(companyAccessRightsDeviation, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(mailData.MailAttachment);
            Assert.IsTrue(mailData.MailAttachment.Count == 1);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When access-right deviation execute via service but could not found any access-rights deviation
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SendWhenNoAccessRightsDeviationDataExistTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com" });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process
            };

            //Act
            var actual = _target.Send(null, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);

        }

        /// <summary>
        /// Scenario: When access-right deviation execute via service
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void SendTest()
        {
            //Arrange
            MailData mailData = null;
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData data) => { mailData = data; });
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com" });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
                CompanyId = 1
            };

            //Act
            var actual = _target.Send(GetAccessRightsDeviation(), request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsNotNull(mailData);
            Assert.IsNotNull(mailData.MailAttachment);
            Assert.IsTrue(mailData.MailAttachment.Count == 1);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: This test method is verifying the flow when no recipient found in DB.
        /// Expectation: Result should be match with expectation
        ///</summary>
        [TestMethod]
        public void NoRecipientsTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = null });
            var request = new WoltersKluwerAccessRightSynchronizeRequest
            {
                Mode = ExecutionMode.Process,
                CompanyId = 1
            };

            //Act
            var actual = _target.Send(GetAccessRightsDeviation(), request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.FailedToSendEmail, actual);

        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the access rights deviation.
        /// </summary>
        /// <returns>Return access rights deviation</returns>
        private static ICollection<WoltersKluwerAccessRightDeviation> GetAccessRightsDeviation()
        {
            return new List<WoltersKluwerAccessRightDeviation>
            {
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check-Disabled", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", Difference = "Access-right check is disabled" },
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Access-right is cleared", PublicationStatus = "Active", PublicationTitle = "Richtlijnen voor de jaarverslaggeving", PublicationTitleCode = "2750"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true,  Difference = "Contract is expired"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", PublisherContract = "Expired", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Incorrect access", PublicationStatus = "Active", PublicationTitle = "BTW Jurisprudentie van het Hof van Justitie EG", PublicationTitleCode = "1825;PRD-10177732"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Access-right is set", PublicationStatus = "Active", PublicationTitle = "Verkeersrecht ANWB", PublicationTitleCode = "1778;PRD-10306615"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Missing access (No access code)", PublicationStatus = "Active", PublicationTitle = "Arbeidsprocesrecht - inclusief Wet werk en zekerheid", PublicationTitleCode = "2257;PRD-NP-HBARBPR-OU"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check-No-Access-To-Navigator", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), IsAutocorrectAccessRights = true, Difference = "No access to Navigator/InView"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", PublisherContract = "Expired", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Publisher contract", PublicationStatus = "Active", PublicationTitle = "Groene Serie - Vermogensrecht", PublicationTitleCode = "PRD-96062610"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", PublisherContract = "Expired", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Unknown publisher code", PublicationTitleCode = "PRD-96062610"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check-No-WK-Content", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Difference = "No wolters kluwer content"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Missing access", PublicationStatus = "Active", PublicationTitle = "NJ-Nederlandse Jurisprudentie", PublicationTitleCode = "92;PRD-96058371"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "LI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Incorrect access", PublicationStatus = "Active", PublicationTitle = "RVDW-Rechtspraak van de Week", PublicationTitleCode = "135;PRD-10069888"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "PI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Missing access", PublicationStatus = "Active", PublicationTitle = "RN-Rechtspraak Notariaat", PublicationTitleCode = "131;PRD-10081979"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "TI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Missing access", PublicationStatus = "Active", PublicationTitle = "PJ-Pensioen Jurisprudentie", PublicationTitleCode = "108;PRD-10105835"},
                new WoltersKluwerAccessRightDeviation{CompanyName = "MS-WK-Access-Rights-Check", SubSiteCode = "TI", LegalIntelligenceContract = "Customer Pilot", CompanyContractStartDate = DateTime.Now.AddYears(-2), CompanyContractEndDate = DateTime.Now.AddYears(1), SessionRequestVariable = "2782", IsAutocorrectAccessRights = true, Fallback = "Fallback", Difference = "Missing access", PublicationStatus = "Active", PublicationTitle = "VS 10 - Invorderingswet", PublicationTitleCode = "612;PRD-96062704"},
            };
        }

        #endregion

    }
}
